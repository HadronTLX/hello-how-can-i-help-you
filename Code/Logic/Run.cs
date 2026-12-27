public enum Behaviour { Habit, Ad, News, Odd, Skinwalker }
/// <summary>Wie gesprächig jemand heute ist.</summary>
public enum Mood { Hurry, Normal, Chatty }
public enum Outcome { Open, Served, Reported, Left }
public enum Ending { None, Overrun, Killed, Survived, Captured }

public sealed class CartItem
{
	public Product Product; public string Answer; public bool Asked;
	/// <summary>Standardantwort, die nichts verrät.</summary>
	public bool Plain;
}

/// <summary>Wie ein nächtlicher Besuch ausgeht.</summary>
public enum VisitOutcome { Mock, Held, Breach, Fatal }

public sealed class Visit
{
	public Person Person; public Behaviour Behaviour; public bool Walker => Behaviour == Behaviour.Skinwalker;
	public List<CartItem> Cart = new(); public string Look = "base", Line, Note;
	/// <summary>Was man sieht, wenn man die Person draußen durch die Glastür beobachtet.</summary>
	/// <summary>Giselas Meinung: 1 faucht, -1 mag.</summary>
	public int Cat;
	public string DoorNote = ""; public Sign? Sign;
	public int Tip; public Outcome Outcome;
	public Mood Mood; public bool Gift;
	/// <summary>Körperteile, die nicht stimmen. Nur aus der Nähe zu sehen.</summary>
	public HashSet<Part> Flaws = new(); public HashSet<Part> Checked = new(); public HashSet<Topic> Talked = new();
	public bool FlawFound => Checked.Any( x => Flaws.Contains( x ) );
	/// <summary>Wie sehr man die Person schon genervt hat und wie viel sie erträgt.</summary>
	public int Annoyance, Patience = 4; public bool Unmoved;
	public bool Angry => !Unmoved && Annoyance >= Patience;
	public bool Fed_Up => !Unmoved && Annoyance >= Patience + 3;
	/// <summary>Hat heute wirklich viel zu erzählen.</summary>
	public bool Rambles => Mood == Mood.Chatty && global::Rambles.All.ContainsKey( Person.Id );
	public string MoodText => Angry ? "wütend" : !Unmoved && Annoyance >= Patience - 1 ? "gereizt" : Mood switch { Mood.Hurry => "in Eile", Mood.Normal => "ansprechbar", _ => Rambles ? "sehr redselig" : "gesprächig" };
	public int Total => Cart.Sum( x => x.Product.Price );
}

public sealed record TvLine( string Image, string Head, string Text );
public sealed record Security( string Name, string About, int BasePrice, int Strength );

/// <summary>Kompletter Spielstand und alle Regeln. Kennt keine Grafik.</summary>
public sealed class Run
{
	public const int LastDay = 10;
	/// <summary>Bis Tag 7 glaubt man, es seien sieben Tage.</summary>
	public int ShownLast => Informed ? LastDay : 7;
	/// <summary>Miete. Steigt jede Nacht, die Stadt braucht Geld.</summary>
	public int Rent => 900 + 250 * Math.Clamp( Day - 1, 0, 6 );
	/// <summary>Energie: Nur das Untersuchen kostet. Schlaf und Koingstrong füllen auf. Reicht nie für alle.</summary>
	public const int GiftEnergy = 3, MaxEnergy = 10, DrinkEnergy = 4, DrinksPerDay = 2, MaxNerves = 10;
	public static readonly Security[] Protection =
	{
		new( "Kein Schutz", "Licht aus und hoffen.", 0, 0 ),
		new( "Türriegel", "Ein Techniker prüft Schloss und Rollladen.", 1400, 26 ),
		new( "Wachmann", "Ein Mann mit Lampe vor der Tür.", 2900, 46 ),
		new( "Agentur-Team", "Vier Leute. Keine Fragen.", 5200, 74 ),
	};

	readonly Random rng;
	public Run( int seed ) => rng = new Random( seed );

	public int Day { get; private set; }                  // 0 = noch nicht angefangen
	public int Money { get; private set; } = 1500;
	public int Energy { get; private set; } = 8;
	public int DrinksToday { get; private set; }
	public int DrinkPrice => 290 + DrinksToday * 150;
	/// <summary>Was man in Gesprächen erfahren hat.</summary>
	public List<(int Day, string PersonId, string Text)> Facts { get; } = new();
	public List<(int Day, string From, string Text)> Rumors { get; } = new();
	readonly Dictionary<string, int> trust = new(); readonly HashSet<string> secrets = new(), gifts = new();
	/// <summary>0 flüchtig, 1 bekannt, 2 vertraut, 3 befreundet.</summary>
	public int TrustLevel( string id ) => Trust.Level( trust.GetValueOrDefault( id ) );
	readonly Dictionary<string, int> talkStage = new(), rambleStage = new();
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

	// ------------------------------------------------------------ Tag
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
		troubles.Clear(); if ( Day >= 2 ) troubles.Add( 3 ); if ( Day >= 4 && Chance( .7 ) ) troubles.Add( 6 );
		guiltToday = 0; deeds.Clear(); stayed = false; asking = false; if ( Late ) foreach ( var v in Today.Where( x => !x.Walker ) ) { if ( v.Mood == Mood.Hurry ) v.Mood = Mood.Normal; v.Patience += 2; if ( Chance( .4 ) ) v.Tip += rng.Next( 2, 7 ) * 100; }
		if ( Owns( "kamera" ) && Chance( .6 ) ) { var seen = Today.Where( x => x.Walker ).ToList(); if ( seen.Count > 0 ) { var n = Pick( seen ).Person; Rumors.Add( (Day, "Kamera", $"3:41 Uhr. {n.Name} steht vor der eigenen Haustür. Bis 5:20 Uhr.") ); } }
	}
	/// <summary>Trinkgeld von Menschen: Fremde geben Münzen, wer einen mag, gibt mehr. Und manchmal ist einfach jemand großzügig.</summary>
	int HumanTip( string id )
	{
		if ( Chance( .05 ) ) return rng.Next( 6, 13 ) * 100;
		return TrustLevel( id ) switch { 0 => Chance( .4 ) ? rng.Next( 5, 21 ) * 10 : 0, 1 => Chance( .5 ) ? rng.Next( 8, 26 ) * 10 : 0, 2 => Chance( .7 ) ? rng.Next( 15, 50 ) * 10 : 0, _ => Chance( .8 ) ? rng.Next( 3, 10 ) * 100 : 0 };
	}
	Visit Make( Person p ) => IsReplaced( p.Id ) ? MakeWalker( p ) : MakeHuman( p );

	CartItem Item( string id, string answer ) => new() { Product = Catalog.Get( id ), Answer = answer };

	/// <summary>Harmloses Geplauder über die Ware oder eine Standardantwort ohne Hinweis.</summary>
	CartItem Chat( string id )
	{
		if ( Chance( .55 ) && ItemTalk.Human.TryGetValue( id, out var lines ) ) return Item( id, Pick( lines ) );
		var item = Item( id, Pick( ItemTalk.Standard ) ); item.Plain = true; return item;
	}
	string WalkerSays( string id ) => Chance( .7 ) && ItemTalk.Walker.TryGetValue( id, out var lines ) ? Pick( lines ) : Pick( People.WalkerAnswers );

	Visit MakeHuman( Person p )
	{
		var v = new Visit { Person = p, Line = Pick( p.Lines ), Note = Chance( .35 ) ? Pick( People.HumanNotes ) : null };
		var own = rng.Next( p.Habit.Length );   // eine Ware bekommt die persönliche Antwort
		for ( var i = 0; i < p.Habit.Length; i++ ) v.Cart.Add( i == own ? Item( p.Habit[i], Pick( p.Answers ) ) : Chat( p.Habit[i] ) );
		var roll = rng.NextDouble();
		// erster Tag: Gewohnheiten kennenlernen
		if ( Day == 1 ) roll *= p.Kind == PersonKind.Regular ? .5 : 1;
		if ( roll < .42 ) { v.Behaviour = Behaviour.Habit; if ( v.Cart.Count > 2 && Chance( .25 ) ) v.Cart.RemoveAt( rng.Next( v.Cart.Count ) ); }
		else if ( roll < .67 ) { v.Behaviour = Behaviour.Ad; AddOnce( v, Plan.AdProduct, Pick( People.AdAnswers ) ); }
		else if ( roll < .86 ) { v.Behaviour = Behaviour.News; AddOnce( v, Plan.PanicProduct, Pick( People.PanicAnswers ) ); }
		else { v.Behaviour = Behaviour.Odd; v.Line = p.OddLine; v.Cart = p.OddBasket.Select( x => Item( x, p.OddAnswer ) ).ToList(); }
		// Nähe hört man an der Begrüßung. Skinwalker haben sie nie gelernt.
		var near = TrustLevel( p.Id );
		if ( v.Behaviour != Behaviour.Odd && near >= 1 && p.Kind == PersonKind.Sporadic ) v.Line = Pick( Trust.Sporadic );
		if ( Trust.All.TryGetValue( p.Id, out var bond ) )
		{
			if ( v.Behaviour != Behaviour.Odd && near >= 2 ) v.Line = Pick( near >= 3 ? bond.Friend.Concat( bond.Known ).ToArray() : bond.Known );
			if ( near >= 3 && gifts.Add( p.Id ) ) { v.Gift = true; v.Line = bond.Friend[0]; v.Note = $"{bond.Gift} (+{GiftEnergy} Energie)"; }
		}
		if ( VisitCount > 1 && !v.Gift && v.Behaviour != Behaviour.Odd && Chance( .14 ) ) v.Line = Pick( DoubleTalk.Witness );
		if ( Day >= 3 && !Late && !v.Gift && v.Behaviour != Behaviour.Odd && Chance( .22 ) && sighted.Add( p.Id ) ) { v.Line = Lore.Sightings[p.Id]; Facts.Add( (Day, p.Id, "Hat jemanden gesehen, der genauso aussah.") ); }
		if ( Late && !told.Contains( p.Id ) && Lore.Losses.TryGetValue( p.Id, out var loss ) ) { v.Line = loss.Greeting; v.Behaviour = Behaviour.Habit; v.Look = "base"; v.Note = null; return v; }
		// harmloser Verdachtsmoment
		if ( v.Behaviour != Behaviour.Odd && Day > 1 && Chance( .16 ) ) { AddOnce( v, p.Alibi.Product, p.Alibi.Answer ); v.Look = p.Alibi.Look; }
		return v;
	}

	void AddOnce( Visit v, string id, string answer )
	{
		if ( v.Cart.Any( x => x.Product.Id == id ) ) return;
		if ( v.Cart.Count >= 4 ) v.Cart.RemoveAt( v.Cart.Count - 1 );
		v.Cart.Add( Item( id, answer ) );
	}

	Visit MakeWalker( Person p )
	{
		var v = new Visit { Person = p, Behaviour = Behaviour.Skinwalker };
		var known = Catalog.Days.Take( Math.Min( Day, LastDay ) ).Select( x => Catalog.Info( x.NewSign ) ).ToList();
		var sign = Chance( .5 ) ? known[^1] : Pick( known );
		v.Sign = sign.Sign;
		var clumsy = Math.Max( .3, .85 - Day * .09 );     // sie lernen dazu
		var regular = p.Kind == PersonKind.Regular;
		var habitBreak = regular && Chance( .6 );
		string Answer( string id )
		{
			if ( Chance( clumsy ) ) return WalkerSays( id );
			// überprüfbare Lüge: beruft sich auf Werbung/News, die es so nie gab
			if ( id != Plan.AdProduct && id != Plan.PanicProduct ) return Pick( Chance( .5 ) ? People.AdAnswers : People.PanicAnswers );
			return WalkerSays( id );
		}
		if ( habitBreak )
		{
			var other = Catalog.All.Where( x => !p.Habit.Contains( x.Id ) && x.Price < 600 ).OrderBy( _ => rng.Next() ).Take( rng.Next( 1, 3 ) );
			foreach ( var o in other ) v.Cart.Add( Item( o.Id, regular ? "Das nehme ich doch immer." : Answer( o.Id ) ) );
			v.Line = Pick( People.WalkerHabitLines );
		}
		else
		{
			foreach ( var h in p.Habit.Take( rng.Next( 1, p.Habit.Length + 1 ) ) ) v.Cart.Add( Chance( clumsy * .5 ) ? Item( h, WalkerSays( h ) ) : Chance( .4 ) ? Item( h, Pick( p.Answers ) ) : Chat( h ) );
			v.Line = Chance( clumsy ) ? Pick( People.WalkerLines ) : Pick( p.Lines );
		}
		var looks = sign.Looks.Where( x => !(p.Bald && x == "patchy") ).ToList();
		var hasLook = looks.Count > 0 && Chance( .85 - Day * .09 );   // immer seltener sieht man es von Weitem
		if ( hasLook ) v.Look = Pick( looks );
		if ( sign.Products.Length > 0 && (!hasLook || Chance( .7 )) ) { var id = Pick( sign.Products ); AddOnce( v, id, Answer( id ) ); }
		if ( Late ) v.Line = Chance( .3 ) && !told.Contains( p.Id ) ? Lore.Losses[p.Id].Greeting : Pick( Lore.NoGrief );
		if ( sign.Sign == Sign.Echo ) v.Line = $"{v.Line} ... {v.Line}";
		if ( sign.Sign == Sign.Erinnerung ) v.Line = Pick( Lore.Stolen.Where( x => x.Owner != p.Id ).ToList() ).Line;
		if ( sign.Sign == Sign.Ahnungslos ) { v.Line = Lore.Losses[p.Id].Greeting; v.Note = null; v.Unmoved = false; }
		v.Note = sign.Sign == Sign.Geruch ? People.SmellNote : Chance( .35 ) ? Pick( People.WalkerNotes ) : Chance( .3 ) ? Pick( People.HumanNotes ) : null;
		// manche zahlen viel zu gut. Aber eben nicht alle: Sie haben auch das Knausern beobachtet.
		v.Tip = rng.NextDouble() switch { < .4 => rng.Next( 4 + Day, 8 + Day * 3 ) * 100, < .74 => rng.Next( 5, 36 ) * 10, _ => 0 };
		// mindestens eine Stelle hält der Lampe nicht stand
		v.Flaws.Add( sign.Sign switch { Sign.Haare => Part.Hair, Sign.Zaehne => Part.Teeth, Sign.Haut => Part.Skin, Sign.Augen => Part.Eyes, _ => (Part)rng.Next( 4 ) } );
		if ( v.Look is "hat" or "patchy" ) v.Flaws.Add( Part.Hair ); if ( v.Look == "teeth" ) v.Flaws.Add( Part.Teeth ); if ( v.Look == "peel" ) v.Flaws.Add( Part.Skin ); if ( v.Look is "eyes" or "shades" ) v.Flaws.Add( Part.Eyes );
		if ( Chance( .75 - Day * .08 ) ) v.Flaws.Add( (Part)rng.Next( 4 ) );
		return v;
	}

	// ------------------------------------------------------------ Prüfen und reden
	public int InspectCost => Owns( "lampe" ) ? 1 : 2;
	/// <summary>Nervt die Person. Wahr, wenn sie gerade eben wütend geworden ist.</summary>
	bool Bother( Visit v, int n )
	{
		var was = v.Angry; v.Annoyance += n; if ( was || !v.Angry ) return false;
		v.Tip = 0; Feel( v, -2 ); return true;
	}
	/// <summary>Was man sich über jemanden notiert hat. Kann auch von einem Skinwalker stammen, also widersprüchlich sein.</summary>
	public List<(int Day, string PersonId, string Text)> Impressions { get; } = new();
	readonly Dictionary<string, int> felt = new();
	/// <summary>Wie gut man sich zu verstehen glaubt. Das Notizbuch weiß nicht, wer an dem Tag vor einem stand.</summary>
	public int Felt( string id ) => felt.GetValueOrDefault( id );
	/// <summary>Reaktion auf die letzte Frage, zum Anzeigen.</summary>
	public string Echo { get; private set; } = "";
	void Feel( Visit v, int d )
	{
		var id = v.Person.Id; felt[id] = Math.Clamp( felt.GetValueOrDefault( id ) + d, -5, 12 );
		if ( !v.Walker ) trust[id] = Math.Clamp( trust.GetValueOrDefault( id ) + d, -3, 12 );
	}
	void Note( Visit v, string text ) { Impressions.RemoveAll( x => x.PersonId == v.Person.Id && x.Text == text ); Impressions.Add( (Day, v.Person.Id, text) ); }
	/// <summary>Kommt die Frage an? Gibt zurück, wie viel Geduld sie kostet.</summary>
	int React( Visit v, Topic t )
	{
		var n = Natures.Of( v.Person.Id ); var loves = n.Loves == t; var hates = n.Hates == t; Echo = "";
		if ( v.Walker )
		{
			// kennt den Geschmack der Person nicht: das Falsche gefällt, das Richtige lässt kalt
			if ( hates || !loves && n.Temper == Temper.Quiet && Chance( .5 ) ) { if ( Chance( .6 ) ) { Echo = Pick( Natures.Pleased ); Feel( v, 1 ); Note( v, hates ? Natures.Liked( t ) : Natures.Talkative ); return 0; } }
			if ( loves || Chance( .3 ) ) Echo = Pick( Natures.Blank ); return 1;
		}
		if ( loves ) { Echo = Pick( Natures.Warm ); Feel( v, 2 ); Note( v, Natures.Liked( t ) ); if ( !v.Angry ) v.Tip += rng.Next( 3, 12 ) * 10; return 0; }
		if ( hates ) { Echo = Pick( Natures.Cold ); Feel( v, -2 ); Note( v, Natures.Disliked( t ) ); v.Tip /= 2; return 2; }
		switch ( n.Temper )
		{
			case Temper.Talks: if ( v.Talked.Count <= 2 ) { Echo = Pick( Natures.Pleased ); Feel( v, 1 ); Note( v, Natures.Talkative ); } return 0;
			case Temper.Quiet: Echo = Pick( Natures.Annoyed ); Feel( v, -1 ); Note( v, Natures.Bothered ); return 2;
			default: return 1;
		}
	}
	public bool CanAsk( Visit v ) => v.Outcome == Outcome.Open;
	/// <summary>Nach einer Ware fragen. Kostet nur Geduld.</summary>
	public bool Ask( Visit v, CartItem item ) { if ( item.Asked || !CanAsk( v ) ) return false; item.Asked = true; Echo = ""; if ( !v.Walker && Natures.Of( v.Person.Id ).Temper == Temper.Quiet && v.Cart.Count( x => x.Asked ) == 2 ) { Echo = Pick( Natures.Annoyed ); Feel( v, -1 ); Note( v, Natures.Bothered ); } return Bother( v, 1 ); }
	public bool CanInspect( Visit v, Part p ) => Briefed && v.Outcome == Outcome.Open && !v.Checked.Contains( p ) && Energy >= InspectCost;
	/// <summary>Ganz nah hinsehen. Kostet Energie und viel Geduld, lügt aber nie. Wahr = da stimmt etwas nicht.</summary>
	public bool Inspect( Visit v, Part p, out bool angry )
	{
		angry = false; if ( !CanInspect( v, p ) ) return false;
		Energy -= InspectCost; v.Checked.Add( p ); angry = Bother( v, 2 ); return v.Flaws.Contains( p );
	}
	/// <summary>Genug ist genug: Die Person lässt alles stehen und geht.</summary>
	public void StormOff( Visit v ) { if ( v.Outcome != Outcome.Open ) return; v.Outcome = Outcome.Left; History.Add( (Day, v) ); }

	public bool CanTalk( Visit v, Topic t ) => v.Outcome == Outcome.Open && !v.Talked.Contains( t );
	/// <summary>
	/// Reden ist frei, kostet aber Geduld. Menschen verraten Wahres, Skinwalker widersprechen sich,
	/// kennen ihre Adresse nicht und lenken den Verdacht auf Unschuldige.
	/// </summary>
	public List<string> Talk( Visit v, Topic t, out bool angry )
	{
		angry = false; if ( !CanTalk( v, t ) ) return new();
		v.Talked.Add( t ); var p = v.Person; var lines = new List<string>();
		if ( v.Mood == Mood.Hurry && t is Topic.Self or Topic.World && v.Mood == Mood.Hurry && Natures.Of( p.Id ).Loves != t ) { Echo = ""; angry = Bother( v, 1 ); lines.Add( Pick( People.Refuse ) ); return lines; }
		angry = Bother( v, Math.Max( 0, React( v, t ) - (v.Mood == Mood.Chatty ? 1 : 0) ) );
		switch ( t )
		{
			case Topic.Home:
				var home = Town.Of( p.Id );
				if ( !v.Walker ) lines.Add( string.Format( Pick( TalkText.HomeHuman ), home.Street, home.No, home.Since ) );
				else if ( Chance( .35 ) ) lines.Add( Pick( TalkText.HomeWalker ) );
				else if ( Chance( .7 ) ) { var other = Pick( People.All.Where( x => x != p ).ToList() ); var w = Town.Of( other.Id ); lines.Add( string.Format( Pick( TalkText.HomeHuman ), w.Street, w.No, home.Since ) ); }   // die Adresse vom letzten Opfer
				else lines.Add( string.Format( Pick( TalkText.HomeHuman ), home.Street, home.No, home.Since ) );
				break;
			case Topic.World:
				if ( global::Rambles.All.TryGetValue( p.Id, out var all ) && v.Mood == Mood.Chatty )
				{
					var n = rambleStage.GetValueOrDefault( p.Id ); rambleStage[p.Id] = n + 1; var speech = all[n % all.Length];
					if ( v.Walker ) { lines.AddRange( speech.Take( 2 ) ); lines.Add( Pick( global::Rambles.Slip ) ); } else lines.AddRange( speech );
				}
				else if ( !v.Walker && Day >= 2 && sighted.Add( p.Id ) ) { lines.Add( Lore.Sightings[p.Id] ); Facts.Add( (Day, p.Id, "Hat jemanden gesehen, der genauso aussah.") ); }
				else lines.Add( Pick( v.Walker && Chance( .75 ) ? TalkText.WorldWalker : TalkText.WorldHuman ) );
				break;
			case Topic.Others: lines.Add( Gossip( v ) ); break;
			default:
				if ( v.Walker && Late ) { lines.AddRange( Pick( Lore.LateWalkerTalks ) ); break; }
				if ( v.Walker ) { lines.AddRange( Pick( p.WalkerTalks.Length > 0 ? p.WalkerTalks : People.StrangerWalkerTalks ) ); break; }
				var level = TrustLevel( p.Id ); if ( level >= 2 && !calmed ) { calmed = true; Nerve( 1 ); }
				if ( Late && told.Add( p.Id ) ) { var loss = Lore.Losses[p.Id]; lines.AddRange( loss.Story ); Facts.Add( (Day, p.Id, loss.Fact) ); break; }
				if ( level >= 2 && Trust.All.TryGetValue( p.Id, out var close ) && secrets.Add( p.Id ) ) { lines.AddRange( close.Secret ); Facts.Add( (Day, p.Id, close.SecretFact) ); break; }
				var stage = talkStage.GetValueOrDefault( p.Id ); var talk = p.Talks[Math.Min( stage, p.Talks.Length - 1 )];
				lines.AddRange( talk.Lines ); talkStage[p.Id] = stage + 1; if ( stage < p.Talks.Length ) Facts.Add( (Day, p.Id, talk.Fact) );
				break;
		}
		return lines;
	}
	bool calmed;
	string Tell( string[] templates, Person p ) => string.Format( Pick( templates ), p.Name, p.NameObj );
	string Gossip( Visit v )
	{
		var later = Today.Where( x => x.Outcome == Outcome.Open && x != v && Today.IndexOf( x ) > Today.IndexOf( v ) ).ToList();
		var evil = later.Where( x => x.Walker ).ToList(); var good = later.Where( x => !x.Walker ).ToList(); string rumor;
		if ( v.Walker ) rumor = good.Count > 0 ? Tell( People.RumorWalker, Pick( good ).Person ) : null;
		else if ( evil.Count > 0 && Chance( .65 ) ) rumor = Tell( People.RumorWalker, Pick( evil ).Person );
		else if ( Gone.Count > 0 && Chance( .4 ) ) return Tell( TalkText.Missing, People.Get( Pick( Gone.ToList() ) ) );
		else rumor = good.Count > 0 ? Tell( People.RumorHuman, Pick( good ).Person ) : null;
		if ( rumor is null ) return Pick( TalkText.Alone );
		Rumors.Add( (Day, v.Person.Name, rumor) ); return rumor;
	}

	// ------------------------------------------------------------ Nerven
	/// <summary>0 bis 10. Wer keine Nerven mehr hat, sieht Dinge und schließt schlecht ab.</summary>
	public int Nerves { get; private set; } = 9;
	void Nerve( int d ) => Nerves = Math.Clamp( Nerves + d, 0, MaxNerves );
	public string NervesText => Nerves switch { >= 8 => "ruhig", >= 6 => "angespannt", >= 4 => "zittrig", >= 2 => "am Ende", _ => "nicht mehr da" };
	/// <summary>Sieht man schon Dinge, die nicht da sind?</summary>
	public bool Seeing => Nerves <= 4;
	// ---- Schuld: Was man heute getan hat, kommt abends im Spiegel zurück
	int guiltToday, memory, mirrorTurn; readonly List<string> deeds = new(); readonly HashSet<string> sighted = new(), told = new();
	void Deed( string text, int guilt ) { deeds.Add( text ); guiltToday += guilt; }
	/// <summary>0 = heute nichts Schlimmes getan. Nur dann bleibt das Spiegelbild das eigene.</summary>
	public int Guilt => guiltToday <= 0 ? 0 : Math.Min( 5, guiltToday + Innocents / 3 );
	/// <summary>Jeder Blick zeigt das Nächste: erst die Taten des Tages, dann das Leben davor.</summary>
	public string LookInMirror()
	{
		if ( mirrorTurn == 0 && deeds.Count == 0 && Day > 1 && Chance( .15 ) ) { mirrorTurn++; return Pick( Mirror.Clean ); }
		if ( mirrorTurn < deeds.Count ) return deeds[mirrorTurn++];
		mirrorTurn++; if ( Guilt > 0 && Nerves <= 3 && Chance( .5 ) ) return Pick( Mirror.Broken );
		return Mirror.Memories[memory++ % Mirror.Memories.Length];
	}
	/// <summary>Stücke der Wahrheit, die Skinwalker zurückgelassen haben.</summary>
	public List<string> Relics { get; } = new();

	// ------------------------------------------------------------ Laptop
	readonly List<string> ordered = new(); readonly HashSet<string> owned = new();
	public IReadOnlyCollection<string> Ordered => ordered;
	public bool Owns( string id ) => owned.Contains( id );
	readonly Dictionary<string, int> boughtCount = new(), boughtDay = new();
	/// <summary>Wie oft geliefert und seit wann. Damit steht es sichtbar in der Wohnung.</summary>
	public int Count( string id ) => boughtCount.GetValueOrDefault( id );
	public int DaysOwned( string id ) => boughtDay.TryGetValue( id, out var d ) ? Day - d : 0;
	public int Soups { get; private set; } = 3;
	/// <summary>Beruhigungstropfen stehen nur einen Tag da.</summary>
	public bool DropsHere => boughtDay.TryGetValue( "tropfen", out var d ) && d == Day;
	Security reserved = Protection[0];
	/// <summary>Schutz festlegen. Das Geld dafür gibt der Laptop nicht mehr her.</summary>
	public void Reserve( Security s ) => reserved = s;
	public int Spendable => Money - Price( reserved );
	/// <summary>Seit Aylin weg ist, kostet jede Lieferung extra.</summary>
	public int OfferPrice( Offer o ) => o.Price + (Gone.Contains( "paketbotin" ) ? 300 : 0);
	public bool CanOrder( Offer o ) => Spendable >= OfferPrice( o ) && !ordered.Contains( o.Id ) && !(o.Once && Owns( o.Id ));
	public void Order( Offer o ) { if ( !CanOrder( o ) ) return; Money -= OfferPrice( o ); ordered.Add( o.Id ); }
	/// <summary>Was heute früh vor der Tür lag.</summary>
	public string Parcel { get; private set; } = "";
	void Deliver()
	{
		if ( Wounded && Day - woundDay >= 3 ) Wounded = false;   // drei Tage, dann ist es nur noch eine Narbe
		calmed = false; filmSeen = false; mirrorTurn = 0; Parcel = "";
		if ( ordered.Count > 0 )
		{
			Parcel = (Gone.Contains( "paketbotin" ) ? "Ein Fremder hat geliefert: " : IsReplaced( "paketbotin" ) ? "Aylin hat geliefert. Sie stand schon seit Stunden da: " : "Aylin hat geliefert: ") + string.Join( ", ", ordered.Select( x => Online.Get( x ).Name ) ) + ".";
			foreach ( var id in ordered ) { if ( Online.Get( id ).Once ) owned.Add( id ); boughtCount[id] = Count( id ) + 1; boughtDay[id] = Day; if ( id == "suppe" ) Soups += 3; if ( id == "futter" ) CatFood += Gisela.TinsPerOrder; Nerve( id switch { "tropfen" => 3, "puzzle" or "pflanze" => 2, _ => 0 } ); }
			ordered.Clear();
		}
		CatDay();
		if ( Day > 1 ) { if ( Day > 3 ) Nerve( -1 ); if ( Owns( "radio" ) ) Nerve( 1 ); }
	}

	// ------------------------------------------------------------ Ärger
	readonly List<int> troubles = new(); readonly HashSet<string> hadTrouble = new(); public int Lost { get; private set; }
	bool agencyAngry, larryGrudge;
	int Loss( float share, int min ) => Math.Min( Money, (int)(Math.Max( min, Money * share ) / 10) * 10 );
	bool asking, stayed;
	/// <summary>Larry war so eine gute Seele, dass er lange nichts gemerkt hat. Jetzt bittet er.</summary>
	bool PleaDue => Day >= Agent.SecondDay && ColleagueInside && !colleagueWalker && CatDead && Gone.Count >= 6 && !hadTrouble.Contains( "bitte" );
	/// <summary>Kommt nach diesem Kunden etwas dazwischen?</summary>
	public Trouble NextTrouble( int customersDone )
	{
		if ( PleaDue && customersDone >= Today.Count ) { hadTrouble.Add( "bitte" ); return new( "bitte", "Larry", $"textures/people/larry_base.png", Colleague.Plea, "Den Knopf drücken", "Nein sagen und bei ihm bleiben", 0 ); }
		if ( asking && ColleagueInside && customersDone < Today.Count )
		{
			asking = false; lastAsk = Day;
			return colleagueWalker ? new( "frage_falsch", "Larry", $"textures/people/larry_{ColleagueLook}.png", Colleague.AskWalker, "'Woher weißt du, dass er Hunger hatte?'", "Nicken", 0 )
				: new( "frage", "Larry", $"textures/people/larry_{ColleagueLook}.png", Colleague.AskHuman, "'Ja. Ich hab's gesehen.'", "'Nein. Ich hab nichts gesehen.'", 0 );
		}
		if ( !troubles.Remove( customersDone ) ) return null;
		var l = new List<string> { "amt", "strom", "falschgeld", "kuehlung" };
		if ( ColleagueInside && !CatDead && !CatHere ) l.Add( "gisela" ); if ( Day >= 3 ) { l.Add( "ueberfall" ); l.Add( "abgabe" ); } if ( !Gone.Contains( "monteur" ) ) l.Add( "rohr" ); if ( Loose > 0 ) l.Add( "anton" );
		l.RemoveAll( x => hadTrouble.Contains( x ) ); if ( l.Count == 0 ) return null;
		var id = Day >= 3 && l.Contains( "gisela" ) ? "gisela" : Pick( l ); hadTrouble.Add( id ); int c;
		switch ( id )
		{
			case "amt": c = Loss( .28f, 900 + Day * 200 ); return new( id, "Herr Vogel, Ordnungsamt", "textures/people/vogel_base.png", $"Guten Tag. Ihre Fluchtwege sind zu schmal, Ihre Auslage zu breit, und das Ende der Welt ist nicht angemeldet. Das macht {Euro( c )}.", $"Zahlen ({Euro( c )})", "Widersprechen", c );
			case "strom": c = Loss( .22f, 800 + Day * 180 ); return new( id, "Brief der Stadtwerke", "textures/people/vogel_base.png", $"Wegen der vielen dunklen Häuser verteilen wir die Kosten auf die hellen. Nachzahlung: {Euro( c )}. Sonst drehen wir ab.", $"Zahlen ({Euro( c )})", "Nicht zahlen (morgen -4 Energie)", c );
			case "falschgeld": c = Loss( .25f, 700 + Day * 200 ); return new( id, "Die Kasse", "textures/world/money.png", $"Zwischen den Scheinen liegen nasse Blätter. Sie waren heute Morgen noch Geld. Es fehlen {Euro( c )}.", $"Abschreiben ({Euro( c )})", "Alles nachzählen (-3 Energie)", c );
			case "kuehlung": c = Loss( .24f, 800 + Day * 180 ); return new( id, "Das Kühlregal", "textures/products/mett.png", $"Die Kühlung ist ausgefallen. Alles ist warm. Das Fleisch hat sich bewegt. Neue Ware kostet {Euro( c )}.", $"Alles wegwerfen ({Euro( c )})", "Trotzdem verkaufen (Nerven -2)", c );
			case "gisela": c = Loss( .3f, 900 + Day * 200 ); return new( id, "Larry", $"textures/people/larry_{ColleagueLook}.png", $"Du ... ich brauch Geld. Gisela frisst nicht mehr, der Tierarzt will {Euro( c )}. Ich weiß, wie das klingt. Ich hab sonst keinen, den ich fragen kann.", $"Geben ({Euro( c )})", "Nein sagen", c );
			case "ueberfall": c = Loss( .45f, 1200 ); return new( id, "Ein Mann mit Strumpfmaske", "textures/people/agent_shades.png", "Kasse auf. Bitte. Ich hab sowas noch nie gemacht. Ich hab zwei Töchter und keine Tür mehr.", $"Kasse öffnen ({Euro( c )})", Bullets > 0 ? "Pistole zeigen (Nerven -2)" : "Sich weigern (Nerven -3)", c );
			case "abgabe": c = Loss( .25f, 1000 + Day * 150 ); return new( id, "Der Mann im Anzug", "textures/people/agent_base.png", $"Sonderabgabe. Die Särge sind teurer geworden. {Euro( c )}. Sie können natürlich ablehnen. Wir merken uns das.", $"Zahlen ({Euro( c )})", "Ablehnen (Schutz heute +40 %)", c );
			case "rohr": c = Loss( .24f, 800 + Day * 150 ); return new( id, "Dirk Basler, Monteur", "textures/people/monteur_base.png", $"Tach. Oben bei Ihnen läuft Wasser durch die Decke. Im Rohr steckt was. Haare, glaube ich. Viele. Mach ich Ihnen für {Euro( c )}.", $"Machen lassen ({Euro( c )})", "Selbst hineingreifen (-4 Energie, Nerven -1)", c );
			default: c = Math.Min( Money, 500 ); return new( id, "Anton von der Straße", "textures/people/anton_base.png", $"Ich steh nachts an meiner Tonne und sehe, wer schläft und wer nur so tut. Haben Sie {Euro( c )}? Ich frag nicht gern.", $"Geben ({Euro( c )})", "Wegschicken", c );
		}
	}
	static string Euro( int cents ) => $"{cents / 100},{cents % 100:00} €";
	void Pay( int c ) { c = Math.Min( c, Money ); Money -= c; Lost += c; }
	/// <summary>Entscheidung treffen. Gibt zurück, was daraus wird.</summary>
	public string Settle( Trouble t, bool first )
	{
		switch ( t.Id )
		{
			case "bitte":
				if ( first ) { ColleagueHere = ColleagueInside = false; CalledForLarry = true; mercy = DreamTonight = true; Deed( Mirror.Called, 3 ); Nerve( -3 ); return Colleague.PleaCalled; }
				LarryStays = stayed = true; Nerve( -1 ); deeds.Add( Mirror.Stayed ); return Colleague.PleaStay;
			case "frage":
				if ( first ) { Deed( Mirror.Confessed, 1 ); Nerve( -1 ); return Colleague.AnswerSeen; }
				if ( knewIt ) Deed( Mirror.Lied, 1 ); else deeds.Add( Mirror.Blind ); return Colleague.AnswerBlind;
			case "frage_falsch": return first ? Colleague.AnswerWalkerAsk : Colleague.AnswerWalkerNod;
		}
		if ( first && t.Id != "anton" ) Pay( t.Cost );
		switch ( t.Id )
		{
			case "amt": if ( first ) return "Er stempelt drei Formulare. Eines davon ist leer. Er stempelt es besonders gründlich."; if ( Chance( .4 ) ) return "Er sieht Sie lange an. 'Sie sind der Erste, der sich noch wehrt.' Dann geht er, ohne Bescheid."; Pay( t.Cost * 3 / 2 ); return $"Widerspruchsgebühr. Es kostet jetzt {Euro( t.Cost * 3 / 2 )}.";
			case "strom": if ( first ) return "Das Licht bleibt an. Vorerst. Bei Ihnen."; tired = 4; return "Um Mitternacht geht oben die Heizung aus. Sie werden schlecht schlafen.";
			case "falschgeld": if ( first ) return "Sie kehren das Laub zusammen. Es ist noch warm."; Energy = Math.Max( 0, Energy - 3 ); var half = t.Cost / 20 * 10; Pay( half ); return $"Sie zählen jeden Schein zweimal. Am Ende fehlen nur {Euro( half )}. Manche Blätter hatten Adern.";
			case "kuehlung": if ( first ) return "In der Tonne raschelt es noch eine Weile."; Nerve( -2 ); return "Niemand beschwert sich. Das ist das Schlimme.";
			case "gisela":
				vetDay = Day; vetPaid = first; if ( !first && !colleagueWalker ) Deed( Mirror.NoVet, 1 );
				if ( first ) { Nerve( 1 ); return colleagueWalker ? "'Danke', sagt er. Er steckt die Scheine nicht ein. Er steckt sie in den Mund." : "Er umarmt Sie. Er riecht nach Kakao und Katze. 'Das vergess ich dir nie.'"; }
				larryGrudge = true; return "'Schon gut', sagt er. Er sieht dabei die Kasse an, nicht Sie.";
			case "ueberfall": if ( first ) return "Er zählt nicht nach. An der Tür sagt er: 'Entschuldigung.' Und dann, leiser: 'Schönen Abend noch.'"; Nerve( Bullets > 0 ? -2 : -3 ); return Bullets > 0 ? "Er sieht die Pistole und fängt an zu weinen. Dann ist er weg. Sie haben auf einen Menschen gezielt und hätten es getan." : "Er steht da mit einem Küchenmesser. Sie sehen sich lange an. Dann geht er. Ihre Hände hören nicht auf zu zittern.";
			case "abgabe": if ( first ) return "Er zählt nicht nach. 'Sie sind ein guter Mensch', sagt er. 'Das sagen wir jedem.'"; agencyAngry = true; return "Er nickt. Draußen notiert er etwas. Es dauert länger als Ihr Name.";
			case "rohr": if ( first ) return "Er zieht einen Zopf aus dem Rohr. Er ist geflochten. 'Kommt vor', sagt Dirk. Es kommt nicht vor."; Energy = Math.Max( 0, Energy - 4 ); Nerve( -1 ); return "Sie greifen hinein. Etwas greift zurück. Dann läuft das Wasser wieder ab.";
			default:
				if ( !first ) return "Er nickt. 'Hätte ich auch so gemacht', sagt er. 'Früher.'";
				Money -= t.Cost; var w = Pick( People.All.Where( x => IsReplaced( x.Id ) ).ToList() ); Rumors.Add( (Day, "Anton", $"{w.Name} schläft nicht mehr. Steht die ganze Nacht am Fenster.") ); return $"'{w.Name}', sagt er. 'Schläft nicht mehr. Steht die ganze Nacht am Fenster und übt Winken.'";
		}
	}
	int tired, lastAsk = -9, vetDay = -9; bool knewIt, vetPaid, vetGreeted, mercy, catDiedTonight;
	public bool CatDead { get; private set; }
	/// <summary>Wohnt Gisela bei einem?</summary>
	public bool CatHere { get; private set; }
	/// <summary>Ohne Tierarzt: Sie liegt nur noch da.</summary>
	public bool CatSick { get; private set; }
	public int CatFood { get; private set; }
	public bool CatHungry { get; private set; }
	/// <summary>Ist sie bei einem gestorben? Dann steht der Karton unter dem Fenster.</summary>
	public bool CatBuried { get; private set; }
	bool catNew, petted, sawHerOff, tellLarry; string catNight = ""; int waited;
	/// <summary>Erster Satz des Tages, wenn es um sie geht.</summary>
	public string CatMorning { get; private set; } = "";
	void CatMovesIn( bool sick = false ) { if ( CatDead ) return; if ( !CatHere ) CatFood = Gisela.StartFood; CatHere = true; CatSick = sick; }
	/// <summary>Nachts die Tür aufgemacht.</summary>
	public void LetCatIn() { CatMovesIn(); catNew = true; Nerve( 1 ); }
	public bool CanPet => CatHere && !petted && !CatHungry;
	/// <summary>Abends bei ihr sitzen. Wenn sie stirbt, ist das alles, was man tun kann.</summary>
	public string PetCat()
	{
		if ( petted ) return ""; petted = true; if ( CatSick ) { sawHerOff = true; deeds.Add( Gisela.MirrorStay ); return Gisela.Stay; }
		Nerve( 1 ); return Pick( Gisela.Pet );
	}
	/// <summary>Neuer Tag: fressen, warten, oder nicht mehr aufwachen.</summary>
	void CatDay()
	{
		petted = false; CatMorning = catNight; catNight = ""; if ( !CatHere ) return;
		CatHungry = CatFood <= 0; if ( CatFood > 0 ) CatFood--;
		if ( !ColleagueHere && CatMorning.Length == 0 && waited < Gisela.Waiting.Length ) CatMorning = Gisela.Waiting[waited++];
	}
	void CatDies( string text ) { CatDead = CatBuried = true; CatHere = CatSick = false; catNight = text; tellLarry = !colleagueWalker && ColleagueHere; }
	/// <summary>Was Gisela von jemandem an der Kasse hält: 1 faucht, -1 mag, 0 schläft. Sie irrt sich selten, aber sie irrt sich.</summary>
	int CatThinks( bool walker ) => !CatHere || CatSick || CatHungry ? 0 : Chance( walker ? .36 : .05 ) ? 1 : !walker && Chance( .22 ) ? -1 : 0;
	/// <summary>Hat man für ihn den Knopf gedrückt, oder ist man bei ihm geblieben?</summary>
	public bool CalledForLarry { get; private set; }
	public bool LarryStays { get; private set; }
	/// <summary>Lebt er am Ende noch und ist er noch er?</summary>
	public bool LarryAlive => ColleagueHere && !colleagueWalker;

	public bool CanDrink => DrinksToday < DrinksPerDay && Money >= DrinkPrice && Energy < MaxEnergy;
	public void Drink() { if ( !CanDrink ) return; Money -= DrinkPrice; DrinksToday++; Energy = Math.Min( MaxEnergy, Energy + DrinkEnergy ); }

	public void Serve( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Served; Money += v.Total + v.Tip; History.Add( (Day, v) );
		if ( v.Walker )
		{
			Fed++; Threat += 6f; if ( v.FlawFound ) { Nerve( -1 ); Deed( string.Format( Pick( Mirror.Knowing ), v.Person.Name ), 1 ); }   // man wusste es
			if ( ColleagueInside && Day >= 2 && Day - lastAsk >= 2 && Chance( .75 ) ) { asking = true; knewIt = v.FlawFound; }
		}
		Echo = ""; var n = Natures.Of( v.Person.Id ).Temper; var silent = v.Talked.Count == 0 && v.Checked.Count == 0 && v.Cart.Count( x => x.Asked ) <= 1;
		if ( n == Temper.Quiet && silent && !v.Walker ) { Feel( v, 2 ); Note( v, Natures.Peace ); Echo = Pick( Natures.Quiet ); }
		else if ( n == Temper.Talks && v.Talked.Count == 0 && !v.Walker ) Note( v, Natures.Ignored ); else if ( !v.Angry ) Feel( v, 1 );
		if ( v.Gift ) Energy = Math.Min( MaxEnergy, Energy + GiftEnergy );
	}

	public void Report( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Reported; History.Add( (Day, v) ); Gone.Add( v.Person.Id );
		if ( v.Walker ) { Caught++; Threat = Math.Max( 0, Threat - 3 ); Relics.Add( v.Person.Id ); }
		else { Innocents++; Deed( string.Format( Pick( Mirror.Innocent ), v.Person.Name ), 1 ); Nerve( TrustLevel( v.Person.Id ) >= 2 ? -3 : -2 ); }
	}

	// ------------------------------------------------------------ Nacht
	/// <summary>Nach Ladenschluss: Miete, neue Opfer, dann stehen die News fest.</summary>
	public void CloseShop()
	{
		ColleagueEvening(); Money = Math.Max( 0, Money - Rent ); shownDay = Math.Min( Day + 1, LastDay ); hints.Clear();
		Threat = Math.Min( 100, Threat + 2 + Loose * 1.1f ); if ( Day < LastDay ) Spread();
	}

	/// <summary>
	/// Die Lawine. Jeder freie Skinwalker holt sich vielleicht einen Nachbarn, satte fast sicher.
	/// Dazu kommt jede Nacht jemand von unten. Wer übersehen wird, ist morgen zu zweit.
	/// </summary>
	void Spread()
	{
		var fed = Today.Where( x => x.Walker && x.Outcome == Outcome.Served ).Select( x => x.Person.Id ).ToHashSet();
		foreach ( var id in People.All.Select( x => x.Id ).Where( IsReplaced ).ToList() ) if ( Chance( (fed.Contains( id ) ? .4 : .14) + Day * .015 ) ) Take( Town.Of( id ).Street );
		var fresh = Late ? Chance( .5 ) ? 1 : 0 : Chance( Day >= 4 ? .3 : .4 ) ? 2 : 1; for ( var i = 0; i < fresh; i++ ) Take( null );
	}
	void Take( string street )
	{
		var free = People.All.Where( x => !Gone.Contains( x.Id ) && !replaced.ContainsKey( x.Id ) ).ToList(); if ( free.Count == 0 ) return;
		var near = free.Where( x => x.Street == street ).ToList(); var p = Pick( near.Count > 0 && Chance( .75 ) ? near : free );
		replaced[p.Id] = Day; hints.Add( p.Street );
	}

	public int Price( Security s ) => (int)(s.BasePrice * (1 + .1f * Math.Clamp( Day - 1, 0, 5 )) * (agencyAngry ? 1.4f : 1) / 50) * 50;
	// ---- Larry
	/// <summary>Arbeitet er überhaupt noch hier?</summary>
	public bool ColleagueHere { get; private set; } = true;
	/// <summary>Ist er heute im Laden?</summary>
	public bool ColleagueInside { get; private set; }
	public bool ColleagueUnmasked { get; private set; }
	public bool DreamTonight { get; private set; }
	public const int MaxTests = 2, ColleagueEnergy = 2;
	public int TestsLeft { get; private set; }
	bool colleagueWalker, refused, dreamMorning, whispered; int stolen;
	string colleagueLook = "base";
	public string ColleagueLook => colleagueLook;

	void ColleagueMorning()
	{
		CatAtDoor = !CatHere || CatSick || CatHungry || !ColleagueHere || Day < 2 ? "" : Chance( .25 ) ? Gisela.AtDoorUnsure : colleagueWalker ? Gisela.AtDoorWalker : Gisela.AtDoorHuman;
		TestsLeft = MaxTests; whispered = false; ColleagueInside = Day == 1; ColleagueUnmasked = false; ColdNight = false;
		// manchmal sieht man es ihm an, meistens nicht
		colleagueLook = colleagueWalker && Chance( .55 ) ? Pick( new[] { "frown", "frown", "eyes", "teeth" } ) : "base";
	}
	public string ColleagueGreeting()
	{
		if ( stayedGreeting ) { stayedGreeting = false; return Colleague.AfterStay; }
		if ( tellLarry ) { tellLarry = false; return Gisela.TellLarry; }
		if ( catNew ) { catNew = false; return colleagueWalker ? Gisela.MorningWalker : Gisela.MorningHuman; }
		if ( catDiedTonight ) { catDiedTonight = false; return colleagueWalker ? Colleague.CatDiedWalker : Colleague.CatDied; }
		if ( vetDay == Day - 1 && !vetGreeted ) { vetGreeted = true; if ( !colleagueWalker && !CatDead ) { CatMovesIn( !vetPaid ); return vetPaid ? Gisela.BroughtHealthy : Gisela.BroughtSick; } return vetPaid ? colleagueWalker ? Colleague.VetPaidWalker : Colleague.VetPaid : colleagueWalker ? Colleague.VetRefusedWalker : Colleague.VetRefused; }
		if ( dreamMorning ) { dreamMorning = false; return Colleague.KnockAfterDream; }
		if ( colleagueWalker && Chance( .6 ) ) return Pick( Colleague.KnockWalker );
		if ( refused ) return Colleague.KnockAfterRefusal;
		var knock = Late ? Colleague.KnockLate : Chance( .7 ) ? Colleague.KnockEarly : Colleague.Knock;
		return Pick( CatHere || CatDead ? knock.Where( x => !x.Contains( "Gisela" ) ).ToArray() : knock );   // sie wohnt nicht mehr bei ihm
	}
	readonly HashSet<int> tested = new();
	public bool Tested( int i ) => tested.Contains( i );
	public string TestColleague( int i )
	{
		if ( TestsLeft <= 0 || !tested.Add( i ) ) return null;
		TestsLeft--; var t = Colleague.Tests[i];
		if ( CatDead && !colleagueWalker && i is 0 or Colleague.CatTest && CatDead && !colleagueWalker ) return "Gisela ist tot. Das weißt du doch. ... Frag mich bitte was anderes.";
		if ( CatSick && !colleagueWalker && i is 0 or Colleague.CatTest && CatSick && !colleagueWalker ) return Gisela.AskSick;
		if ( CatHere && !CatSick && !colleagueWalker && i is 0 or Colleague.CatTest && CatHere && !CatSick && !colleagueWalker ) return i == 0 ? Gisela.AskHow : Gisela.AskNight;
		if ( i == Colleague.CatTest && !colleagueWalker && catCame ) return Colleague.CatRan;
		return Pick( colleagueWalker && Chance( .8 ) ? t.Walker : t.Human );   // er lernt schnell, eine Antwort kann stimmen
	}
	/// <summary>Reinlassen oder nicht. spoken = er sagt es, sonst sieht man es.</summary>
	public string DecideColleague( bool letIn, out bool spoken )
	{
		tested.Clear(); spoken = true; refused = !letIn; ColleagueInside = letIn;
		if ( letIn ) { if ( colleagueWalker ) return Colleague.LetInWalker; Energy = Math.Min( MaxEnergy, Energy + ColleagueEnergy ); return Colleague.LetInHuman; }
		if ( !colleagueWalker ) { Deed( Mirror.ColdDoor, 1 ); ColdNight = true; return Colleague.RefuseHuman; }
		spoken = false; ColleagueHere = false; ColleagueUnmasked = true; if ( takenAfterRefusal ) deeds.Add( Mirror.LarryGone ); return Colleague.RefuseWalker;
	}
	bool takenAfterRefusal, stayedGreeting;
	/// <summary>Man hat den echten Larry heute draußen stehen lassen. Er steht abends noch da.</summary>
	public bool ColdNight { get; private set; }
	/// <summary>Füllt der falsche Larry die Regale auf?</summary>
	public bool StocksWrong => colleagueWalker;
	public string ColleagueSmallTalk() => colleagueWalker ? Pick( new[] { "Ich räume ein. Alles nach Farbe. Nach Haut.", "Du riechst müde.", "Wie viele Zimmer hast du hinten?" } )
		: Late ? Pick( new[] { "Ich räum einfach weiter ein. Wenn die Regale voll sind, sieht es aus, als käme noch wer.", "Weißt du noch, als ich gesagt hab, die sind im Urlaub? Mann.", "Kannst du mir was Normales sagen? Irgendwas mit Dosen." } )
		: Pick( new[] { "Wenn ich noch eine Dose sehe, werde ich selbst eine.", "Hast du heute überhaupt schon was gegessen?", "Du machst das gut. Ehrlich.", "Ich glaub ja, die Leute sind einfach müde. Darum gucken die so.", "Der Agenturwagen fährt dauernd. Die haben bestimmt Tag der offenen Tür.", "Kapitän Krümel sagt immer: Wer lacht, hat noch Zähne!" } );
	/// <summary>Einmal am Tag ein Hinweis. Der falsche Larry zeigt auf Menschen.</summary>
	public string Whisper( Visit v )
	{
		if ( !ColleagueInside || whispered || !Briefed || Day == 1 || v.Walker == colleagueWalker || !Chance( .6 ) ) return null;
		whispered = true; return Pick( Colleague.Whisper );
	}
	void ColleagueEvening()
	{
		stolen = 0; if ( !ColleagueHere ) return;
		if ( ColleagueInside && colleagueWalker ) { stolen = Money / 3 / 10 * 10; Threat = Math.Min( 100, Threat + 5 ); }
		else if ( ColleagueInside && larryGrudge ) { stolen = Money / 4 / 10 * 10; larryGrudge = false; }   // Tierärzte wollen Bargeld
		if ( stolen > 0 ) Pay( stolen );
		// Gisela: Ohne Tierarzt schafft sie es nicht lange, mit Tierarzt nicht ewig
		if ( !CatDead && !CatHere && !colleagueWalker && (vetDay > 0 && !vetPaid && Day > vetDay || Day >= Agent.SecondDay - 1 && Chance( .5 )) ) { CatDead = catDiedTonight = true; }
		if ( stayed ) stayedGreeting = true; if ( LarryStays ) return;
		// ab hier kippt es: Larry ist in Gefahr, und die Albträume fangen an
		if ( !Tipped && Day >= 2 && (Threat >= 28 || Loose >= 4 || Day >= 4) ) { Tipped = true; DreamTonight = true; if ( Chance( .35 ) ) Take(); }
		else if ( !colleagueWalker && (Tipped || ColdNight) && Chance( (Tipped ? .12 : 0) + (ColdNight ? .5 : 0) ) ) Take();
		void Take() { colleagueWalker = true; takenAfterRefusal = ColdNight; }
	}
	/// <summary>Ist die Lage schon gekippt?</summary>
	public bool Tipped { get; private set; }
	/// <summary>Er kommt im Traum, um sich zu bedanken. Das ist schlimmer.</summary>
	public bool MercyDream => mercy;
	bool filmSeen; public int FilmNights { get; private set; } public bool FilmSeen => filmSeen;
	/// <summary>Immer derselbe Film. Etwas Vertrautes. Gibt den Text zum Ende.</summary>
	public string WatchFilm() { if ( !filmSeen ) { filmSeen = true; FilmNights++; Nerve( 1 ); } return Lore.FilmEnd[Math.Clamp( FilmNights - 1, 0, Lore.FilmEnd.Length - 1 )]; }
	public void WakeUp() { mercy = false; DreamTonight = false; dreamMorning = ColleagueHere; Nerve( -1 ); }
	/// <summary>Kratzt heute Nacht Gisela an der Tür?</summary>
	public bool CatTonight { get; private set; }
	bool catCame; public void CatDone() => CatTonight = false;
	public void SawCat() => Rumors.Add( (Day + 1, "Nachts gesehen", "Gisela hat um 4:41 Uhr an der Glastür gekratzt.") );
	public void Soup() { if ( Soups <= 0 ) return; Soups--; Energy = Math.Min( MaxEnergy, Energy + 1 ); }
	public void Breathe() => Nerve( 1 );
	/// <summary>Für die Häuser: Was wohnt bei Larry?</summary>
	public HomeState LarryHouse => !ColleagueHere || LarryStays ? HomeState.Dark : colleagueWalker && catCame ? HomeState.Cold : HomeState.Lit;

	// ---- Er
	/// <summary>Wie oft er schon da war.</summary>
	public int VisitCount { get; private set; }
	/// <summary>Kommt er heute Nacht? Steht nach Sleep fest.</summary>
	public bool VisitTonight { get; private set; }
	/// <summary>Was er aus Gesprächen über einen gelernt hat. Macht ihn dauerhaft stärker.</summary>
	public int Bond { get; private set; }
	public const int MaxTopics = 3, TopicBond = 1;
	int askedTonight, quietNights;
	/// <summary>Steht das Netz der Agentur heute Nacht?</summary>
	public bool NetReady => Informed && Day >= Agent.NetDay && Tonight.Strength >= 74;
	/// <summary>1..5: wie ähnlich er einem sieht.</summary>
	public int DoubleStage => Math.Clamp( Day, 1, 5 );
	public Security Tonight { get; private set; } = Protection[0];
	public DoubleScript Script => Day >= LastDay ? DoubleTalk.Scripts[^1] : DoubleTalk.Scripts[Math.Clamp( VisitCount, 0, DoubleTalk.Scripts.Length - 2 )];
	/// <summary>Nacht vor Tag 1 und letzte Nacht sicher, dazwischen je nach Gefahr auf den Straßen.</summary>
	public float VisitChance => Day <= 1 || Day >= Agent.NetDay || quietNights > 0 ? 1 : Math.Clamp( .5f + Threat * .006f, 0, .95f );
	float ExpectedAttack => 5 + 4.2f * Math.Min( Day, 7 ) + 1.5f * Math.Max( 0, Day - 7 ) + Threat * .45f + Math.Min( 8, Bond * .6f ) + (Nerves <= 2 ? 10 : 0) - (Owns( "riegel" ) ? 10 : 0);
	/// <summary>Ein falscher Larry schließt nachts von innen auf.</summary>
	float Sabotage => ColleagueInside && colleagueWalker ? 12 : 0;

	/// <summary>Seine Begrüßung samt Kommentar zum heutigen Tag.</summary>
	public List<string> DoubleOpening()
	{
		var l = Script.Opening.ToList(); if ( VisitCount == 0 ) return l;
		var innocent = Today.FirstOrDefault( x => !x.Walker && x.Outcome == Outcome.Reported )?.Person.NameObj;
		var fed = Today.FirstOrDefault( x => x.Walker && x.Outcome == Outcome.Served )?.Person.NameObj;
		l.Add( innocent is not null && fed is not null ? string.Format( DoubleTalk.SawBoth, innocent, fed ) : innocent is not null ? string.Format( DoubleTalk.SawInnocent, innocent )
			: fed is not null ? string.Format( DoubleTalk.SawFed, fed ) : DoubleTalk.SawPerfect );
		if ( CatHere && !toldCat ) { toldCat = true; l.Add( Gisela.Him ); }
		return l;
	}
	bool toldCat;
	/// <summary>Was Gisela morgens an der Glastür sieht. Ganz sicher ist sie sich nicht immer.</summary>
	public string CatAtDoor { get; private set; } = ""; public bool CatHissesAtLarry => CatAtDoor == Gisela.AtDoorWalker;

	/// <summary>Eine Frage stellen. Er antwortet immer ehrlich und wird dabei stärker.</summary>
	public List<string> AskDouble( DoubleTopic topic )
	{
		Bond += TopicBond; askedTonight++; var l = topic.Answer.ToList(); if ( !topic.Hint ) return l;
		var names = People.All.Where( x => IsReplaced( x.Id ) ).Select( x => x.Name ).ToList();
		if ( names.Count == 0 ) { l.Add( "Keiner. Im Moment keiner. Wir sind heute Nacht erst wieder unterwegs." ); return l; }
		var name = Pick( names ); l.Add( $"{name}. Innen ist da niemand mehr." ); Rumors.Add( (Day + 1, "Er", $"{name} ist schon leer.") ); return l;
	}

	/// <summary>Das Gespräch ist vorbei, er versucht die Tür.</summary>
	public VisitOutcome ResolveVisit()
	{
		if ( !VisitTonight ) return VisitOutcome.Held;
		VisitTonight = false; VisitCount++; if ( NetReady && askedTonight >= 2 ) { Ending = Ending.Captured; return VisitOutcome.Held; }
		if ( VisitCount == 1 ) return VisitOutcome.Mock;      // er stellt sich nur vor
		if ( Tonight.Strength < 46 ) Nerve( -1 ); before = Wounded;
		var margin = Sabotage + ExpectedAttack * (.75f + .4f * (float)rng.NextDouble()) - Tonight.Strength;
		if ( margin <= 0 ) { if ( Day >= LastDay ) Ending = Ending.Survived; return VisitOutcome.Held; }
		if ( Wounded || margin > 26 && Day >= 4 ) { Ending = Ending.Killed; return VisitOutcome.Fatal; }
		Wounded = true; woundDay = Day; Nerve( -1 ); if ( Day >= LastDay ) Ending = Ending.Survived;
		return VisitOutcome.Breach;
	}
	bool before; int woundDay;
	/// <summary>Auf ihn schießen, während er hereinkommt. Hält ihn für diese Nacht auf.</summary>
	public bool ShootHim() { if ( Bullets <= 0 ) return false; Bullets--; Wounded = before; Ending = Day >= LastDay ? Ending.Survived : Ending.None; return true; }
	public string DangerText => ExpectedAttack switch { < 24 => "gering", < 40 => "mittel", < 58 => "hoch", _ => "extrem" };

	public List<TvLine> BuildNews()
	{
		var l = new List<TvLine>();
		if ( Day == 1 )
		{
			l.Add( new( "news", "SONDERSENDUNG", "Guten Abend. Es ist bestätigt: Etwas trägt die Haut von Menschen. Und es geht darin einkaufen." ) );
			l.Add( new( "news", "GESICHT GLEICH, GEWOHNHEIT NICHT", "Sie kopieren das Gesicht, nicht die Gewohnheiten. Merken Sie sich, was Ihre Stammkunden kaufen." ) );
		}
		{
			var reported = Today.Where( x => x.Outcome == Outcome.Reported ).ToList();
			foreach ( var v in reported.Take( 4 ) )
				l.Add( v.Walker ? new( "alarm", "MELDUNG BESTÄTIGT", $"{v.Person.Name}: Unter der Haut war nichts Menschliches mehr. Die Agentur dankt dem Laden." )
					: new( "news", "TRAGISCHER IRRTUM", $"{v.Person.Name} ({v.Person.Street}) war ein Mensch. {(TrustLevel( v.Person.Id ) >= 2 ? "In der Tasche fand man einen Zettel: 'Für meinen Freund an der Kasse.'" : Town.Of( v.Person.Id ).House)}" ) );
			if ( reported.Count > 4 ) l.Add( new( "news", "VIELE MELDUNGEN", $"{reported.Count} Festnahmen an einem Tag. Vor den Häusern stehen leere Schuhe." ) );
			if ( ColleagueUnmasked ) l.Add( new( "alarm", "LADENHILFE GEFUNDEN", $"Im Stadtpark fand man einen jungen Mann. Auf seiner Brust lag eine Katze ohne Fell und ließ niemanden heran. Er liegt dort seit Tagen. {(takenAfterRefusal ? "Zeugen sahen ihn zuletzt nachts vor einer Glastür. Er habe lange geklopft. Er habe dabei gelächelt." : "Heute Morgen wollte er zur Arbeit.")}" ) );
			if ( stolen > 0 ) l.Add( new( "news_wrong", "KASSE STIMMT NICHT", $"In Ihrer Kasse fehlen {stolen / 100},{stolen % 100:00} Euro. {(colleagueWalker ? "Ihr Kollege hat heute sehr gründlich aufgeräumt." : "Auf dem Boden der Schublade liegt ein Zettel: Es tut mir leid. Sie frisst wieder. L.")}" ) );
			if ( VisitCount > 0 && Day is (3 or 5) ) l.Add( new( "news_wrong", "ZEUGEN GESUCHT", "Mehrere Anwohner melden nachts einen Mann im grünen Kittel. Er winkt. Er soll einem Kassierer ähnlich sehen." ) );
			if ( mercy ) l.Add( new( "news", "EIN FREIWILLIGER", "Ein junger Mann ist heute aus freien Stücken mitgegangen. Er war ein Mensch. Er hat sich bei jedem vorgestellt und gefragt, ob wir hungrig sind." ) );
			var fed = Today.Count( x => x.Walker && x.Outcome == Outcome.Served );
			if ( fed == 1 ) l.Add( new( "city", "ANGRIFF IN DER NACHT", "Eine Familie wurde gefunden. Daneben eine Einkaufstüte. Aus Ihrem Laden." ) );
			if ( fed > 1 ) l.Add( new( "city", $"{fed} ANGRIFFE", $"{fed} Häuser stehen offen. Sie haben gut gegessen. Der Bon lag noch auf dem Tisch." ) );
			foreach ( var s in hints.Distinct().Take( 3 ) ) l.Add( new( "city", "SCHREIE GEMELDET", $"Anwohner hörten Schreie. Straße: {s}. Am Morgen grüßte dort jeder ganz normal." ) );
			var empty = Gone.Count; if ( empty >= 3 ) l.Add( new( "city", $"{empty} DUNKLE HÄUSER", empty < 6 ? "Der Bürgermeister bittet, nachts ein Licht brennen zu lassen. Damit es nach mehr aussieht." : "Der Bürgermeister bittet nicht mehr. Der Bürgermeister geht nicht ans Telefon." ) );
			l.Add( new( Threat >= 70 ? "news_true" : Threat >= 40 ? "news_wrong" : "news", "SCHUTZAGENTUR", Threat switch
			{
				< 25 => $"Auslastung {Threat:0} %. Die Lage ist unter Kontrolle.",
				< 50 => $"Auslastung {Threat:0} %. Die Teams arbeiten in Doppelschichten.",
				< 75 => $"Auslastung {Threat:0} %. Notrufe werden nicht mehr sofort beantwortet.",
				_ => $"Auslastung {Threat:0} %. Bei 100 % kommt niemand mehr. Zu niemandem.",
			} ) );
		}
		if ( Day == 6 ) l.Add( new( "news", "DURCHHALTEN", "Morgen trifft die Armee ein. Es ist nur noch ein Tag. Alles wird wieder, wie es war." ) );
		if ( Day == Agent.SecondDay ) l.Add( new( "news_true", "ES IST KEINE KRANKHEIT", "Die Regierung bestätigt alles. Prüfen Sie Ihre Angehörigen. Wenn Sie sicher sind, tun Sie es schnell. Wenn Sie nicht sicher sind ... Es tut uns leid. Hier steht nichts weiter." ) );
		if ( Day == 8 ) l.Add( new( "news_wrong", "LETZTE SENDUNG", "Ich lese Ihnen heute keine Zahlen vor. Mein Mann sitzt neben der Kamera. Er lächelt. Er hat früher nie gelächelt." ) );
		if ( Day == 9 ) l.Add( new( "static0", "KEIN SPRECHER", "Das Studio ist beleuchtet. Der Stuhl ist leer. Jemand hat einen Zettel auf den Tisch gelegt: BIN EINKAUFEN." ) );
		if ( Day >= LastDay ) { l.Add( new( "city", "DER ZUG", "Morgen früh, sechs Uhr zehn, Gleis eins. Es ist genug Platz." ) ); return l; }
		var sign = Catalog.Info( Plan.NewSign );
		l.Add( new( "news", "NEUES ANZEICHEN: " + sign.Title.ToUpperInvariant(), sign.News ) );
		l.Add( new( "news", "HINWEIS DER BEHÖRDE", Plan.PanicText ) );
		l.Add( new( "ad_" + Plan.AdProduct, "WERBUNG", Plan.AdText ) );
		return l;
	}

	/// <summary>Wie viele Nächte Uwe schon vor der Tür stand.</summary>
	public int GuardNights { get; private set; }
	public bool CanAfford( Security s ) => Money >= Price( s );

	/// <summary>Schlafen. Gibt den Text für die Nacht zurück.</summary>
	public string Sleep( Security s )
	{
		Energy = Math.Clamp( Energy / 2 + (Wounded ? 3 : 5) - tired - (Nerves <= 3 ? 1 : 0), 1, MaxEnergy ); tired = 0; Money = Math.Max( 0, Money - Price( s ) ); reserved = Protection[0]; agencyAngry = false; askedTonight = 0; if ( s.Strength == 46 ) GuardNights++;
		if ( CatHere && CatSick ) CatDies( sawHerOff ? Gisela.GoneWarm : Gisela.GoneAlone ); else if ( CatHere && Day >= Agent.SecondDay - 1 && Chance( CatHungry ? .4 : .16 ) ) CatDies( Gisela.GoneOld );
		if ( Threat >= 100 ) { Ending = Ending.Overrun; return "Sie rufen die Agentur an. Es klingelt. Es klingelt im Flur."; }
		if ( HumansLeft <= 0 && Alive < 8 ) { Ending = Ending.Survived; return "Morgen macht der Laden nicht auf. Es gibt niemanden mehr, der es bemerken würde. Sie packen den Aktenkoffer."; }
		if ( !Late && Loose * 4 > Alive * 3 ) { Ending = Ending.Overrun; return "Sie sehen aus dem Fenster. In jedem Haus steht jemand und winkt. Alle im selben Takt."; }
		catCame = CatTonight = Day >= 2 && ColleagueHere && !CatDead && !CatHere && !LarryStays && !(vetDay > 0 && !vetPaid) && Chance( colleagueWalker ? .8 : .2 ); Tonight = s; VisitTonight = rng.NextDouble() < VisitChance; quietNights = VisitTonight ? 0 : quietNights + 1;
		return DreamTonight ? "Sie schlafen sofort ein." : VisitCount == 0 ? "Sie schlafen schlecht. Dann klopft es." : VisitTonight ? "Es klopft. An der Glastür." : "Eine stille Nacht. Nur einmal geht jemand langsam am Fenster vorbei.";
	}
}
