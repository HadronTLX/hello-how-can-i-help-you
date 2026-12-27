public enum Behaviour { Habit, Ad, News, Odd, Skinwalker }
/// <summary>Wie gesprächig jemand heute ist.</summary>
public enum Mood { Hurry, Normal, Chatty }
public enum Outcome { Open, Served, Reported }
public enum Ending { None, Overrun, Killed, Survived }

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
	public string DoorNote = ""; public Sign? Sign;
	public int Tip; public Outcome Outcome;
	public Mood Mood; public bool Talked, Gift;
	/// <summary>Hat heute wirklich viel zu erzählen.</summary>
	public bool Rambles => Mood == Mood.Chatty && global::Rambles.All.ContainsKey( Person.Id );
	/// <summary>So viele kurze Nachfragen lässt die Person zu.</summary>
	public int Patience => Mood switch { Mood.Hurry => 1, Mood.Normal => 2, _ => 3 };
	public string MoodText => Mood switch { Mood.Hurry => "in Eile", Mood.Normal => "ansprechbar", _ => Rambles ? "sehr redselig" : "gesprächig" };
	public int Total => Cart.Sum( x => x.Product.Price );
}

public sealed record TvLine( string Image, string Head, string Text );
public sealed record Security( string Name, string About, int BasePrice, int Strength );

/// <summary>Kompletter Spielstand und alle Regeln. Kennt keine Grafik.</summary>
public sealed class Run
{
	public const int LastDay = 7, Rent = 900;
	/// <summary>Energie: Nachfragen und Gespräche kosten, Schlaf und Koingstrong füllen auf. Reicht nie für alle.</summary>
	public const int GiftEnergy = 3, MaxEnergy = 10, AskCost = 1, TalkCost = 4, DrinkEnergy = 4, DrinksPerDay = 2;
	public static readonly Security[] Protection =
	{
		new( "Kein Schutz", "Licht aus und hoffen.", 0, 0 ),
		new( "Türriegel", "Ein Techniker prüft Schloss und Rollladen.", 1400, 26 ),
		new( "Wachmann", "Ein Mann mit Lampe vor der Tür.", 2900, 46 ),
		new( "Agentur-Team", "Vier Leute. Keine Fragen.", 5200, 74 ),
	};

	readonly Random rng;
	public Run( int seed ) => rng = new Random( seed );

	public int Day { get; private set; }                  // 0 = Vorabend
	public int Money { get; private set; } = 2000;
	public int Energy { get; private set; } = 6;
	public int DrinksToday { get; private set; }
	public int DrinkPrice => 290 + DrinksToday * 150;
	/// <summary>Was man in Gesprächen erfahren hat.</summary>
	public List<(int Day, string PersonId, string Text)> Facts { get; } = new();
	public List<(int Day, string From, string Text)> Rumors { get; } = new();
	readonly Dictionary<string, int> trust = new(); readonly HashSet<string> secrets = new(), gifts = new();
	/// <summary>0 flüchtig, 1 bekannt, 2 vertraut, 3 befreundet.</summary>
	public int TrustLevel( string id ) => Trust.Level( trust.GetValueOrDefault( id ) );
	/// <summary>Vertraute öffnen sich leichter.</summary>
	public int CostToTalk( Visit v ) => v.Mood == Mood.Hurry ? AskCost : TalkCost - Math.Max( 0, TrustLevel( v.Person.Id ) - 1 );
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
	readonly HashSet<string> replaced = new();
	readonly List<string> hints = new();
	readonly Dictionary<string, int> strangerSeen = new();
	/// <summary>Plan des Tages, der als nächstes kommt oder gerade läuft.</summary>
	public DayPlan Plan => Catalog.Days[Math.Clamp( shownDay - 1, 0, LastDay - 1 )];
	int shownDay = 1;
	public IEnumerable<SignInfo> KnownSigns => Catalog.Days.Take( Math.Min( shownDay, LastDay ) ).Select( x => Catalog.Info( x.NewSign ) );

	T Pick<T>( IReadOnlyList<T> l ) => l[rng.Next( l.Count )];
	bool Chance( double p ) => rng.NextDouble() < p;

	// ------------------------------------------------------------ Tag
	public void StartDay()
	{
		Day++; shownDay = Day; DrinksToday = 0; ColleagueMorning();
		var want = Plan.Customers;
		var walkers = Plan.Walkers + (Threat >= 60 ? 1 : 0);
		var regs = People.Regulars.Where( x => !Gone.Contains( x.Id ) ).OrderBy( _ => rng.Next() ).ToList();
		var cast = regs.Where( x => replaced.Contains( x.Id ) ).Concat( regs.Where( x => !replaced.Contains( x.Id ) ) ).Take( Day == 1 ? 5 : want - 3 ).ToList();
		var strangers = People.All.Where( x => x.Kind != PersonKind.Regular && !Gone.Contains( x.Id ) )
			.Where( x => strangerSeen.GetValueOrDefault( x.Id ) < (x.Kind == PersonKind.Once ? 1 : 3) ).OrderBy( _ => rng.Next() ).ToList();
		cast.AddRange( strangers.Take( want - cast.Count ) );
		var evil = cast.Where( x => replaced.Contains( x.Id ) ).ToList();
		evil.AddRange( cast.Where( x => x.Kind != PersonKind.Regular ).Take( Math.Max( 0, walkers - evil.Count ) ) );
		foreach ( var s in cast.Where( x => x.Kind != PersonKind.Regular ) ) strangerSeen[s.Id] = strangerSeen.GetValueOrDefault( s.Id ) + 1;
		Today = cast.OrderBy( _ => rng.Next() ).Select( x => evil.Contains( x ) ? MakeWalker( x ) : MakeHuman( x ) ).ToList();
		foreach ( var v in Today ) { var r = rng.NextDouble() + (v.Person.Chatty - .5) * .8 + (v.Walker ? 0 : TrustLevel( v.Person.Id ) * .14); v.DoorNote = Pick( v.Walker && Chance( .5 ) ? People.WalkerDoorNotes : People.DoorNotes ); v.Mood = r < .3 ? Mood.Hurry : r < .68 ? Mood.Normal : Mood.Chatty; }
	}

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
		var known = KnownSigns.ToList();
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
		var hasLook = looks.Count > 0 && Chance( .6 );
		if ( hasLook ) v.Look = Pick( looks );
		if ( sign.Products.Length > 0 && (!hasLook || Chance( .7 )) ) { var id = Pick( sign.Products ); AddOnce( v, id, Answer( id ) ); }
		if ( sign.Sign == Sign.Echo ) v.Line = $"{v.Line} ... {v.Line}";
		v.Note = sign.Sign == Sign.Geruch ? People.SmellNote : Chance( .35 ) ? Pick( People.WalkerNotes ) : Chance( .3 ) ? Pick( People.HumanNotes ) : null;
		if ( Chance( .5 ) ) v.Tip = rng.Next( 3, 9 ) * 100;
		return v;
	}

	public bool CanAsk( Visit v ) => Energy >= AskCost && v.Cart.Count( x => x.Asked ) < v.Patience;
	public void Ask( Visit v, CartItem item ) { if ( item.Asked || !CanAsk( v ) ) return; item.Asked = true; Energy -= AskCost; }

	public bool CanTalk( Visit v ) => !v.Talked && Energy >= CostToTalk( v );

	/// <summary>
	/// Ausführliches Gespräch. Wer in Eile ist, lässt sich nicht darauf ein. Menschen verraten Wahres über
	/// Kunden, die heute noch kommen; Skinwalker widersprechen sich und lenken den Verdacht auf Unschuldige.
	/// </summary>
	public List<string> Talk( Visit v )
	{
		if ( !CanTalk( v ) ) return new();
		var cost = CostToTalk( v ); v.Talked = true;
		if ( v.Mood == Mood.Hurry ) { Energy -= AskCost; return new() { Pick( People.Refuse ) }; }
		Energy -= cost; var p = v.Person; var lines = new List<string>();
		if ( v.Walker ) lines.AddRange( Pick( p.WalkerTalks.Length > 0 ? p.WalkerTalks : People.StrangerWalkerTalks ) );
		else
		{
			var level = TrustLevel( p.Id ); trust[p.Id] = trust.GetValueOrDefault( p.Id ) + 1;
			if ( level >= 2 && Trust.All.TryGetValue( p.Id, out var close ) && secrets.Add( p.Id ) ) { lines.AddRange( close.Secret ); Facts.Add( (Day, p.Id, close.SecretFact) ); return lines; }
			var stage = talkStage.GetValueOrDefault( p.Id ); var talk = p.Talks[Math.Min( stage, p.Talks.Length - 1 )];
			lines.AddRange( talk.Lines ); talkStage[p.Id] = stage + 1;
			if ( stage < p.Talks.Length ) Facts.Add( (Day, p.Id, talk.Fact) );
		}
		// die Redseligen hören nicht mehr auf; ein Skinwalker kennt nur den Anfang
		if ( v.Rambles && global::Rambles.All.TryGetValue( p.Id, out var all ) )
		{
			var n = rambleStage.GetValueOrDefault( p.Id ); rambleStage[p.Id] = n + 1; var speech = all[n % all.Length];
			if ( v.Walker ) { lines.InsertRange( 0, speech.Take( 2 ) ); lines.Add( Pick( global::Rambles.Slip ) ); } else lines.AddRange( speech );
		}
		var later = Today.Where( x => x.Outcome == Outcome.Open && x != v && Today.IndexOf( x ) > Today.IndexOf( v ) && x.Person.Kind != PersonKind.Once ).ToList();
		if ( later.Count > 0 && (v.Mood == Mood.Chatty || Chance( .5 )) )
		{
			var evil = later.Where( x => x.Walker ).ToList(); var good = later.Where( x => !x.Walker ).ToList();
			string rumor = null;
			if ( v.Walker ) { if ( good.Count > 0 ) rumor = string.Format( Pick( People.RumorWalker ), Pick( good ).Person.Name ); }
			else if ( evil.Count > 0 ) rumor = string.Format( Pick( People.RumorWalker ), Pick( evil ).Person.Name );
			else rumor = string.Format( Pick( People.RumorHuman ), Pick( good ).Person.Name );
			if ( rumor is not null ) { lines.Add( rumor ); Rumors.Add( (Day, p.Name, rumor) ); }
		}
		return lines;
	}

	public bool CanDrink => DrinksToday < DrinksPerDay && Money >= DrinkPrice && Energy < MaxEnergy;
	public void Drink() { if ( !CanDrink ) return; Money -= DrinkPrice; DrinksToday++; Energy = Math.Min( MaxEnergy, Energy + DrinkEnergy ); }

	public void Serve( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Served; Money += v.Total + v.Tip; History.Add( (Day, v) );
		if ( v.Walker ) { Fed++; Threat += 8.5f; }
		else trust[v.Person.Id] = trust.GetValueOrDefault( v.Person.Id ) + 1;
		if ( v.Gift ) Energy = Math.Min( MaxEnergy, Energy + GiftEnergy );
	}

	public void Report( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Reported; History.Add( (Day, v) ); Gone.Add( v.Person.Id );
		if ( v.Walker ) { Caught++; Threat = Math.Max( 0, Threat - 4 ); replaced.Remove( v.Person.Id ); }
		else Innocents++;
	}

	// ------------------------------------------------------------ Nacht
	/// <summary>Nach Ladenschluss: Miete, neue Opfer, dann stehen die News fest.</summary>
	public void CloseShop()
	{
		ColleagueEvening(); Money = Math.Max( 0, Money - Rent ); shownDay = Math.Min( Day + 1, LastDay );
		Threat = Math.Min( 100, Threat + 2 ); hints.Clear();
		if ( Day >= LastDay ) return;
		var fed = Today.Count( x => x.Walker && x.Outcome == Outcome.Served );
		var n = fed >= 2 ? 2 : fed == 1 || Chance( .6 ) ? 1 : 0;
		var pool = People.Regulars.Where( x => !Gone.Contains( x.Id ) && !replaced.Contains( x.Id ) && History.Any( h => h.Visit.Person == x ) ).OrderBy( _ => rng.Next() ).Take( n );
		foreach ( var p in pool.ToList() ) { replaced.Add( p.Id ); hints.Add( p.Street ); }
	}

	public int Price( Security s ) => (int)(s.BasePrice * (1 + .08f * Math.Max( 0, Day - 1 )) / 50) * 50;
	// ---- Larry
	/// <summary>Arbeitet er überhaupt noch hier?</summary>
	public bool ColleagueHere { get; private set; } = true;
	/// <summary>Ist er heute im Laden?</summary>
	public bool ColleagueInside { get; private set; }
	public bool ColleagueUnmasked { get; private set; }
	public bool DreamTonight { get; private set; }
	public const int MaxTests = 2, ColleagueEnergy = 2;
	public int TestsLeft { get; private set; }
	bool colleagueWalker, refused, dreamt, dreamMorning, whispered; int stolen;
	string colleagueLook = "base";
	public string ColleagueLook => colleagueLook;

	void ColleagueMorning()
	{
		TestsLeft = MaxTests; whispered = false; ColleagueInside = Day == 1; ColleagueUnmasked = false;
		// manchmal sieht man es ihm an, meistens nicht
		colleagueLook = colleagueWalker && Chance( .55 ) ? Pick( new[] { "frown", "frown", "eyes", "teeth" } ) : "base";
	}
	public string ColleagueGreeting()
	{
		if ( dreamMorning ) { dreamMorning = false; return Colleague.KnockAfterDream; }
		if ( colleagueWalker && Chance( .6 ) ) return Pick( Colleague.KnockWalker );
		if ( refused ) return Colleague.KnockAfterRefusal;
		return Pick( Colleague.Knock );
	}
	readonly HashSet<int> tested = new();
	public bool Tested( int i ) => tested.Contains( i );
	public string TestColleague( int i )
	{
		if ( TestsLeft <= 0 || !tested.Add( i ) ) return null;
		TestsLeft--; var t = Colleague.Tests[i];
		return Pick( colleagueWalker && Chance( .8 ) ? t.Walker : t.Human );   // er lernt schnell, eine Antwort kann stimmen
	}
	/// <summary>Reinlassen oder nicht. spoken = er sagt es, sonst sieht man es.</summary>
	public string DecideColleague( bool letIn, out bool spoken )
	{
		tested.Clear(); spoken = true; refused = !letIn; ColleagueInside = letIn;
		if ( letIn ) { if ( colleagueWalker ) return Colleague.LetInWalker; Energy = Math.Min( MaxEnergy, Energy + ColleagueEnergy ); return Colleague.LetInHuman; }
		if ( !colleagueWalker ) return Colleague.RefuseHuman;
		spoken = false; ColleagueHere = false; ColleagueUnmasked = true; return Colleague.RefuseWalker;
	}
	public string ColleagueSmallTalk() => colleagueWalker ? Pick( new[] { "Ich räume ein. Alles nach Farbe. Nach Haut.", "Du riechst müde.", "Wie viele Zimmer hast du hinten?" } )
		: Pick( new[] { "Wenn ich noch eine Dose sehe, werde ich selbst eine.", "Gisela hat eine Nachbarin angefaucht. Die merk ich mir.", "Hast du heute überhaupt schon was gegessen?", "Du machst das gut. Ehrlich." } );
	/// <summary>Einmal am Tag ein Hinweis. Der falsche Larry zeigt auf Menschen.</summary>
	public string Whisper( Visit v )
	{
		if ( !ColleagueInside || whispered || Day == 1 || v.Walker == colleagueWalker || !Chance( .6 ) ) return null;
		whispered = true; return Pick( Colleague.Whisper );
	}
	void ColleagueEvening()
	{
		stolen = 0; if ( !ColleagueHere ) return;
		if ( ColleagueInside && colleagueWalker ) { stolen = Money / 4 / 10 * 10; Money -= stolen; Threat = Math.Min( 100, Threat + 5 ); }
		if ( !colleagueWalker && Day >= 2 && Chance( .14 + Threat * .004 + (refused ? .3 : 0) ) ) colleagueWalker = true;
	}
	public void WakeUp() { DreamTonight = false; dreamt = true; dreamMorning = ColleagueHere; }

	// ---- Er
	/// <summary>Wie oft er schon da war.</summary>
	public int VisitCount { get; private set; }
	/// <summary>Kommt er heute Nacht? Steht nach Sleep fest.</summary>
	public bool VisitTonight { get; private set; }
	/// <summary>Was er aus Gesprächen über einen gelernt hat. Macht ihn dauerhaft stärker.</summary>
	public int Bond { get; private set; }
	public const int MaxTopics = 2, TopicBond = 1;
	/// <summary>1..5: wie ähnlich er einem sieht.</summary>
	public int DoubleStage => Math.Clamp( Day + 1, 1, 5 );
	public Security Tonight { get; private set; } = Protection[0];
	public DoubleScript Script => Day >= LastDay ? DoubleTalk.Scripts[^1] : DoubleTalk.Scripts[Math.Clamp( VisitCount, 0, DoubleTalk.Scripts.Length - 2 )];
	/// <summary>Nacht vor Tag 1 und letzte Nacht sicher, dazwischen je nach Gefahr auf den Straßen.</summary>
	public float VisitChance => Day == 0 || Day >= LastDay ? 1 : Math.Clamp( .4f + Threat * .008f, 0, .95f );
	float ExpectedAttack => 9 + 4f * Day + Threat * .5f + Bond;
	/// <summary>Ein falscher Larry schließt nachts von innen auf.</summary>
	float Sabotage => ColleagueInside && colleagueWalker ? 12 : 0;

	/// <summary>Seine Begrüßung samt Kommentar zum heutigen Tag.</summary>
	public List<string> DoubleOpening()
	{
		var l = Script.Opening.ToList(); if ( VisitCount == 0 ) return l;
		var innocent = Today.FirstOrDefault( x => !x.Walker && x.Outcome == Outcome.Reported )?.Person.Name;
		var fed = Today.FirstOrDefault( x => x.Walker && x.Outcome == Outcome.Served )?.Person.Name;
		l.Add( innocent is not null && fed is not null ? string.Format( DoubleTalk.SawBoth, innocent, fed ) : innocent is not null ? string.Format( DoubleTalk.SawInnocent, innocent )
			: fed is not null ? string.Format( DoubleTalk.SawFed, fed ) : DoubleTalk.SawPerfect );
		return l;
	}

	/// <summary>Eine Frage stellen. Er antwortet immer ehrlich und wird dabei stärker.</summary>
	public List<string> AskDouble( DoubleTopic topic )
	{
		Bond += TopicBond; var l = topic.Answer.ToList(); if ( !topic.Hint ) return l;
		var names = People.Regulars.Where( x => replaced.Contains( x.Id ) && !Gone.Contains( x.Id ) ).Select( x => x.Name ).ToList();
		if ( names.Count == 0 ) { l.Add( "Keiner von deinen Stammkunden. Noch nicht. Bei den Fremden zähle ich nicht mit." ); return l; }
		var name = Pick( names ); l.Add( $"{name}. Innen ist da niemand mehr." ); Rumors.Add( (Day + 1, "Er", $"{name} ist schon leer.") ); return l;
	}

	/// <summary>Das Gespräch ist vorbei, er versucht die Tür.</summary>
	public VisitOutcome ResolveVisit()
	{
		if ( !VisitTonight ) return VisitOutcome.Held;
		VisitTonight = false; VisitCount++;
		if ( Day == 0 ) return VisitOutcome.Mock;      // er stellt sich nur vor
		var margin = Sabotage + ExpectedAttack * (.75f + .4f * (float)rng.NextDouble()) - Tonight.Strength;
		if ( margin <= 0 ) { if ( Day >= LastDay ) Ending = Ending.Survived; return VisitOutcome.Held; }
		if ( Wounded || margin > 34 && Day >= 4 ) { Ending = Ending.Killed; return VisitOutcome.Fatal; }
		Wounded = true; if ( Day >= LastDay ) Ending = Ending.Survived;
		return VisitOutcome.Breach;
	}
	public string DangerText => ExpectedAttack switch { < 24 => "gering", < 40 => "mittel", < 58 => "hoch", _ => "extrem" };

	public List<TvLine> BuildNews()
	{
		var l = new List<TvLine>();
		if ( Day == 0 )
		{
			l.Add( new( "news", "SONDERSENDUNG", "Guten Abend. Es ist bestätigt: Etwas trägt die Haut von Menschen. Und es geht darin einkaufen." ) );
			l.Add( new( "news", "GESICHT GLEICH, GEWOHNHEIT NICHT", "Sie kopieren das Gesicht, nicht die Gewohnheiten. Merken Sie sich, was Ihre Stammkunden kaufen." ) );
		}
		else
		{
			var reported = Today.Where( x => x.Outcome == Outcome.Reported ).ToList();
			foreach ( var v in reported.Take( 4 ) )
				l.Add( v.Walker ? new( "alarm", "MELDUNG BESTÄTIGT", $"{v.Person.Name}: Unter der Haut war nichts Menschliches mehr. Die Agentur dankt dem Laden." )
					: new( "news", "TRAGISCHER IRRTUM", $"{v.Person.Name} ({v.Person.Street}) war ein Mensch. {(TrustLevel( v.Person.Id ) >= 2 ? "In der Tasche fand man einen Zettel: 'Für meinen Freund an der Kasse.'" : "Die Agentur bedauert. Die Angehörigen nicht mehr.")}" ) );
			if ( reported.Count > 4 ) l.Add( new( "news", "VIELE MELDUNGEN", $"{reported.Count} Festnahmen an einem Tag. Vor den Häusern stehen leere Schuhe." ) );
			if ( ColleagueUnmasked ) l.Add( new( "alarm", "LADENHILFE GEFUNDEN", "Im Stadtpark fand man einen jungen Mann. Auf seiner Brust lag eine Katze ohne Fell und ließ niemanden heran. Er liegt dort seit Tagen. Heute Morgen wollte er zur Arbeit." ) );
			if ( stolen > 0 ) l.Add( new( "news_wrong", "KASSE STIMMT NICHT", $"In Ihrer Kasse fehlen {stolen / 100},{stolen % 100:00} Euro. Ihr Kollege hat heute sehr gründlich aufgeräumt." ) );
			if ( VisitCount > 0 && Day is (3 or 5) ) l.Add( new( "news_wrong", "ZEUGEN GESUCHT", "Mehrere Anwohner melden nachts einen Mann im grünen Kittel. Er winkt. Er soll einem Kassierer ähnlich sehen." ) );
			var fed = Today.Count( x => x.Walker && x.Outcome == Outcome.Served );
			if ( fed == 1 ) l.Add( new( "city", "ANGRIFF IN DER NACHT", "Eine Familie wurde gefunden. Daneben eine Einkaufstüte. Aus Ihrem Laden." ) );
			if ( fed > 1 ) l.Add( new( "city", $"{fed} ANGRIFFE", $"{fed} Häuser stehen offen. Sie haben gut gegessen. Der Bon lag noch auf dem Tisch." ) );
			foreach ( var s in hints ) l.Add( new( "city", "SCHREIE GEMELDET", $"Anwohner hörten Schreie. Straße: {s}. Am Morgen grüßte dort jeder ganz normal." ) );
			l.Add( new( Threat >= 70 ? "news_true" : Threat >= 40 ? "news_wrong" : "news", "SCHUTZAGENTUR", Threat switch
			{
				< 25 => $"Auslastung {Threat:0} %. Die Lage ist unter Kontrolle.",
				< 50 => $"Auslastung {Threat:0} %. Die Teams arbeiten in Doppelschichten.",
				< 75 => $"Auslastung {Threat:0} %. Notrufe werden nicht mehr sofort beantwortet.",
				_ => $"Auslastung {Threat:0} %. Bei 100 % kommt niemand mehr. Zu niemandem.",
			} ) );
		}
		if ( Day >= LastDay ) { l.Add( new( "news", "DURCHHALTEN", "Morgen früh trifft die Armee ein. Es ist nur noch eine Nacht." ) ); return l; }
		var sign = Catalog.Info( Plan.NewSign );
		l.Add( new( "news", "NEUES ANZEICHEN: " + sign.Title.ToUpperInvariant(), sign.News ) );
		l.Add( new( "news", "HINWEIS DER BEHÖRDE", Plan.PanicText ) );
		l.Add( new( "ad_" + Plan.AdProduct, "WERBUNG", Plan.AdText ) );
		return l;
	}

	public bool CanAfford( Security s ) => Money >= Price( s );

	/// <summary>Schlafen. Gibt den Text für die Nacht zurück.</summary>
	public string Sleep( Security s )
	{
		Energy = Math.Min( MaxEnergy, Energy / 2 + (Wounded ? 3 : 5) );
		if ( Day == 0 ) { Tonight = Protection[0]; VisitTonight = true; return "Sie schlafen schlecht. Dann klopft es."; }
		Money -= Price( s );
		if ( Threat >= 100 ) { Ending = Ending.Overrun; return "Sie rufen die Agentur an. Es klingelt. Es klingelt im Flur."; }
		DreamTonight = Day >= 3 && !dreamt; Tonight = s; VisitTonight = rng.NextDouble() < VisitChance;
		return DreamTonight ? "Sie schlafen sofort ein." : VisitTonight ? "Es klopft. An der Glastür." : "Eine stille Nacht. Nur einmal geht jemand langsam am Fenster vorbei.";
	}
}
