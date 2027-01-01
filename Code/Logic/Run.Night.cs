/// <summary>Ladenschluss, Ausbreitung, Schlaf, sein Besuch und die Enden.</summary>
public sealed partial class Run
{
	int tired;

	/// <summary>Nach Ladenschluss: Miete, neue Opfer, dann stehen die News fest.</summary>
	public void CloseShop()
	{
		ColleagueEvening(); EveningBegins(); Money = Math.Max( 0, Money - Rent ); shownDay = Math.Min( Day + 1, LastDay ); hints.Clear();
		Threat = Math.Min( 100, Threat + 2 + Loose * 1.1f ); if ( Day < LastDay ) Spread();
	}

	/// <summary>
	/// Die Lawine. Jeder freie Skinwalker holt sich vielleicht einen Nachbarn, satte fast sicher.
	/// Dazu kommt jede Nacht jemand von unten. Wer übersehen wird, ist morgen zu zweit.
	/// </summary>
	void Spread()
	{
		var fed = Today.Where( x => x.Walker && x.Outcome == Outcome.Served ).Select( x => x.Person.Id ).ToHashSet();
		foreach ( var id in People.All.Select( x => x.Id ).Where( IsReplaced ).ToList() ) if ( !HoldsBack( id ) && Chance( (fed.Contains( id ) ? .4 : .14) + Day * .015 ) ) Take( Town.Of( id ).Street );
		var fresh = Late ? Chance( .5 ) ? 1 : 0 : Chance( Day >= 4 ? .3 : .4 ) ? 2 : 1; for ( var i = 0; i < fresh; i++ ) Take( null );
	}

	void Take( string street )
	{
		var free = People.All.Where( x => !Gone.Contains( x.Id ) && !replaced.ContainsKey( x.Id ) ).ToList(); if ( free.Count == 0 ) return;
		var near = free.Where( x => x.Street == street ).ToList(); var p = Pick( near.Count > 0 && Chance( .75 ) ? near : free );
		replaced[p.Id] = Day; hints.Add( p.Street );
	}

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
	float ExpectedAttack => 5 + 4.2f * Math.Min( Day, 7 ) + 1.5f * Math.Max( 0, Day - 7 ) + Threat * .45f + Math.Min( 8, Bond * .6f ) + (Nerves <= 2 ? 10 : 0) - (Owns( "riegel" ) ? 10 : 0) - (SpottedToday ? 6 : 0);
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
		if ( margin > 0 && Friend && !FriendStood ) { FriendStood = true; StoodTonight = true; if ( Day >= LastDay ) Ending = Ending.Survived; return VisitOutcome.Held; }
		if ( margin <= 0 ) { if ( Day >= LastDay ) Ending = Ending.Survived; return VisitOutcome.Held; }
		if ( Wounded || margin > 26 && Day >= 4 ) { Ending = Ending.Killed; return VisitOutcome.Fatal; }
		Wounded = true; woundDay = Day; Nerve( -1 ); if ( Day >= LastDay ) Ending = Ending.Survived;
		return VisitOutcome.Breach;
	}

	/// <summary>Hat heute der ohne Gesicht die Tür gehalten?</summary>
	public bool StoodTonight { get; private set; }
	bool before; int woundDay;
	/// <summary>Auf ihn schießen, während er hereinkommt. Hält ihn für diese Nacht auf.</summary>
	public bool ShootHim() { if ( Bullets <= 0 ) return false; Bullets--; Wounded = before; Ending = Day >= LastDay ? Ending.Survived : Ending.None; return true; }
	public string DangerText => ExpectedAttack switch { < 24 => "gering", < 40 => "mittel", < 58 => "hoch", _ => "extrem" };
	/// <summary>Wie viele Nächte Uwe schon vor der Tür stand.</summary>
	public int GuardNights { get; private set; }

	/// <summary>Schlafen. Gibt den Text für die Nacht zurück.</summary>
	public string Sleep( Security s )
	{
		Energy = Math.Clamp( Energy / 2 + (Wounded ? 3 : 5) - tired - (Nerves <= 3 ? 1 : 0), 1, MaxEnergy ); tired = 0; Money = Math.Max( 0, Money - Price( s ) ); reserved = Protection[0]; agencyAngry = false; askedTonight = 0; if ( s.Strength == 46 ) GuardNights++;
		if ( CatHere && CatSick ) CatDies( sawHerOff ? Gisela.GoneWarm : Gisela.GoneAlone ); else if ( CatHere && Day >= Agent.SecondDay - 1 && Chance( CatHungry ? .4 : .16 ) ) CatDies( Gisela.GoneOld );
		StoodTonight = false; if ( Threat >= 100 ) { Ending = Ending.Overrun; return "Sie rufen die Agentur an. Es klingelt. Es klingelt im Flur."; }
		if ( HumansLeft <= 0 && Alive < 8 ) { Ending = Ending.Survived; return "Morgen macht der Laden nicht auf. Es gibt niemanden mehr, der es bemerken würde. Sie packen den Aktenkoffer."; }
		if ( !Late && Loose * 4 > Alive * 3 ) { Ending = Ending.Overrun; return "Sie sehen aus dem Fenster. In jedem Haus steht jemand und winkt. Alle im selben Takt."; }
		catCame = CatTonight = Day >= 2 && ColleagueHere && !CatDead && !CatHere && !LarryStays && !(vetDay > 0 && !vetPaid) && Chance( colleagueWalker ? .8 : .2 ); Tonight = s; VisitTonight = rng.NextDouble() < VisitChance; quietNights = VisitTonight ? 0 : quietNights + 1; DecideParalysis();
		return DreamTonight || ParalysisTonight ? "Sie schlafen sofort ein." : VisitCount == 0 ? "Sie schlafen schlecht. Dann klopft es." : VisitTonight ? "Es klopft. An der Glastür." : "Eine stille Nacht. Nur einmal geht jemand langsam am Fenster vorbei.";
	}
}
