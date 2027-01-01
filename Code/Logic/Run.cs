public enum Ending { None, Overrun, Killed, Survived, Captured }
/// <summary>Wie ein nächtlicher Besuch ausgeht.</summary>
public enum VisitOutcome { Mock, Held, Breach, Fatal }
public sealed record TvLine( string Image, string Head, string Text );
public sealed record Security( string Name, string About, int BasePrice, int Strength );

/// <summary>
/// Kompletter Spielstand und alle Regeln. Kennt keine Grafik. Hier stehen der Stand und der Tagesbeginn, der Rest nach Thema:
///   Run.Customers.cs: Wer in den Laden kommt, was er kauft und was man mit ihm macht.
///   Run.Talk.cs: Reden, Vertrauen und was im Notizbuch landet.
///   Run.Nerves.cs: Nerven, Schuld, Spiegel und der Film am Abend.
///   Run.Money.cs: Geld, Getränke, Bestellungen und Preise.
///   Run.Trouble.cs: Was zwischen zwei Kunden dazwischenkommt.
///   Run.Cat.cs: Gisela.
///   Run.Larry.cs: Larry, der echte und der falsche.
///   Run.Night.cs: Ladenschluss, Ausbreitung, Schlaf, sein Besuch und die Enden.
///   Run.News.cs: Die Nachrichten am Abend.
///   Run.Mercy.cs: Der Augenblick vor dem Knopf, Geständnisse und Angehörige.
///   Run.Evening.cs: Zeit am Abend, Preise, der Vorgänger, Haarausfall, Schlaflähmung.
///   Run.Town.cs: Was Fernglas, Kamera und Spiegel zeigen.
///   Run.Street.cs: Der Weg hinter Gisela her.
/// </summary>
public sealed partial class Run
{
	public const int LastDay = 10;
	/// <summary>Bis Tag 7 glaubt man, es seien sieben Tage.</summary>
	public int ShownLast => Informed ? LastDay : 7;
	/// <summary>Energie: Nur das Untersuchen kostet. Schlaf und Koingstrong füllen auf. Reicht nie für alle.</summary>
	public const int GiftEnergy = 3, MaxEnergy = 10, DrinkEnergy = 4, DrinksPerDay = 2, MaxNerves = 10;
	readonly Random rng;
	public Run( int seed ) => rng = new Random( seed );
	public int Day { get; private set; }                  // 0 = noch nicht angefangen
	public int Money { get; private set; } = 1500;
	public int Energy { get; private set; } = 8;
	/// <summary>Nahrung der Skinwalker = Auslastung der Schutzagentur, 0..100</summary>
	public float Threat { get; private set; } = 8;
	public int Innocents { get; private set; }
	public int Caught { get; private set; }
	public int Fed { get; private set; }
	public bool Wounded { get; private set; }
	public Ending Ending { get; private set; }
	public List<Visit> Today { get; private set; } = new();
	public List<(int Day, Visit Visit)> History { get; } = new();
	public HashSet<string> Gone { get; } = new();
	/// <summary>Wen es schon ersetzt hat, und seit welchem Tag.</summary>
	readonly Dictionary<string, int> replaced = new();
	/// <summary>Skinwalker, die noch frei herumlaufen. Das Spiel verrät die Zahl nie.</summary>
	public int Loose => replaced.Keys.Count( x => !Gone.Contains( x ) );
	public int Alive => People.All.Length - Gone.Count;
	public bool IsReplaced( string id ) => replaced.ContainsKey( id ) && !Gone.Contains( id );
	/// <summary>Was man vom Fenster aus sieht. Erst in der zweiten Nacht merkt man einem Haus etwas an.</summary>
	public HomeState HouseOf( string id ) => Gone.Contains( id ) ? HomeState.Dark : replaced.TryGetValue( id, out var since ) && Day - since >= 2 ? HomeState.Cold : HomeState.Lit;
	/// <summary>War die abgeholte Person ein Mensch?</summary>
	public bool WasInnocent( string id ) => History.Any( h => h.Visit.Person.Id == id && h.Visit.Outcome == Outcome.Reported && !h.Visit.Walker );
	/// <summary>Zerfall der Stadt von 0 bis 1: steigt mit den Tagen und mit der Bedrohung.</summary>
	public float Decay => Math.Clamp( (Day - 1) * .08f + Threat * .0065f + Gone.Count * .022f, 0, 1 );
	readonly List<string> hints = new();
	/// <summary>Plan des Tages, der als nächstes kommt oder gerade läuft.</summary>
	public DayPlan Plan => Catalog.Days[Math.Clamp( shownDay - 1, 0, LastDay - 1 )];
	int shownDay = 1;
	/// <summary>Hat der Mann im Anzug einem schon gesagt, was los ist?</summary>
	public bool Briefed { get; private set; }
	public int Bullets { get; private set; }
	public void Brief() { if ( Briefed ) { Informed = true; Bullets += Agent.Bullets; return; } Briefed = true; Bullets = Agent.Bullets; Nerve( -1 ); }
	/// <summary>War der Mann im Anzug zum zweiten Mal da? Ab dann weiß es jeder.</summary>
	public bool Informed { get; private set; }
	/// <summary>Kommt er jetzt, vor dem nächsten Kunden?</summary>
	public bool AgentDue( int customersSeen ) => !Briefed ? Day == 1 && customersSeen == Agent.AfterCustomer : !Informed && Day == Agent.SecondDay && customersSeen >= Math.Min( 2, Today.Count );
	/// <summary>Fallen die letzten Tage an, an denen die Leute von ihren Toten erzählen?</summary>
	public bool Late => Day >= Agent.SecondDay;
	/// <summary>Wie viele echte Menschen noch da sind.</summary>
	public int HumansLeft => Alive - Loose;
	/// <summary>Ist die Stadt am Ende praktisch leer?</summary>
	public bool CityEmpty => HumansLeft <= 4;
	public IEnumerable<SignInfo> KnownSigns => !Briefed && Day <= 1 ? Array.Empty<SignInfo>() : Catalog.Days.Take( Math.Min( shownDay, LastDay ) ).Select( x => Catalog.Info( x.NewSign ) );
	T Pick<T>( IReadOnlyList<T> l ) => l[rng.Next( l.Count )];
	bool Chance( double p ) => rng.NextDouble() < p;
	/// <summary>Nur zum Ansehen: direkt vor eine bestimmte Nacht springen.</summary>
	public void SkipTo( int day, bool cat ) { Day = shownDay = day; Briefed = true; Informed = day > 7; Bullets = 2; Money = 30000; if ( cat ) CatMovesIn(); }
	public void ForceVisit() { VisitTonight = true; DreamTonight = false; CatTonight = false; Ending = Ending.None; }

	public void StartDay()
	{
		Day++; shownDay = Day; DrinksToday = 0; Deliver();
		if ( Day == 1 ) foreach ( var p in People.All.Where( x => x.Kind != PersonKind.Regular ).OrderBy( _ => rng.Next() ).Take( 2 ) ) replaced[p.Id] = 0;
		ColleagueMorning(); var want = Math.Min( Plan.Customers, Alive );
		var evil = People.All.Where( x => IsReplaced( x.Id ) ).OrderBy( _ => rng.Next() ).Where( _ => Chance( .85 ) ).Take( Day == 1 ? 1 : Math.Max( 1, want - 2 ) ).ToList();
		if ( Day == 1 && evil.Count == 0 ) evil.Add( People.All.First( x => IsReplaced( x.Id ) ) );
		var humans = People.All.Where( x => !Gone.Contains( x.Id ) && !IsReplaced( x.Id ) ).OrderByDescending( x => rng.NextDouble() + (x.Kind == PersonKind.Regular ? (Day == 1 ? 2 : .45) : 0) ).Take( want - evil.Count ).ToList();
		if ( Day == 1 ) Today = humans.Take( Agent.AfterCustomer ).Concat( humans.Skip( Agent.AfterCustomer ).Concat( evil ).OrderBy( _ => rng.Next() ) ).Select( Make ).ToList();
		else Today = humans.Concat( evil ).OrderBy( _ => rng.Next() ).Select( Make ).ToList();
		foreach ( var v in Today )
		{
			var r = rng.NextDouble() + (v.Person.Chatty - .5) * .8 + (v.Walker ? 0 : TrustLevel( v.Person.Id ) * .14);
			v.DoorNote = Pick( v.Walker && Chance( .5 ) ? People.WalkerDoorNotes : People.DoorNotes ); v.Mood = r < .3 ? Mood.Hurry : r < .68 ? Mood.Normal : Mood.Chatty;
			v.Patience = (v.Mood switch { Mood.Hurry => 2, Mood.Normal => 4, _ => 5 }) + (v.Walker ? 0 : TrustLevel( v.Person.Id )) + (Owns( "schild" ) ? 1 : 0);
			v.Cat = CatThinks( v.Walker ); if ( v.Cat > 0 && !v.Gift ) v.Note = Pick( Gisela.Hisses ); else if ( v.Cat < 0 && !v.Gift ) v.Note = Pick( Gisela.Likes );
			v.Unmoved = v.Walker && Chance( .45 );   // manche Skinwalker spielen den Ärger nicht nach
			if ( !v.Walker && v.Tip == 0 ) v.Tip = HumanTip( v.Person.Id );
		}
		foreach ( var v in Today ) { v.Dry = Chance( .22 ); v.Cold = Chance( .2 ); }
		PriceDay(); troubles.Clear(); if ( Day >= 2 ) troubles.Add( 3 ); if ( Day >= 4 && Chance( .7 ) ) troubles.Add( 6 );
		guiltToday = 0; deeds.Clear(); stayed = false; asking = false; if ( Late ) foreach ( var v in Today.Where( x => !x.Walker ) ) { if ( v.Mood == Mood.Hurry ) v.Mood = Mood.Normal; v.Patience += 2; if ( Chance( .4 ) ) v.Tip += rng.Next( 2, 7 ) * 100; }
		if ( Owns( "kamera" ) && Chance( .6 ) ) { var seen = Today.Where( x => x.Walker ).ToList(); if ( seen.Count > 0 ) { var n = Pick( seen ).Person; Rumors.Add( (Day, "Kamera", $"3:41 Uhr. {n.Name} steht vor der eigenen Haustür. Bis 5:20 Uhr.") ); } }
	}
}
