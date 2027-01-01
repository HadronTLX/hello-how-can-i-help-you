public enum Phase { Title, Visit, Dream, Cat, Day, Night, Sleeping, Epilogue, Ending, Paralysis, Walk }

/// <summary>Zustandsmaschine des Spiels. Verbindet Regeln (Run), Welt und UI.</summary>
[Title( "Shop Game" ), Category( "Laden" )]
public sealed class ShopGame : Component
{
	public static ShopGame Current { get; private set; }

	[Property] public CustomerVisual Customer { get; set; }
	[Property] public CameraComponent Camera { get; set; }
	[Property] public ShopPlayer Player { get; set; }
	[Property] public NightVisitor Visitor { get; set; }
	[Property] public CoworkerActor Coworker { get; set; }
	[Property] public CityLights City { get; set; }
	[Property] public StreetView Street { get; set; }
	[Property] public GuardActor Guard { get; set; }
	[Property] public ShelfStock Shelf { get; set; }
	[Property] public StairsHaunt Stairs { get; set; }
	[Property] public TrainRide Train { get; set; }
	[Property] public NightMood Mood { get; set; }
	/// <summary>Gisela vor der Glastür.</summary>
	[Property] public PngSprite Cat { get; set; }
	/// <summary>Gisela, wenn sie bei einem wohnt.</summary>
	[Property] public CatActor House { get; set; }
	[Property] public Binoculars Glasses { get; set; }
	[Property] public Watcher Watcher { get; set; }
	[Property] public SleepParalysis Sleeper { get; set; }
	[Property] public CatWalk Follow { get; set; }
	[Property] public StreetCam Cam { get; set; }
	/// <summary>Was vom Vorgänger übrig ist und heute Abend zu finden wäre.</summary>
	[Property] public PngSprite Leftover { get; set; }
	[Property] public GameObject ItemRoot { get; set; }
	/// <summary>Alles unter diesem Objekt mit dem Tag "shoplight" (Lichter, Leuchtröhren) wird gedimmt und flackert.</summary>
	[Property] public GameObject RoomRoot { get; set; }
	[Property] public Angles DayAngles { get; set; } = new( 11, 0, 0 );
	[Property] public Angles NightAngles { get; set; } = new( 2, -15, 0 );

	public Phase Phase { get; private set; } = Phase.Title;
	public GameMenu Menu { get; private set; }
	public Run Run { get; private set; }
	public Visit Visit { get; private set; }
	public bool CanAct { get; private set; }
	public string Speaker { get; private set; } = "";
	public string Speech { get; private set; } = "";
	public string Narration { get; private set; } = "";
	public int CustomerNumber => index;
	public string Banner { get; private set; } = "";
	/// <summary>Gesprochener Text, Buchstabe für Buchstabe.</summary>
	public bool SpeechDone => typed >= Speech.Length;
	public string TypedSpeech => Speech[..Math.Min( Speech.Length, (int)typed )];

	// Nacht
	public List<TvLine> News { get; private set; } = new();
	public int NewsIndex { get; private set; }
	public bool NewsDone { get; private set; }
	public Security ChosenSecurity { get; private set; }
	public bool CanSleep => Phase == Phase.Night && Decided;
	/// <summary>Schutz gewählt und bestätigt. Danach geht es nach oben ins Bett.</summary>
	public bool Decided { get; private set; }
	public string SleepText { get; private set; } = "";
	public TvLine Tv { get; private set; } = new( "static0", "", "" );
	public readonly List<GameObject> Items = new();

	/// <summary>Jemand steht draußen und wartet, dass die Tür aufgeht.</summary>
	public bool SomeoneWaits => Phase == Phase.Day && step == Step.AtDoor;
	/// <summary>Morgens, bevor die Tür aufgeschlossen ist.</summary>
	public bool ShopClosed => Phase == Phase.Day && step == Step.Preparing;
	public bool Walking => Player.IsValid() && !Player.AtCounter;
	public bool Playing => Phase is Phase.Day or Phase.Night or Phase.Visit or Phase.Dream or Phase.Cat or Phase.Paralysis or Phase.Walk;
	public bool BookOpen { get; set; }
	public bool WatchingTv => Walking && Player.Aim == "tv";

	enum Step { Preparing, None, Approaching, AtDoor, Arriving, Talking, Going, Plea, Confess, Arrest, Aftermath, Trouble, AgentComing, AgentTalk, AgentLeaving, Closing }
	Step step; TimeSince stepTime, phaseTime, lineTime, tvTime; TimeUntil flicker, bannerUntil;
	int index, tvSlot, lastBlip; float typed, light = 1, red; SoundHandle ambience; string ambienceName;
	readonly Dictionary<Light, Color> lights = new(); readonly Dictionary<RoomBox, Color> tubes = new();

	protected override void OnAwake() { Current = this; Menu = new GameMenu( this ); GameSettings.Current.Apply(); Input.EnableVirtualCursor = false; }
	protected override void OnDestroy() { ambience?.Stop(); if ( Current == this ) Current = null; }
	protected override void OnStart()
	{
		foreach ( var l in RoomRoot.Components.GetAll<Light>( FindMode.EverythingInSelfAndDescendants ).Where( x => x.Tags.Has( "shoplight" ) ) ) lights[l] = l.LightColor;
		foreach ( var t in RoomRoot.Components.GetAll<RoomBox>( FindMode.EverythingInSelfAndDescendants ).Where( x => x.Tags.Has( "shoplight" ) ) ) tubes[t] = t.Tint;
		if ( Run is not null ) return; // schon beim Laden gestartet
		Customer.Hide(); SetPhase( Phase.Title );
	}

	public float SincePhase => phaseTime;
	void SetPhase( Phase p ) { Phase = p; phaseTime = 0; tvTime = 100; }
	void SetStep( Step s ) { step = s; stepTime = 0; }

	// ------------------------------------------------------------ Eingaben (UI)
	public void NewGame( int? seed = null )
	{
		Run = new Run( seed ?? Game.Random.Int( 1, 1000000 ) ); Visit = null; ClearItems(); Customer.Hide(); ClosePanels(); Visitor.End(); Coworker.Away(); Player.SitDown(); done = 0; Shelf.Refill(); Train.End(); Follow.End(); Sleeper.End(); Cam.Close(); scene = null; Menu.SkipIntro(); Menu.Close(); BeginDay();
	}

	void ClosePanels() { if ( Glasses.InUse ) Glasses.Stop(); Cam.Close(); BookOpen = false; ReadingLetter = false; LaptopOpen = false; TalkMenu = false; StopInspect(); Trouble = null; TroubleResult = ""; }
	/// <summary>Verdeckt gerade etwas den Bildschirm, sodass man nicht laufen kann?</summary>
	bool Covered => Menu.Open || Vision is not null || Glasses.InUse || Cam.Open || LaptopOpen || ReadingLetter || Trouble is not null || (BookOpen && Player.AtCounter);

	public void Ask( CartItem item )
	{
		if ( !CanAct || InspectMode || item.Asked || !Run.CanAsk( Visit ) ) return;
		var angry = Run.Ask( Visit, item ); talk = null; TalkMenu = false; Say( Visit.Person.Name, item.Answer, Run.Echo.Length > 0 ? Run.Echo : item.Plain ? "Nichts Auffälliges." : "" ); Sfx.Play( "paper", .6f ); React( angry );
	}

	List<string> talk; int talkIndex;
	/// <summary>Läuft gerade ein Gespräch mit weiteren Sätzen?</summary>
	public bool TalkGoesOn => CanAct && talk is not null && talkIndex < talk.Count - 1;
	public bool TalkMenu { get; private set; }
	/// <summary>Weiter zuhören oder die Fragen aufklappen.</summary>
	public void Talk()
	{
		if ( !CanAct || InspectMode ) return;
		if ( TalkGoesOn ) { Say( Visit.Person.Name, talk[++talkIndex] ); return; }
		TalkMenu = !TalkMenu; PadNav.Clear();
	}
	public void Talk( Topic t )
	{
		if ( !CanAct || !Run.CanTalk( Visit, t ) ) return;
		TalkMenu = false; talk = Run.Talk( Visit, t, out var angry ); talkIndex = 0; Say( Visit.Person.Name, talk[0], Run.Echo ); React( angry );
	}

	bool turned;
	/// <summary>Wut zeigen. Ist es zu viel, geht die Person.</summary>
	void React( bool angry )
	{
		if ( Visit.Fed_Up )
		{
			CanAct = false; Run.StormOff( Visit ); ClearItems(); talk = null; Customer.Show( Visit.Person.Image( "angry" ) );
			Say( Visit.Person.Name, Game.Random.FromArray( Inspection.Storm ), "Kein Geld, kein Einkauf, keine Antwort. Die Tür fällt zu." ); SetStep( Step.Going ); return;
		}
		if ( angry && !turned ) { turned = true; Customer.Show( Visit.Person.Image( "angry" ) ); pendingLine = Game.Random.FromArray( Inspection.Angry ); }
		else if ( Visit.Unmoved && Visit.Annoyance >= Visit.Patience && !turned ) { turned = true; pendingLine = Game.Random.FromArray( Inspection.Calm ); }
	}
	/// <summary>Kommt, sobald der laufende Satz gelesen ist.</summary>
	string pendingLine;

	// ---- Untersuchen: nah heran, Lampe ins Gesicht
	public bool InspectMode { get; private set; }
	/// <summary>Welche Stelle man gerade ansieht und wie nah man schon ist (0..1).</summary>
	public Part? Looking { get; private set; }
	public float Closeness { get; private set; }
	public bool Revealed { get; private set; }
	public bool RevealedWrong { get; private set; }
	public bool Holding { get; set; }
	public string RevealText { get; private set; } = "";
	public TimeSince SinceReveal; TimeSince sinceBeat; bool wasAngry;
	public void ToggleInspect()
	{
		if ( InspectMode ) { if ( Looking is not null ) return; StopInspect(); return; }
		if ( !CanAct || !Run.Briefed ) return;
		InspectMode = true; TalkMenu = false; Looking = null; Say( "", "", "Sie beugen sich über die Theke. So nah kommt man sonst niemandem." );
	}
	void StopInspect() { InspectMode = false; Looking = null; Closeness = 0; Revealed = false; Holding = false; if ( Player.IsValid() ) Player.Lean = 0; }
	public void LookAt( Part p )
	{
		if ( !InspectMode || Looking is not null || !Run.CanInspect( Visit, p ) ) return;
		Looking = p; Closeness = 0; Revealed = false; Holding = false; sinceBeat = 5; Say( "Sie", Inspection.Ask[(int)p] );
	}
	/// <summary>Bild schließen oder zurückweichen, bevor man etwas sieht.</summary>
	public void EndLook()
	{
		if ( Looking is null ) return;
		if ( Revealed && SinceReveal < .6f ) return;
		var seen = Revealed; Looking = null; Revealed = false; Closeness = 0; Holding = false; if ( !seen ) return;
		Say( "", "", RevealText ); React( wasAngry ); if ( !CanAct ) StopInspect();
	}
	void UpdateInspect()
	{
		if ( !InspectMode ) { Player.Lean = Pleading || Confessing ? .6f : 0; return; }
		if ( !CanAct || Player.IsValid() && !Player.AtCounter ) { StopInspect(); return; }
		Player.Lean = 1; if ( Looking is not { } p || Revealed ) return;
		var hold = Holding || Input.Keyboard.Down( "space" ) || Controls.HoldCloser; Closeness = MathX.Clamp( Closeness + Time.Delta * (hold ? .42f : -.7f), 0, 1 );
		if ( Closeness > .02f && sinceBeat > MathX.Lerp( 1.15f, .5f, Closeness ) ) { sinceBeat = 0; Sfx.Play( "heart", .35f + Closeness * .6f ); Controls.Rumble( .15f + Closeness * .35f, 90 ); }
		if ( Closeness < 1 ) return;
		var name = Visit.Person.Id; RevealedWrong = Run.Inspect( Visit, p, out wasAngry ); RevealText = Game.Random.FromArray( RevealedWrong ? Inspection.Wrong[(int)p] : Inspection.Fine[(int)p] ); Revealed = true; SinceReveal = 0; CloseImage = $"textures/closeup/{name}_{Inspection.Keys[(int)p]}_{(RevealedWrong ? "bad" : "ok")}.png";
		if ( RevealedWrong ) { Sfx.Play( "stinger", .75f, Game.Random.Float( .8f, .95f ) ); flicker = .4f; Controls.Rumble( .9f, 300 ); }
	}
	public string CloseImage { get; private set; } = "";

	// ---- Laptop in der Küche
	public bool LaptopOpen { get; private set; }
	public void ToggleLaptop() { Cam.Close(); LaptopOpen = !LaptopOpen; Sfx.Play( "beep", .25f ); }
	public void Order( Offer o ) { if ( !Run.CanOrder( o ) ) return; Run.Order( o ); Sfx.Play( "register", .5f ); }

	// ---- Etwas kommt dazwischen
	public Trouble Trouble { get; private set; }
	public string TroubleResult { get; private set; } = "";
	public void Settle( bool first ) { if ( Trouble is null || TroubleResult.Length > 0 ) return; TroubleResult = Run.Settle( Trouble, first ); Sfx.Play( "register", .4f ); }
	public void EndTrouble() { if ( TroubleResult.Length == 0 ) return; Trouble = null; TroubleResult = ""; SetStep( Step.None ); }

	public void Drink()
	{
		if ( Phase != Phase.Day || !Run.CanDrink ) return;
		Run.Drink(); Sfx.Play( "can", .8f );
	}

	public void Serve()
	{
		if ( !CanAct || InspectMode ) return;
		CanAct = false; TalkMenu = false; var angry = Visit.Angry; Run.Serve( Visit ); Sfx.Play( "register", .7f );
		Say( Visit.Person.Name, angry ? "Na endlich." : Visit.Tip > 0 ? "Stimmt so. Behalten Sie den Rest." : Visit.Walker && Game.Random.Float() < .5f ? "Danke. Danke." : "Danke, bis bald!", Run.Echo );
		if ( Visit.Walker && Game.Random.Float() < .4f ) { flicker = .5f; Customer.Flash( Visit.Person.Image( "true" ), .12f ); Sfx.Play( "static", .8f ); }
		talk = null; whisper = ""; ClearItems(); SetStep( Step.Going );
	}

	/// <summary>Wo die Sachen des Vorgängers liegen: Stelle, Größe, feste Richtung oder zum Spieler gedreht.</summary>
	static readonly Dictionary<string, (Vector3 At, float Size, float? Yaw)> Places = new()
	{
		["spind"] = (new( 84.5f, -516, 168 ), 30, 0), ["unterm_tisch"] = (new( 66, -470, 125 ), 11, null), ["bettwand"] = (new( -70.2f, -566, 176 ), 30, 180), ["bild"] = (new( 109, -596, 176 ), 15, 0), ["film"] = (new( 82, -621, 149.5f ), 9, null), ["nachttisch"] = (new( -45, -527, 154 ), 9, null),
	};
	/// <summary>Was nach einer Abholung auf der Theke liegt.</summary>
	public string LeftBehind { get; private set; } = "";
	/// <summary>Bild des Fundstücks, leer bei Menschen.</summary>
	public string RelicImage { get; private set; } = "";
	/// <summary>Der Finger liegt auf dem Knopf. Die Person merkt es, und das Spiel hält den Atem an. Erst nach dem letzten Satz darf man drücken.</summary>
	public void Report()
	{
		if ( !CanAct || !Run.Briefed || InspectMode ) return;
		CanAct = false; TalkMenu = false; talk = null; pendingLine = null; whisper = ""; PadNav.Clear(); plea = Run.Plead( Visit ); pleaLine = 0; Customer.Show( Visit.Person.Image( Run.Weeps( Visit ) ? "cry" : "base" ) );
		Sfx.Play( "lock", .6f, .8f ); Say( Visit.Person.Name, plea[0], Run.PleaNote( Visit ) ); SetStep( Step.Plea );
	}
	List<string> plea = new(); int pleaLine;
	public bool Pleading => Phase == Phase.Day && step == Step.Plea;
	/// <summary>Alles gesagt. Jetzt muss man sich entscheiden.</summary>
	public bool PleaOver => Pleading && pleaLine >= plea.Count - 1 && SpeechDone;
	public void NextPlea()
	{
		if ( !Pleading ) return; if ( !SpeechDone ) { typed = Speech.Length; return; } if ( pleaLine >= plea.Count - 1 ) return;
		pleaLine++; Say( Visit.Person.Name, plea[pleaLine], pleaLine == plea.Count - 1 ? Run.PleaNote( Visit ) : "" ); Sfx.Play( "heart", .35f + pleaLine * .15f, .9f ); Controls.Rumble( .3f, 120 );
	}
	/// <summary>Hand wegnehmen.</summary>
	public void LetGo()
	{
		if ( !PleaOver ) return; var t = Run.LetGo( Visit ); ClearItems(); Say( "", "", t ); Sfx.Play( "breath", .4f, 1.2f ); SetStep( Step.Going );
	}
	public void PressButton()
	{
		if ( !PleaOver ) return; PadNav.Clear();
		Run.Report( Visit ); Sfx.Play( "alarm", .6f ); red = 1; ClearItems(); var home = Town.Of( Visit.Person.Id );
		if ( Visit.Walker )
		{
			// Skinwalker: die Haut fällt, und er sagt, warum. Erst dann kommen die Männer.
			Customer.Show( Visit.Person.Image( "true" ) ); Sfx.Play( "stinger", .5f, .8f ); flicker = .5f; words = Run.Confession( Visit ); wordLine = 0; var relic = Lore.Relics[Visit.Person.Id]; LeftBehind = $"{relic.Name}. {relic.Text}"; RelicImage = $"textures/relics/{Visit.Person.Id}.png"; Say( "", "" ); SetStep( Step.Confess ); return;
		}
		Say( Visit.Person.Name, home.Words ); LeftBehind = home.Left; RelicImage = ""; Sfx.Play( "boots", .8f ); Customer.Take(); SetStep( Step.Arrest );
	}
	List<string> words = new(); int wordLine;
	public bool Confessing => Phase == Phase.Day && step == Step.Confess;
	public void NextWord()
	{
		if ( !Confessing || stepTime < 1.2f ) return; if ( !SpeechDone ) { typed = Speech.Length; return; }
		if ( wordLine >= words.Count ) { Sfx.Play( "boots", .8f ); Customer.Take(); Say( "", "" ); SetStep( Step.Arrest ); return; } Say( Visit.Person.Name, words[wordLine++] );
	}

	/// <summary>Großes 2D-Bild neben dem Gespräch. Monster sind in der Welt aus 3D und im Gespräch gezeichnet.</summary>
	public string Portrait => Confessing && Customer.Unmasked ? Visit.Person.Image( "true" ) : Phase == Phase.Visit ? Visitor.Portrait : Phase == Phase.Walk && Follow.InTalk ? "textures/people/friend_base.png" : "";

	// ---- Szenen, die der Spiegel auslöst: ganze Bilder mit Text
	List<Slide> scene; int sceneLine; public TimeSince SinceSlide;
	public Slide Vision => scene is not null && sceneLine < scene.Count ? scene[sceneLine] : null;
	void PlayScene( List<Slide> s ) { scene = s; sceneLine = -1; Player.Zoom = false; NextSlide(); }
	public void NextSlide()
	{
		if ( scene is null ) return; if ( sceneLine >= 0 && !SpeechDone ) { typed = Speech.Length; return; } if ( sceneLine >= 0 && SinceSlide < .5f ) return;
		if ( ++sceneLine >= scene.Count ) { scene = null; Say( "", "" ); return; } SinceSlide = 0; Say( "", scene[sceneLine].Text ); if ( scene[sceneLine].Sound.Length > 0 ) Sfx.Play( scene[sceneLine].Sound, .5f, .9f );
	}
	public void FinishSpeech() => typed = Speech.Length;
	/// <summary>Wartet das Spiel darauf, dass man das Zurückgelassene ansieht?</summary>
	public bool InAftermath => Phase == Phase.Day && step == Step.Aftermath;
	public void EndAftermath() { if ( !InAftermath || stepTime < 1 ) return; Visit = null; Say( "", "" ); done++; AfterCustomer(); }
	int done;
	void AfterCustomer() { Trouble = Run.NextTrouble( done ); if ( Trouble is not null ) { TroubleResult = ""; Sfx.Play( Trouble.Id is "strom" or "falschgeld" ? "paper" : "doorbell", .7f ); SetStep( Step.Trouble ); } else SetStep( Step.None ); }

	// ---- Der Mann im schwarzen Anzug
	public bool AgentHere => Phase == Phase.Day && step == Step.AgentTalk;
	public bool NoteShown => ReadingLetter || AgentHere && agentLine is Agent.NoteLine or Agent.NoteLine + 1 && AgentHere;
	/// <summary>Bild auf der Theke: Brief mit Pistole, beim zweiten Besuch die Karte.</summary>
	public string NoteImage => ReadingLetter ? "textures/world/letter_close2.png" : Run.Briefed ? "textures/world/card_close.png" : agentLine == Agent.NoteLine ? "textures/world/letter_close.png" : "textures/world/letter_close2.png";
	public TimeSince SinceNote;
	/// <summary>Den Zettel im Notizbuch noch einmal ansehen.</summary>
	public bool ReadingLetter { get; private set; }
	public void ReadLetter( bool on ) { ReadingLetter = on; SinceNote = 0; Sfx.Play( "paper", .7f ); }
	string[] AgentLines => Run.Briefed ? Agent.Second : Agent.Lines;
	int agentLine;
	public void NextAgent()
	{
		if ( !AgentHere ) return; if ( !SpeechDone ) { typed = Speech.Length; return; }
		if ( ++agentLine >= AgentLines.Length ) { var again = Run.Briefed; Run.Brief(); Customer.Leave(); Say( "Mann im Anzug", again ? Agent.SecondGoodbye : Agent.Goodbye, again ? Agent.SecondUnlocked : Agent.Unlocked ); Sfx.Play( "stinger", .25f ); SetStep( Step.AgentLeaving ); return; }
		if ( agentLine == Agent.NoteLine ) { Say( "", "", AgentLines[agentLine] ); Sfx.Play( "paper", .9f ); Sfx.Play( "lock", .6f ); Sfx.Play( "heart", .7f, .7f ); SinceNote = 0; } else Say( "Mann im Anzug", AgentLines[agentLine] );
	}

	public void NextNews()
	{
		if ( Phase != Phase.Night || NewsDone ) return;
		if ( NewsIndex >= News.Count - 1 ) { NewsDone = true; return; }
		NewsIndex++; ShowNews();
	}

	public void BuySecurity( Security s )
	{
		if ( Phase != Phase.Night || !Run.CanAfford( s ) ) return;
		ChosenSecurity = s; Decided = false; Sfx.Play( "beep", .5f );
	}

	/// <summary>Entscheidung bestätigen: Man steht auf und geht hinauf.</summary>
	public void Decide()
	{
		if ( Phase != Phase.Night || ChosenSecurity is null || Decided ) return;
		Decided = true; Run.Reserve( ChosenSecurity ); Sfx.Play( "lock", .7f ); Player.StandUp( new Vector3( 4, -40, 0 ), new Angles( 3, -90, 0 ) );
		if ( Guard.Kind == 2 ) { Player.Look = new Angles( 2, 42, 0 ); Say( GuardTalk.Name, GuardTalk.Arrive[Math.Min( Run.GuardNights, GuardTalk.Arrive.Length - 1 )], "Er stellt sich vor die Glastür und knipst die Lampe an." ); }
		else if ( Guard.Kind == 3 ) { Player.Look = new Angles( 2, 42, 0 ); Say( "", "", GuardTalk.TeamArrive ); }
		else Say( "", "" );
	}

	public void GoToSleep()
	{
		if ( !CanSleep ) return; EndFilm();
		SleepText = Run.Sleep( ChosenSecurity ?? Run.Protection[0] ); SetPhase( Phase.Sleeping );
		if ( Run.Ending is Ending.Killed or Ending.Overrun ) Sfx.Play( "stinger", .9f );
		else if ( Run.VisitTonight ) Sfx.Play( "glassknock", .9f, .85f );
	}

	/// <summary>Knöpfe zum Ansehen einzelner Nächte auf dem Titelbild. Wird nur von außen eingeschaltet.</summary>
	public bool Review { get; set; }
	bool reviewing;
	public void ReviewNight( int day )
	{
		NewGame( 7 ); Run.SkipTo( day, true ); Coworker.Away(); Run.CloseShop(); BeginNight(); BuySecurity( global::Run.Protection[2] ); Decide(); GoToSleep(); Run.ForceVisit(); SleepText = ""; Banner = ""; reviewing = true;
	}

	public void BackToTitle() { Train.End(); Follow.End(); Sleeper.End(); scene = null; reviewing = false; Run = null; Player.SitDown(); ClosePanels(); Cat.Enabled = false; Visitor.End(); Coworker.Away(); Player.SitDown(); Visit = null; Customer.Hide(); SetPhase( Phase.Title ); Menu.Title(); }

	// ------------------------------------------------------------ Ablauf
	/// <summary>Glastür: morgens einmal aufschließen, danach kommt die Kundschaft von selbst. Nachts steht vielleicht Er davor.</summary>
	public void UseDoor()
	{
		if ( ShopClosed && Coworker.State == CoworkerActor.Step.Outside ) { Coworker.Talk(); return; }
		if ( ShopClosed && Coworker.State == CoworkerActor.Step.Choosing ) return;
		if ( ShopClosed ) { Sfx.Play( "lock", .8f ); Say( "", "", "Aufgeschlossen. Die Schicht beginnt." ); SetStep( Step.None ); return; }
		if ( Phase == Phase.Visit ) Visitor.Face();
	}

	/// <summary>Was E gerade tun würde; leer = nichts.</summary>
	public string Prompt => !Walking || !Playing || Phase == Phase.Dream || Coworker.Talking || AgentHere || InAftermath || Covered ? "" : Player.Aim switch
	{
		"door" when ShopClosed && Coworker.AtDoor => Coworker.State == CoworkerActor.Step.Outside ? "Mit Larry reden" : "",
		"coworker" => Coworker.State == CoworkerActor.Step.Teaching ? "Mit Larry reden" : Coworker.State == CoworkerActor.Step.Inside ? "Larry ansprechen" : "",
		"door" when Guard.CanChat && Phase is Phase.Night or Phase.Cat && Guard.CanChat => "Mit Uwe reden",
		"film" when Phase == Phase.Night => FilmFrame < 0 ? Run.FilmSeen || Run.HoursLeft <= 0 ? "" : "Den alten Film anmachen (Nerven +1)" : "Weiterschauen",
		"door" => ShopClosed ? "Tür aufschließen und Schicht beginnen" : Phase == Phase.Visit && Visitor.State == NightVisitor.Step.Knocking ? "An die Scheibe treten" : "",
		"tv" => Player.Zoom ? "Wegsehen" : "Genauer hinsehen",
		"mirror" => Player.Zoom ? "Wegsehen" : "In den Spiegel sehen",
		"window" => "Durch das Fernglas sehen",
			"cat" when CatCalls => "Gisela folgen",
			"fund" when Phase == Phase.Night && Run.Hidden is { } h => h.Name + " ansehen",
			"wanne" when Phase == Phase.Night => Run.CanBathe ? $"Heißes Wasser einlassen (Nerven +1)" : "",
			"brief" when Phase == Phase.Night => Run.CanWrite ? "Einen Brief an die Mutter schreiben (Nerven +1)" : "",
			"bedwindow" => Player.Zoom ? "Wegsehen" : "Aus dem Fenster schauen",
			"laptop" when Phase is Phase.Night or Phase.Day => "Laptop aufklappen",
			"stove" when Phase == Phase.Night => cooked ? "" : Run.Soups > 0 ? $"Suppe warm machen (+1 Energie, noch {Run.Soups})" : "",
			"toilet" when Phase == Phase.Night => rested || Run.HoursLeft <= 0 ? "" : "Sitzen und atmen (Nerven +1)",
			"cat" when Phase == Phase.Cat && !catLeft => "Gisela hereinlassen",
			"cat" when Phase == Phase.Night && House.OnBed && Run.CanPet => Run.CatSick ? "Bei Gisela bleiben" : "Gisela streicheln (Nerven +1)",
			"bed" when Phase == Phase.Cat => "Weiterschlafen",
		"counter" => "An die Kasse",
		"bed" when Phase == Phase.Night => CanSleep ? "Schlafen" : "Erst unten an der Kasse über den Schutz entscheiden",
		_ => "",
	};

	/// <summary>Kleiner Text zu dem, was man gerade ansieht.</summary>
	public string Sight => !Walking || !Playing ? "" : Stairs.Text.Length > 0 ? Stairs.Text : House.Text.Length > 0 ? House.Text : Mood.Text.Length > 0 ? Mood.Text : Watcher.Text.Length > 0 ? Watcher.Text : Player.Aim switch
	{
		"film" => FilmText.Length > 0 ? FilmText : Phase == Phase.Night && !Run.FilmSeen ? $"Ein kleiner Fernseher. Es steckt immer dieselbe Kassette darin: '{Lore.FilmTitle}'." : "",
		"stove" when Phase == Phase.Night && Run.Soups <= 0 && !cooked => "Keine Dosen mehr. Drei Ringe im Staub. Am Laptop kann man neue bestellen.",
		"pflanze" or "puzzle" or "radio" => OwnedProp.Describe( Player.Aim, Run ),
		"door" when Phase == Phase.Visit && Visitor.State == NightVisitor.Step.Knocking && Guard.Kind == 2 => GuardTalk.Lamp,
		"door" when Phase == Phase.Day && ShopClosed && Guard.AtPost && !Coworker.AtDoor => Guard.Kind == 2 ? $"Uwe tippt an die Mütze. '{GuardTalk.Morning[Run.Day % GuardTalk.Morning.Length]}'" : "Die vier vom Agentur-Team steigen in einen Wagen ohne Kennzeichen.",
		"bedwindow" when Phase == Phase.Night && Run.ColdNight => Colleague.RefusedNight,
		"door" when Phase == Phase.Visit => Visitor.State == NightVisitor.Step.Knocking ? Run.DoubleStage switch { 1 => "Etwas kauert dicht vor der Scheibe.", 2 or 3 => "Er steht dicht vor der Scheibe. Er trägt fast Ihren Kittel.", _ => "Sie stehen dicht vor der Scheibe. Draußen. Und drinnen." } : "",
		"cat" when Phase == Phase.Night && !CatCalls => Speech.Length + Narration.Length > 0 && !Run.CanPet && !Run.CatHungry ? "" : Run.CatSick && Run.CanPet ? Gisela.SickEvening : Run.CatHungry ? Gisela.Hungry : "",
		"cat" when CatCalls => Run.CatHere ? global::Street.CatWaits : global::Street.CatOutside,
		"wanne" when Phase == Phase.Night && !(Narration.Length > 0) && !Run.CanBathe => Run.HoursLeft <= 0 ? Evening.Clock[0] : "Das Wasser ist kalt geworden.",
		"brief" when Phase == Phase.Night && !(Narration.Length > 0) && !Run.CanWrite && Run.HoursLeft <= 0 => Evening.Clock[0],
		"toilet" or "film" when Phase == Phase.Night && Run.HoursLeft <= 0 && !rested && FilmFrame < 0 && !Run.FilmSeen && Narration.Length == 0 => Evening.Clock[0],
		"karton" => Run.CatBuried ? Gisela.Box : "",
		"cat" => catLeft ? "" : Colleague.CatSight,
		"door" when Phase == Phase.Day && ShopClosed && Coworker.State == CoworkerActor.Step.Outside && Run.CatAtDoor.Length > 0 => Run.CatAtDoor,
		"door" => Phase == Phase.Day && Visit is not null && step is Step.Approaching or Step.AtDoor && Visit is not null ? $"{Visit.Person.Name} kommt. {Visit.DoorNote}" : "Die Straße ist leer. Eine Laterne brennt.",
		"mirror" => Player.Zoom ? mirrorText : Run.Wounded ? Mirror.Hurt : Mirror.Glance[Math.Clamp( Run.Guilt, 0, 5 )],
		"bedwindow" when Player.Zoom && HouseText().Length > 0 => HouseText(),
		"bedwindow" => Town.Anton[Math.Clamp( Run.Day - 1, 0, 6 )],
		"window" => Run.Gone.Count switch { 0 => "Vier Straßen, zwanzig Häuser. Überall brennt Licht.", < 4 => $"Dunkle Häuser: {Run.Gone.Count}. Man sieht sie sofort. Man sieht nur noch sie.", < 9 => $"Dunkle Häuser: {Run.Gone.Count}. Der Weg dazwischen wird leerer.", _ => $"Dunkle Häuser: {Run.Gone.Count} von 20. In keinem davon hat jemand das Geschirr weggeräumt." },
		"laptop" => Run.Ordered.Count > 0 ? "Bestellung kommt morgen früh." : "",
		_ => "",
	};

	string HouseText() => Street.IsValid() ? Street.Describe( Street.Aimed( Camera.WorldPosition, Camera.WorldRotation.Forward ) ) : "";
	// ---- der Film im Schlafzimmer
	/// <summary>Bild auf dem kleinen Fernseher, -1 = aus.</summary>
	public int FilmFrame { get; private set; } = -1;
	public string FilmText { get; private set; } = "";
	TimeSince filmTime;
	void NextFilm()
	{
		if ( FilmFrame < 0 && (Run.FilmSeen || Run.HoursLeft <= 0) ) return;
		if ( FilmFrame >= Lore.Film.Length ) { EndFilm(); return; }
		FilmFrame++; filmTime = 0; Sfx.Play( FilmFrame == 0 ? "static" : "paper", .25f );
		FilmText = FilmFrame < Lore.Film.Length ? Lore.Film[FilmFrame] : Run.WatchFilm();
	}
	void EndFilm() { FilmFrame = -1; FilmText = ""; }

	string mirrorText = ""; bool cooked, rested, catLeft; TimeSince catTime, scratch;

	public string Goal => Phase switch
	{
		Phase.Dream => "",
		Phase.Cat => catLeft || Stairs.OnStairs || SincePhase > 16 ? "" : "4:41 Uhr. Unten kratzt etwas an der Glastür. Klein. Geduldig.",
		Phase.Day when InAftermath || Trouble is not null || InspectMode => "",
		Phase.Day when AgentHere && Walking => "Jemand möchte mit Ihnen sprechen.",
		Phase.Day when ShopClosed && Coworker.State == CoworkerActor.Step.Teaching => "Reden Sie mit Larry. Oder schließen Sie gleich auf.",
		Phase.Day when ShopClosed && Coworker.AtDoor => "Larry klopft an die Glastür. Ist er es noch?",
		Phase.Day when ShopClosed => "Schließen Sie die Glastür auf, um die Schicht zu beginnen.",
		Phase.Visit when Visitor.State == NightVisitor.Step.Knocking => Stairs.OnStairs || SincePhase > 16 ? "" : Run.VisitCount == 0 ? "3:17 Uhr. Unten klopft etwas an die Glastür." : "3:17 Uhr. Unten klopft jemand an die Glastür.",
		Phase.Day when CanAct && Walking => "An der Theke wartet Kundschaft.",
		Phase.Paralysis or Phase.Walk => "",
		Phase.Night when CatCalls => "Gisela sitzt an der Glastür und wartet auf Sie. Sie können auch einfach ins Bett gehen.",
		Phase.Night when CanSleep && Player.IsUpstairs => Evening.Clock[Run.HoursLeft] + (Run.Hidden is null ? "" : " Irgendwo hier oben liegt etwas, das nicht Ihnen gehört."),
		Phase.Night when CanSleep => "Gehen Sie hinauf ins Bett (Tür hinten rechts, Treppe hoch).",
		Phase.Night when !NewsDone => $"Nachrichten ({NewsIndex + 1}/{News.Count}). An der Kasse: über den Schutz entscheiden.",
		Phase.Night => "Entscheiden Sie an der Kasse über den Schutz.",
		_ => "",
	};

	public void Interact()
	{
		if ( !Walking || !Playing || Covered || AgentHere || InAftermath ) return;
		switch ( Player.Aim )
		{
			case "door" when Guard.CanChat && Phase is Phase.Night or Phase.Cat && Guard.CanChat: Say( GuardTalk.Name, Game.Random.FromArray( GuardTalk.Chat ) ); break;
			case "door": UseDoor(); break;
			case "film" when Phase == Phase.Night: NextFilm(); break;
			case "coworker": Coworker.Talk(); break;
			case "mirror": if ( !Player.Zoom && Phase == Phase.Night && Run.MirrorScene() is { } shown ) { PlayScene( shown ); break; } Player.Zoom = !Player.Zoom; if ( Player.Zoom ) mirrorText = Run.LookInMirror(); break;
			case "cat" when CatCalls: BeginWalk(); break;
			case "fund" when Phase == Phase.Night && Run.Hidden is not null: { var f = Run.Find(); Say( "", "", f.Text ); Sfx.Play( f.Image == "kassette" ? "radio" : "paper", .5f ); break; }
			case "wanne" when Phase == Phase.Night && Run.CanBathe: Say( "", "", Run.Bathe() ); Sfx.Play( "breath", .3f, .8f ); break;
			case "brief" when Phase == Phase.Night && Run.CanWrite: Say( "", "", Run.Write() ); Sfx.Play( "paper", .6f ); break;
			case "window": Glasses.Use(); break;
			case "laptop" when Phase is Phase.Night or Phase.Day: ToggleLaptop(); break;
			case "stove" when Phase == Phase.Night && !cooked && Run.Soups > 0: cooked = true; Run.Soup(); Say( "", "", "Dosensuppe. Sie essen im Stehen. Der Löffel klingt sehr laut." ); break;
			case "toilet" when Phase == Phase.Night && !rested && Run.HoursLeft > 0: rested = true; Run.Breathe(); Say( "", "", "Der einzige Raum, in dem nie jemand geklopft hat. Sie zählen die Kacheln. Es sind so viele wie gestern." ); break;
			case "cat" when Phase == Phase.Cat && !catLeft: catLeft = true; catTime = 0; Run.SawCat(); Run.LetCatIn(); Visitor.Door.SetOpen( true ); Sfx.Play( "meow", .6f ); Say( "", "", Gisela.LetIn ); break;
			case "cat" when Phase == Phase.Night && House.OnBed && Run.CanPet: { var sick = Run.CatSick; Say( "", "", Run.PetCat() ); Sfx.Play( "purr", sick ? .3f : .7f, sick ? .85f : 1 ); break; }
			case "bed" when Phase == Phase.Cat: EndCat( catLeft ? "Sie schlafen nicht mehr ein." : Colleague.CatIgnored ); break;
			case "tv" or "bedwindow": Player.Zoom = !Player.Zoom; break;
			case "counter": Player.SitDown(); break;
			case "bed": GoToSleep(); break;
		}
	}

	public void Say( string who, string text, string note = "" ) { Speaker = who; Speech = text; Narration = note ?? ""; typed = 0; lastBlip = 0; }

	void BeginNight()
	{
		Coworker.Away(); SetPhase( Phase.Night ); News = Run.BuildNews(); NewsIndex = 0; NewsDone = false; ChosenSecurity = null; Decided = false; cooked = rested = false; ClosePanels(); EndFilm(); Speech = ""; Speaker = ""; Narration = ""; CanAct = false; ShowNews(); if ( Run.ColdNight && Run.ColleagueHere ) Coworker.Cold();
	}
	void ShowNews() { Tv = News[NewsIndex]; lineTime = 0; Sfx.Play( "static", .5f ); }

	/// <summary>Mitten in der Nacht: aus dem Bett, durch den dunklen Laden, zur Glastür.</summary>
	void BeginVisit()
	{
		SetPhase( Phase.Visit ); Say( "", "" ); Tv = new( "static0", "", "" ); Visitor.Begin(); Stairs.Begin( Run, false );
		Player.SitDown(); Player.StandUp( new Vector3( 12, -560, 0 ), new Angles( 2, 90, 0 ) ); Mood.Begin( Run );
	}
	/// <summary>Einmalig: Larry steht im Schlafzimmer.</summary>
	void BeginDream()
	{
		SetPhase( Phase.Dream ); Say( "", "" ); Tv = new( "static0", "", "" ); Player.SitDown(); Player.StandUp( new Vector3( -20, -575, 0 ), new Angles( 2, -8, 0 ) ); Coworker.BeginDream(); Mood.Begin( Run, true );
	}
	/// <summary>Sitzt Gisela an der Glastür und will, dass man mitkommt?</summary>
	public bool CatCalls => Phase == Phase.Night && Decided && Run.CatLeads && !Player.AtCounter && !Player.IsUpstairs;   // oben liegt sie auf dem Bett wie immer
	void BeginWalk() { EndFilm(); SetPhase( Phase.Walk ); Visitor.Door.SetOpen( true ); Sfx.Play( "doorbell", .3f, .8f ); Follow.Begin(); }
	/// <summary>Zurück in der Wohnung. Jemand war da.</summary>
	public void EndWalk() { Visitor.Door.SetOpen( false ); SetPhase( Phase.Night ); Player.SitDown(); Player.StandUp( new Vector3( 14, -540, 0 ), new Angles( 14, -110, 0 ) ); Say( "", "", global::Street.Home ); }
	void BeginParalysis() { SetPhase( Phase.Paralysis ); Say( "", "" ); Tv = new( "static0", "", "" ); Player.SitDown(); Player.StandUp( new Vector3( 10, -575, 0 ), new Angles( 2, 20, 0 ) ); Mood.Begin( Run, true ); Sleeper.Begin(); }
	public void EndParalysis( bool reached ) { SleepText = Run.EndParalysis( reached ); Say( "", "" ); SetPhase( Phase.Sleeping ); }
	/// <summary>Gisela kratzt an der Tür. Wer nachsieht, weiß morgen mehr über Larry.</summary>
	void BeginCat()
	{
		SetPhase( Phase.Cat ); Say( "", "" ); Stairs.Begin( Run, true ); Tv = new( "static0", "", "" ); catLeft = false; scratch = 10; Player.SitDown(); Player.StandUp( new Vector3( 12, -560, 0 ), new Angles( 2, 90, 0 ) ); Mood.Begin( Run );
	}
	void EndCat( string text ) { Run.CatDone(); Cat.Enabled = false; Visitor.Door.SetOpen( false ); SleepText = text; Say( "", "" ); Player.Zoom = false; SetPhase( Phase.Sleeping ); }
	/// <summary>Ihr Weg herein: Gehweg, Tür, um die Theke, zur Treppe.</summary>
	static readonly Vector3[] CatPath = { new( 201, 86, 0 ), new( 168, 88, 0 ), new( 122, 112, 0 ), new( 104, 40, 0 ), new( 104, -110, 0 ), new( 24, -160, 0 ) };
	void UpdateCat()
	{
		if ( !catLeft && scratch > 3.4f ) { scratch = 0; Sfx.Play( "scratch", Player.IsUpstairs ? .35f : .8f, Game.Random.Float( .9f, 1.1f ) ); }
		if ( catLeft && catTime > 7.5f ) { EndCat( Gisela.FirstNight ); return; }
		if ( !catLeft ) { Cat.Enabled = true; Cat.Image = "textures/world/gisela_scratch.png"; Cat.Size = 36; Cat.WorldPosition = new Vector3( 199, 86, 32 + MathF.Abs( MathF.Sin( Time.Now * 14 ) ) * .8f ); Cat.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (Cat.WorldPosition - Camera.WorldPosition).WithZ( 0 ) ).Yaw() ) * Rotation.FromRoll( MathF.Sin( Time.Now * 21 ) * 1.5f ); Cat.Tint = new Color( .62f, .62f, .66f ); return; }
		// hinein: Sie läuft zwischen den Beinen hindurch, einmal bleibt sie stehen und sieht zurück
		var way = MathX.Clamp( catTime - .5f, 0, 1.3f ) + MathX.Clamp( (catTime - 3) * 1.25f, 0, 9 ); var leg = Math.Min( (int)way, CatPath.Length - 2 ); var halt = (float)catTime is > 1.8f and < 3f; var at = Vector3.Lerp( CatPath[leg], CatPath[leg + 1], MathX.Clamp( way - leg, 0, 1 ) );
		if ( catTime > 2.4f ) Visitor.Door.SetOpen( false );
		// der Blick folgt ihr von selbst
		if ( way < CatPath.Length - 1.5f ) { var to = Rotation.LookAt( at + Vector3.Up * 9 - Camera.WorldPosition ).Angles(); Player.Look = Rotation.Slerp( Player.Look.ToRotation(), new Angles( MathX.Clamp( to.pitch, -10, 58 ), to.yaw, 0 ).ToRotation(), MathX.Clamp( Time.Delta * 5, 0, 1 ) ).Angles().WithRoll( 0 ); }
		Cat.Enabled = way < CatPath.Length - 1; Cat.Image = halt ? "textures/world/gisela_sit.png" : "textures/world/gisela_walk.png"; Cat.Size = 25; Cat.WorldPosition = at + Vector3.Up * (12.2f + (halt ? 0 : MathF.Abs( MathF.Sin( Time.Now * 11 ) ) * .7f)); Cat.WorldRotation = CatActor.Facing( Cat.WorldPosition, Camera.WorldPosition ); Cat.Tint = new Color( .7f, .68f, .68f );
	}
	public void EndDream( bool shot ) { var mercy = Run.MercyDream; Run.WakeUp(); SleepText = mercy ? Colleague.WakeMercy : shot ? Colleague.WakeShot : Colleague.WakeCaught; Say( "", "" ); SetPhase( Phase.Sleeping ); }
	public void Flicker( float seconds ) => flicker = seconds;

	int tip = -1; string whisper = "";
	/// <summary>Was Larry einem gerade zuruft: am ersten Tag Tipps, später ein Flüstern.</summary>
	public string Tip { get { var t = CurrentTip; if ( t != tipText ) { tipText = t; tipTime = 0; } return tipTime < 5 + t.Length * .06f ? t : ""; } }
	string tipText = ""; TimeSince tipTime;
	string CurrentTip => Phase != Phase.Day || Coworker.State != CoworkerActor.Step.Inside || InspectMode || AgentHere || step is Step.AgentComing or Step.Plea or Step.Confess or Step.Arrest or Step.Aftermath || Trouble is not null ? "" : Run.Day == 1 && tip >= 0 && tip < Colleague.Tips.Length ? Colleague.Tips[tip] : whisper;
	void UpdateTip()
	{
		if ( Run.Day != 1 || Visit is null ) return;
		var asked = CanAct && Visit.Cart.Any( x => x.Asked );
		tip = index switch { 1 => !CanAct ? 0 : asked ? 2 : 1, 2 or 3 => 3, 4 => Run.Briefed ? 4 : 3, 5 => 5, _ => -1 };
	}
	public void EndVisit( string text ) { SleepText = text; Say( "", "" ); Player.Zoom = false; SetPhase( Phase.Sleeping ); }

	void BeginDay()
	{
		CanAct = false; talk = null; pendingLine = null; var larryWasHere = Run.ColleagueInside; Run.StartDay(); Stairs.End(); index = 0; done = 0; ClosePanels(); SetPhase( Phase.Day ); Banner = $"TAG {Run.Day}"; bannerUntil = 3; Speech = ""; Narration = ""; Speaker = ""; Visit = null; SetStep( Step.Preparing );
		Player.SitDown(); Player.StandUp( new Vector3( 84, 136, 0 ), new Angles( 4, -25, 0 ) ); tip = -1; whisper = ""; if ( Run.Day > 1 ) Shelf.Morning( larryWasHere ? 1 : .35f, Run.StocksWrong ); Coworker.Morning(); var morning = $"{Run.CatMorning} {(Run.LarryStays ? "" : Run.Parcel)}".Trim(); if ( morning.Length > 0 && !Run.LarryStays ) Say( "", "", morning );
	}

	protected override void OnUpdate()
	{
		if ( Phase == Phase.Title ) { Menu.Update(); UpdateTitle(); }
		if ( Input.EscapePressed && (Playing || Menu.Open || Phase == Phase.Epilogue) && Phase != Phase.Ending ) { Input.EscapePressed = false; if ( Menu.Intro ) Menu.SkipIntro(); else Menu.Toggle(); }
		if ( Menu.Paused ) { Mouse.Visibility = MouseVisibility.Visible; PadKeys(); return; }
		if ( bannerUntil ) Banner = "";
		TypeSpeech();
		switch ( Phase )
		{
			case Phase.Day: UpdateInspect(); UpdateDay(); if ( Phase == Phase.Day ) { UpdateTip(); UpdateDayTv(); } break;
			case Phase.Night: if ( FilmFrame >= 0 && filmTime > 12 ) NextFilm(); if ( !NewsDone && lineTime > 3.5f + Tv.Text.Length * .055f ) NextNews(); break;
			case Phase.Cat: UpdateCat(); break;
			case Phase.Epilogue: if ( Train.Finished ) SetPhase( Phase.Ending ); break;
			case Phase.Sleeping when reviewing && Run.VisitTonight is false && phaseTime > 3: BackToTitle(); break;
			case Phase.Sleeping:
				if ( phaseTime > 5.5f ) { if ( Run.Ending == Ending.Survived ) { Coworker.Away(); SetPhase( Phase.Epilogue ); Train.Begin( Run ); } else if ( Run.Ending != Ending.None ) SetPhase( Phase.Ending ); else if ( Run.DreamTonight ) BeginDream(); else if ( Run.ParalysisTonight ) BeginParalysis(); else if ( Run.VisitTonight ) BeginVisit(); else if ( Run.CatTonight ) BeginCat(); else BeginDay(); }
				break;
			case Phase.Title or Phase.Ending or Phase.Visit or Phase.Dream or Phase.Paralysis: if ( tvTime > .12f ) { tvTime = 0; Tv = new( $"static{tvSlot++ % 3}", "", "" ); } break;
		}
		UpdateLook(); PadKeys(); Keys();
	}

	void UpdateDay()
	{
		switch ( step )
		{
			// Tag 1 und Tag 7: der Mann im Anzug
			case Step.None when Run.AgentDue( index ): if ( stepTime < 1.2f ) break; Customer.Approach( "textures/people/agent_shades.png" ); Say( "", "" ); SetStep( Step.AgentComing ); break;
			case Step.AgentComing:
				if ( Customer.State == CustomerVisual.Move.Waiting ) { Customer.Enter(); Sfx.Play( "doorbell", .5f, .7f ); flicker = .6f; }
				if ( Customer.State == CustomerVisual.Move.Standing ) { agentLine = 0; Say( "Mann im Anzug", AgentLines[0], Run.CatHere && Run.Briefed ? Gisela.AgentGlare : "" ); SetStep( Step.AgentTalk ); }
				break;
			case Step.AgentLeaving when stepTime > CustomerVisual.LeaveTime + 2.5f: Customer.Hide(); Say( "", "" ); SetStep( Step.None ); break;
			case Step.Confess when stepTime > .7f && !Customer.Unmasked: Customer.Unmask( Visit.Cold ? 1 : 0 ); flicker = .25f; Sfx.Play( "static", .5f ); NextWord(); break;
			case Step.Confess when stepTime > 1.3f && wordLine == 0: NextWord(); break;
			case Step.Arrest when stepTime > CustomerVisual.TakeTime + .3f:
				Customer.Hide(); if ( !Visit.Walker ) Sfx.Play( "lament", .8f ); Say( "", "", LeftBehind ); SetStep( Step.Aftermath );
				break;
			case Step.Talking:
				if ( pendingLine is not null && SpeechDone && lineDone > 1.6f && !InspectMode ) { talk = null; Say( Visit.Person.Name, pendingLine, Visit.Angry ? "Kein Trinkgeld mehr." : "" ); pendingLine = null; }
				// schlechte Nerven: Man sieht Dinge, die nicht da sind
				if ( Run.Seeing && !Visit.Walker && CanAct && !saw && stepTime > 3 && Game.Random.Float() < Time.Delta * .12f ) { saw = true; Customer.Flash( Visit.Person.Image( "true" ), .09f ); Sfx.Play( "static", .5f ); }
				break;
			case Step.None when stepTime > (index == 0 ? 1.5f : .7f):
				if ( index >= Run.Today.Count ) { Say( "", "", "Ladenschluss. Sie drehen das Schild um." ); SetStep( Step.Closing ); break; }
				Visit = Run.Today[index++]; turned = saw = false; pendingLine = null; Customer.Approach( Visit.Person.Image( Visit.Look ) ); Say( "", "" ); SetStep( Step.Approaching );
				break;
			case Step.Approaching when Customer.State == CustomerVisual.Move.Waiting:
				SetStep( Step.AtDoor );
				break;
			// kurz durchs Glas zu sehen, dann kommt die Person von selbst herein
			case Step.AtDoor when stepTime > 1.4f: Customer.Enter(); Sfx.Play( "doorbell", .5f ); Say( "", "" ); SetStep( Step.Arriving ); break;
			case Step.Arriving when stepTime > CustomerVisual.EnterTime + .1f:
				SpawnItems(); Say( Visit.Person.Name, Visit.Line, Visit.Note ); CanAct = true; whisper = Run.Whisper( Visit ) ?? ""; SetStep( Step.Talking );
				break;
			case Step.Going:
				if ( stepTime > .9f && Customer.State == CustomerVisual.Move.Standing ) Customer.Leave();
				if ( stepTime > .9f + CustomerVisual.LeaveTime + .5f ) { Customer.Hide(); Visit = null; Say( "", "" ); done++; AfterCustomer(); }
				break;
			case Step.Closing when stepTime > 2.5f: Run.CloseShop(); BeginNight(); break;
		}
	}

	void UpdateDayTv()
	{
		if ( tvTime < 7 ) return;
		tvTime = 0; var p = Run.Plan;
		Tv = (Run.Briefed ? tvSlot++ % 4 : tvSlot++ % 2 * 2) switch
		{
			0 => new( "ad_" + p.AdProduct, "WERBUNG", p.AdText ),
			2 => new( "ad_koingstrong", "WERBUNG", Catalog.DrinkSpot ),
			1 => new( "news", Catalog.Info( p.NewSign ).Title.ToUpperInvariant(), "" ),
			_ => new( "news", "VORRAT: " + Catalog.Get( p.PanicProduct ).Name.ToUpperInvariant(), "" ),
		};
	}

	bool saw; TimeSince lineDone;
	void TypeSpeech()
	{
		if ( typed >= Speech.Length ) return;
		lineDone = 0;
		typed += Time.Delta * 38;
		if ( (int)typed / 3 > lastBlip ) { lastBlip = (int)typed / 3; Sfx.Play( Phase == Phase.Visit ? "blip_him" : Phase == Phase.Day && Visit is { Walker: true } && Run.Day < 3 ? "blip_wrong" : "blip", .35f, Game.Random.Float( .9f, 1.1f ) ); }
	}

	void SpawnItems()
	{
		ClearItems(); var n = Visit.Cart.Count;
		for ( var i = 0; i < n; i++ )
		{
			var go = new GameObject( ItemRoot, true, "Ware" );
			var y = 15.5f - i * 9.2f + (4 - n) * -1.5f;
			go.WorldPosition = ItemRoot.WorldPosition + new Vector3( (i % 2) * -3f, y, 0 );
			var s = go.Components.Create<PngSprite>(); s.Size = 9.5f; s.Image = Visit.Cart[i].Product.Image; Items.Add( go );
		}
		foreach ( var c in Visit.Cart ) Shelf.Take( c.Product );   // fehlt jetzt hinten im Regal
		Sfx.Play( "beep", .4f );
	}
	void ClearItems() { foreach ( var i in Items ) i.Destroy(); Items.Clear(); }

	// ---- Titelbild: Draußen vor der Glastür steht jemand. Jedes Mal, wenn das Licht ausgeht, jemand anderes.
	[Property] public Angles TitleAngles { get; set; } = new( 3, 37, 0 );
	/// <summary>Auf sehr breiten Bildschirmen weiter, damit das Gesicht an der Tür nicht abgeschnitten wird.</summary>
	static float TitleFov => 2 * MathF.Atan( .488f * MathF.Max( 1, Screen.Width / MathF.Max( 1, Screen.Height ) / 1.778f ) ).RadianToDegree();
	TimeUntil titleNext; bool titleTrue;
	void UpdateTitle()
	{
		if ( Menu.Intro || !titleNext ) return;
		var was = Customer.State != CustomerVisual.Move.Away; titleNext = Game.Random.Float( 6, 11 ); flicker = .35f; Sfx.Play( "buzz", .2f );
		if ( was && !titleTrue && Game.Random.Float() < .35f ) { titleTrue = true; titleNext = .4f; Customer.Show( titlePerson.Image( "true" ) ); return; }
		titleTrue = false; if ( was && Game.Random.Float() < .3f ) { Customer.Hide(); titleNext = 3; return; }
		titlePerson = Game.Random.FromArray( People.All ); Customer.WaitOutside( titlePerson.Image( "base" ) );
	}
	Person titlePerson;

	/// <summary>Wie weit die Meldetaste schon gehalten ist, 0 bis 1.</summary>
	public float ReportHold { get; private set; } bool reportSpent;
	/// <summary>Alles, was nur der Controller tut. Schießen, Laufen und Umsehen laufen über die normalen Aktionen.</summary>
	void PadKeys()
	{
		if ( !Controls.Pad ) { PadNav.Clear(); ReportHold = 0; return; }
		bool a = Controls.A, b = Controls.B, book = Controls.Back;
		if ( Menu.Intro ) { if ( a || b || Controls.Start ) Menu.SkipIntro(); return; }
		if ( Controls.Start && Phase != Phase.Ending && Phase != Phase.Sleeping && Phase != Phase.Title ) { Menu.Toggle(); return; }
		if ( Menu.Open || Phase == Phase.Ending ) { PadNav.Move( true, Menu.Open || SincePhase > 1.5f ); if ( a ) PadNav.Click(); else if ( b ) Menu.Back(); return; }
		if ( Phase == Phase.Epilogue ) { if ( a && SpeechDone ) Train.Next(); return; }
		if ( !Playing ) return;
		if ( PleaOver || Phase == Phase.Walk && Follow.State == CatWalk.Step.Choosing ) { PadNav.Move( true ); if ( a && PadNav.Has ) PadNav.Click(); return; }
		if ( Onward( a, b, _ => false ) ) return;
		if ( ReadingLetter ) { if ( a || b || book ) ReadLetter( false ); return; }
		if ( LaptopOpen ) { PadNav.Move( true ); if ( a ) PadNav.Click(); else if ( b || book ) ToggleLaptop(); return; }
		if ( Trouble is not null ) { if ( TroubleResult.Length > 0 ) { if ( a ) EndTrouble(); return; } PadNav.Move( true ); if ( a ) PadNav.Click(); return; }
		if ( AgentHere ) { if ( a ) NextAgent(); return; }
		if ( InAftermath ) { if ( a ) EndAftermath(); return; }
		if ( BookOpen ) { PadNav.Scroll( Player.AtCounter ? Controls.Look.y + Controls.Direction( true ).y : Controls.Direction( false ).y ); if ( b || book ) BookOpen = false; else if ( Controls.Y && Run.Briefed ) ReadLetter( true ); return; }
		if ( InspectMode )
		{
			if ( Looking is not null ) { if ( b || a && Revealed ) EndLook(); return; }
			PadNav.Move( true, true ); if ( a ) PadNav.Click(); else if ( b ) ToggleInspect(); return;
		}
		if ( Visitor.CanShoot || Phase == Phase.Dream ) return;   // schießen: rechter Abzug
		if ( Phase == Phase.Visit && Visitor.State != NightVisitor.Step.Knocking )
		{
			PadNav.Move( false ); if ( !a ) return;
			if ( PadNav.Has ) PadNav.Click(); else if ( !SpeechDone ) typed = Speech.Length; else Visitor.Next(); return;
		}
		if ( Coworker.Talking ) { if ( a ) { if ( !SpeechDone ) typed = Speech.Length; else Coworker.Talk(); } return; }
		if ( book ) { BookOpen = true; return; }
		if ( Controls.LT ) Drink();
		if ( Walking )
		{
			PadNav.Move( false ); if ( a ) { if ( PadNav.Has ) PadNav.Click(); else Interact(); }
			if ( Controls.X && WatchingTv ) NextNews(); return;
		}
		// an der Kasse
		if ( ShopClosed ) { if ( a ) UseDoor(); return; }
		PadNav.Move( false, TalkMenu ); if ( b ) { if ( TalkMenu ) TalkMenu = false; PadNav.Clear(); return; }
		if ( a ) { if ( PadNav.Has ) PadNav.Click(); else if ( !SpeechDone ) typed = Speech.Length; else if ( TalkGoesOn ) Talk(); else NextNews(); return; }
		if ( !Controls.HoldReport || !CanAct || TalkMenu || !Run.Briefed ) { ReportHold = 0; if ( !Controls.HoldReport ) reportSpent = false; }
		else if ( !reportSpent ) { ReportHold += Time.Delta / .8f; if ( ReportHold >= 1 ) { ReportHold = 0; reportSpent = true; Controls.Rumble( .8f, 350 ); Report(); return; } }
		if ( TalkMenu ) return;
		if ( Controls.X ) Serve(); else if ( Controls.Y ) Talk(); else if ( Controls.LB ) ToggleInspect();
	}

	/// <summary>Eine Taste für alles, was nur "weiter" heißt: Szene, Fernglas, Kamera, Bitten, Geständnis, Gespräch auf der Straße.</summary>
	bool Onward( bool next, bool back, Func<int, bool> number )
	{
		if ( Vision is not null ) { if ( next ) NextSlide(); return true; }
		if ( Glasses.InUse ) { if ( back ) Glasses.Stop(); else if ( next ) { if ( Glasses.State == Binoculars.Mode.Free ) Glasses.Stop(); else Glasses.Next(); } return true; }
		if ( Cam.Open ) { if ( back ) Cam.Close(); else if ( next ) Cam.Next(); return true; }
		if ( Pleading ) { if ( PleaOver && number( 1 ) ) LetGo(); else if ( PleaOver && number( 2 ) ) PressButton(); else if ( next && !PleaOver ) NextPlea(); return true; }
		if ( Confessing ) { if ( next ) NextWord(); return true; }
		if ( Phase == Phase.Walk && Follow.Busy ) { if ( Follow.State == CatWalk.Step.Choosing ) { for ( var i = 0; i < 3; i++ ) if ( number( i + 1 ) ) { Follow.Choose( i ); break; } } else if ( next ) Follow.Next(); return true; }
		return Phase is Phase.Walk or Phase.Paralysis;
	}

	void Keys()
	{
		if ( Playing && Onward( Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" ) || !Pleading && Follow.State != CatWalk.Step.Choosing && Input.Pressed( "attack1" ), Input.Keyboard.Pressed( "tab" ) || Input.Pressed( "attack2" ), n => Input.Keyboard.Pressed( $"{n}" ) ) ) return;
		if ( Phase == Phase.Epilogue && (Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" ) || Input.Pressed( "attack1" )) ) { if ( SpeechDone ) Train.Next(); return; }
		if ( !Playing ) return;
		var next = Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" );
		if ( ReadingLetter ) { if ( next || Input.Keyboard.Pressed( "tab" ) || Input.Pressed( "attack1" ) && SinceNote > .3f ) ReadLetter( false ); return; }
		if ( LaptopOpen ) { if ( next || Input.Keyboard.Pressed( "tab" ) ) ToggleLaptop(); return; }
		if ( Trouble is not null ) { if ( TroubleResult.Length > 0 ) { if ( next ) EndTrouble(); } else if ( Input.Keyboard.Pressed( "1" ) ) Settle( true ); else if ( Input.Keyboard.Pressed( "2" ) ) Settle( false ); return; }
		if ( AgentHere ) { if ( next ) NextAgent(); return; }
		if ( InAftermath ) { if ( next ) EndAftermath(); return; }
		if ( InspectMode )
		{
			if ( Looking is not null ) { if ( Revealed ? next : Input.Keyboard.Pressed( "e" ) ) EndLook(); return; }
			for ( var i = 0; i < 4; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) LookAt( (Part)i );
			if ( Input.Keyboard.Pressed( "e" ) ) ToggleInspect(); return;
		}
		if ( Visitor.CanShoot && (Input.Pressed( "attack1" ) || Input.Keyboard.Pressed( "space" )) ) { Visitor.Shoot(); return; }
		if ( Phase == Phase.Visit && Visitor.State != NightVisitor.Step.Knocking )
		{
			if ( Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" ) ) { if ( !SpeechDone ) typed = Speech.Length; else Visitor.Next(); }
			if ( Visitor.State == NightVisitor.Step.Choosing ) for ( var i = 0; i <= Visitor.Topics.Count; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) { if ( i < Visitor.Topics.Count ) Visitor.Choose( i ); else Visitor.Silence(); break; }
			return;
		}
		if ( Phase == Phase.Dream ) { if ( Input.Pressed( "attack1" ) || Input.Keyboard.Pressed( "space" ) ) Coworker.Shoot(); return; }
		if ( Phase == Phase.Day && Coworker.State == CoworkerActor.Step.Choosing ) for ( var i = 0; i < Colleague.Tests.Length + 2; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) { Coworker.Choose( i ); return; }
		if ( Coworker.Talking && (Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" ) || Input.Pressed( "attack1" )) ) { if ( !SpeechDone ) typed = Speech.Length; else Coworker.Talk(); return; }
		if ( Input.Keyboard.Pressed( "tab" ) ) BookOpen = !BookOpen;
		if ( Input.Keyboard.Pressed( "q" ) ) Drink();
		if ( Walking )
		{
			if ( Input.Keyboard.Pressed( "e" ) || Input.Pressed( "attack1" ) ) Interact();
			if ( WatchingTv && Input.Keyboard.Pressed( "space" ) ) NextNews();
			return;
		}
		if ( Input.Keyboard.Pressed( "e" ) ) UseDoor();
		if ( TalkMenu ) { for ( var i = 0; i < 4; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) { Talk( (Topic)i ); return; } if ( Input.Keyboard.Pressed( "e" ) || Input.Keyboard.Pressed( "space" ) ) TalkMenu = false; return; }
		if ( Input.Keyboard.Pressed( "4" ) ) ToggleInspect();
		if ( Input.Keyboard.Pressed( "1" ) ) Serve();
		if ( Input.Keyboard.Pressed( "2" ) ) Report();
		if ( Input.Keyboard.Pressed( "3" ) ) Talk();
		if ( Input.Keyboard.Pressed( "space" ) ) { if ( typed < Speech.Length ) typed = Speech.Length; else if ( TalkGoesOn ) Talk(); else NextNews(); }
	}

	void UpdateLook()
	{
		// Licht: Tag = Neon mit seltenem Flackern, Nacht = nur Fernseher
		var target = Phase == Phase.Day ? 1f : Phase == Phase.Night ? .22f : Phase is Phase.Visit or Phase.Cat ? .055f : Phase is Phase.Dream or Phase.Paralysis or Phase.Walk ? .05f : Phase == Phase.Title ? .3f : .12f;
		light = MathX.Lerp( light, target, Time.Delta * 2 );
		if ( Phase == Phase.Day && flicker && Game.Random.Float() < Time.Delta * (.04f + Run.Threat * .0015f) ) flicker = .25f;
		var l = light * (Pleading ? .42f : Confessing ? .6f : 1) * (!flicker && Game.Random.Float() < .5f ? .35f : 1);
		red = MathX.Clamp( red - Time.Delta * .4f, 0, 1 );
		var pulse = red * (.6f + .4f * MathF.Sin( Time.Now * 12 ));
		var mul = new Color( l * (1 + pulse * .5f), l * (1 - pulse * .75f), l * (1 - pulse * .75f) );
		if ( Mood.Awake ) { mul = new Color( l * .85f, l * .95f, l ); }
		if ( Phase == Phase.Night ) mul = new Color( l * .75f, l * .95f, l * 1.25f );
		foreach ( var (s, c) in lights ) if ( s.IsValid() ) s.LightColor = new Color( c.r * mul.r, c.g * mul.g, c.b * mul.b, 1 );
		foreach ( var (s, c) in tubes ) if ( s.IsValid() ) s.SetTint( new Color( c.r * mul.r, c.g * mul.g, c.b * mul.b, 1 ) );

		var a = Phase == Phase.Title ? TitleAngles : InspectMode || Pleading || Confessing ? new Angles( 1, 8.2f, 0 ) : Phase == Phase.Day ? DayAngles : NightAngles;
		Player.Avoid = Customer.State is CustomerVisual.Move.Entering or CustomerVisual.Move.Leaving or CustomerVisual.Move.Standing ? Customer.Sprite.WorldPosition.WithZ( 0 ) : null;
		Player.MoveTarget( "coworker", Coworker.State is CoworkerActor.Step.Teaching or CoworkerActor.Step.Inside ? Coworker.Position + Vector3.Up * 16 : new Vector3( 0, 0, -9999 ) );
		Player.MoveTarget( "door", Phase == Phase.Cat && !catLeft ? new Vector3( 0, 0, -9999 ) : new Vector3( 184, 88, 52 ) );   // sonst verdeckt die Tür die Katze
		var fund = Phase == Phase.Night && Player.IsUpstairs ? Run.Hidden : null; var spot = fund is null ? new Vector3( 0, 0, -9999 ) : Places.GetValueOrDefault( fund.Place ).At; Player.MoveTarget( "fund", spot );
		if ( Leftover.IsValid() ) { Leftover.Enabled = fund is not null; if ( fund is not null ) { var (at, size, flat) = Places.GetValueOrDefault( fund.Place ); Leftover.Image = $"textures/home/vor_{fund.Image}.png"; Leftover.Size = size; Leftover.WorldPosition = at; Leftover.WorldRotation = flat is { } f ? Rotation.FromYaw( f ) : CatActor.Facing( at, Camera.WorldPosition ); } }
		Player.MoveTarget( "cat", CatCalls ? Run.CatHere ? new Vector3( 166, 92, 12 ) : new Vector3( 192, 86, 20 ) : Phase == Phase.Cat && !catLeft ? new Vector3( 192, 86, 36 ) : Phase == Phase.Night && House.OnBed ? House.Position + Vector3.Up * 8 : new Vector3( 0, 0, -9999 ) ); if ( Phase is not (Phase.Cat or Phase.Walk) && Cat.IsValid() ) { Cat.Enabled = CatCalls && !Run.CatHere; if ( Cat.Enabled ) { Cat.Image = "textures/world/gisela_sit.png"; Cat.Size = 23; Cat.Tint = new Color( .7f, .68f, .68f ); Cat.WorldPosition = new Vector3( 199, 86, 11.2f ); Cat.WorldRotation = CatActor.Facing( Cat.WorldPosition, Camera.WorldPosition ); } }
		if ( Phase == Phase.Epilogue || Phase == Phase.Ending && Train.Riding ) { Mouse.Visibility = MouseVisibility.Visible; ambience?.Stop( 1 ); ambience = null; return; }
		Player.Tick( Playing && !Covered && !InspectMode && !Pleading && !Confessing && !(Phase == Phase.Walk && Follow.Busy), a, Phase == Phase.Title ? TitleFov : InspectMode ? 27 : Pleading || Confessing ? 40 : Phase == Phase.Day ? 70 : 52, Run is { Wounded: true } ? MathF.Sin( Time.Now * .8f ) * 1.2f : 0 );
		if ( City.IsValid() ) City.SetLit( Run is null ? 1 : 1.05f - Run.Decay );

		var want = Phase == Phase.Day ? "hum" : "night";
		if ( ambience is { } amb && amb.IsValid() ) amb.Volume = MathX.Lerp( amb.Volume, Pleading ? .02f : .5f, Time.Delta * 4 );   // beim Bitten wird es still
		if ( ambience is null || ambience.IsStopped || ambienceName != want ) { ambience?.Stop( 1 ); ambience = Sfx.Play( want, .5f ); ambienceName = want; }
	}
}
