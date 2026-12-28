/// <summary>Larry, der echte und der falsche.</summary>
public sealed partial class Run
{
	bool larryGrudge;
	bool asking, stayed;
	/// <summary>Larry war so eine gute Seele, dass er lange nichts gemerkt hat. Jetzt bittet er.</summary>
	bool PleaDue => Day >= Agent.SecondDay && ColleagueInside && !colleagueWalker && CatDead && Gone.Count >= 6 && !hadTrouble.Contains( "bitte" );
	int lastAsk = -9; bool knewIt, mercy;
	/// <summary>Hat man für ihn den Knopf gedrückt, oder ist man bei ihm geblieben?</summary>
	public bool CalledForLarry { get; private set; }
	public bool LarryStays { get; private set; }
	/// <summary>Lebt er am Ende noch und ist er noch er?</summary>
	public bool LarryAlive => ColleagueHere && !colleagueWalker;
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
	public void WakeUp() { mercy = false; DreamTonight = false; dreamMorning = ColleagueHere; Nerve( -1 ); }
	/// <summary>Für die Häuser: Was wohnt bei Larry?</summary>
	public HomeState LarryHouse => !ColleagueHere || LarryStays ? HomeState.Dark : colleagueWalker && catCame ? HomeState.Cold : HomeState.Lit;
}
