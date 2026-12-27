public enum Phase { Title, Intro, Visit, Dream, Day, Night, Sleeping, Ending }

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
	[Property] public GameObject ItemRoot { get; set; }
	/// <summary>Alles unter diesem Objekt mit dem Tag "shoplight" (Lichter, Leuchtröhren) wird gedimmt und flackert.</summary>
	[Property] public GameObject RoomRoot { get; set; }
	[Property] public Angles DayAngles { get; set; } = new( 11, 0, 0 );
	[Property] public Angles NightAngles { get; set; } = new( 2, -15, 0 );

	public Phase Phase { get; private set; } = Phase.Title;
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
	public bool CanSleep => Phase == Phase.Night && NewsDone && (ChosenSecurity is not null || Run.Day == 0);
	public string SleepText { get; private set; } = "";
	public TvLine Tv { get; private set; } = new( "static0", "", "" );
	public readonly List<GameObject> Items = new();

	/// <summary>Jemand steht draußen und wartet, dass die Tür aufgeht.</summary>
	public bool SomeoneWaits => Phase == Phase.Day && step == Step.AtDoor;
	/// <summary>Morgens, bevor die Tür aufgeschlossen ist.</summary>
	public bool ShopClosed => Phase == Phase.Day && step == Step.Preparing;
	public bool Walking => Player.IsValid() && !Player.AtCounter;
	public bool Playing => Phase is Phase.Day or Phase.Night or Phase.Visit or Phase.Dream;
	public bool BookOpen { get; set; }
	public bool WatchingTv => Walking && Player.Aim == "tv";

	enum Step { Preparing, None, Approaching, AtDoor, Arriving, Talking, Going, Closing }
	Step step; TimeSince stepTime, phaseTime, lineTime, tvTime; TimeUntil flicker, bannerUntil;
	int index, tvSlot, lastBlip; float typed, light = 1, red; SoundHandle ambience; string ambienceName;
	readonly Dictionary<Light, Color> lights = new(); readonly Dictionary<RoomBox, Color> tubes = new();

	protected override void OnAwake() => Current = this;
	protected override void OnDestroy() { ambience?.Stop(); if ( Current == this ) Current = null; }
	protected override void OnStart()
	{
		foreach ( var l in RoomRoot.Components.GetAll<Light>( FindMode.EverythingInSelfAndDescendants ).Where( x => x.Tags.Has( "shoplight" ) ) ) lights[l] = l.LightColor;
		foreach ( var t in RoomRoot.Components.GetAll<RoomBox>( FindMode.EverythingInSelfAndDescendants ).Where( x => x.Tags.Has( "shoplight" ) ) ) tubes[t] = t.Tint;
		if ( Run is not null ) return; // schon beim Laden gestartet
		Customer.Hide(); SetPhase( Phase.Title );
	}

	void SetPhase( Phase p ) { Phase = p; phaseTime = 0; tvTime = 100; }
	void SetStep( Step s ) { step = s; stepTime = 0; }

	// ------------------------------------------------------------ Eingaben (UI)
	public void NewGame( int? seed = null )
	{
		Run = new Run( seed ?? Game.Random.Int( 1, 1000000 ) ); Visit = null; ClearItems(); Customer.Hide(); BookOpen = false; Visitor.End(); Coworker.Away(); Player.SitDown(); BeginNight();
	}

	public int IntroPage { get; private set; }
	/// <summary>Neues Spiel mit dem geheimen Auftrag beginnen.</summary>
	public void StartIntro() { IntroPage = 0; SetPhase( Phase.Intro ); ReadPage(); }
	public void NextPage() { if ( Phase != Phase.Intro ) return; if ( !SpeechDone ) { typed = Speech.Length; return; } if ( ++IntroPage >= Mission.Pages.Length ) NewGame(); else ReadPage(); }
	public void SkipIntro() { if ( Phase == Phase.Intro ) NewGame(); }
	void ReadPage() { Say( "", Mission.Pages[IntroPage].Text ); Sfx.Play( "paper", .7f ); }

	public void Ask( CartItem item )
	{
		if ( !CanAct || item.Asked || !Run.CanAsk( Visit ) ) return;
		Run.Ask( Visit, item ); talk = null; Say( Visit.Person.Name, item.Answer, item.Plain ? "Nichts Auffälliges." : "" ); Sfx.Play( "paper", .6f );
	}

	List<string> talk; int talkIndex;
	/// <summary>Läuft gerade ein Gespräch mit weiteren Sätzen?</summary>
	public bool TalkGoesOn => CanAct && talk is not null && talkIndex < talk.Count - 1;
	/// <summary>Gespräch beginnen oder weiter zuhören.</summary>
	public void Talk()
	{
		if ( !CanAct ) return;
		if ( TalkGoesOn ) { Say( Visit.Person.Name, talk[++talkIndex] ); return; }
		if ( !Run.CanTalk( Visit ) ) return;
		talk = Run.Talk( Visit ); talkIndex = 0; Say( Visit.Person.Name, talk[0] );
	}

	public void Drink()
	{
		if ( Phase != Phase.Day || !Run.CanDrink ) return;
		Run.Drink(); Sfx.Play( "can", .8f );
	}

	public void Serve()
	{
		if ( !CanAct ) return;
		CanAct = false; Run.Serve( Visit ); Sfx.Play( "register", .7f );
		Say( Visit.Person.Name, Visit.Tip > 0 ? "Stimmt so. Behalten Sie den Rest." : Visit.Walker ? "Danke. Danke." : "Danke, bis bald!" );
		if ( Visit.Walker && Game.Random.Float() < .4f ) { flicker = .5f; Customer.Flash( Visit.Person.Image( "true" ), .12f ); Sfx.Play( "static", .8f ); }
		talk = null; whisper = ""; ClearItems(); SetStep( Step.Going );
	}

	public void Report()
	{
		if ( !CanAct ) return;
		CanAct = false; Run.Report( Visit ); Sfx.Play( "alarm", .6f ); red = 1;
		Say( Visit.Person.Name, Visit.Walker ? "Ihr Gesicht. Ich habe es mir gemerkt." : "Was? Nein! Ich wollte doch nur einkaufen!" );
		talk = null; ClearItems(); SetStep( Step.Going );
	}

	public void NextNews()
	{
		if ( Phase != Phase.Night || NewsDone ) return;
		if ( NewsIndex >= News.Count - 1 ) { NewsDone = true; return; }
		NewsIndex++; ShowNews();
	}

	public void BuySecurity( Security s )
	{
		if ( Phase != Phase.Night || Run.Day == 0 || !Run.CanAfford( s ) ) return;
		ChosenSecurity = s; Sfx.Play( "beep", .5f );
	}

	public void GoToSleep()
	{
		if ( !CanSleep ) return;
		SleepText = Run.Sleep( ChosenSecurity ?? Run.Protection[0] ); SetPhase( Phase.Sleeping );
		if ( Run.Ending is Ending.Killed or Ending.Overrun ) Sfx.Play( "stinger", .9f );
		else if ( Run.VisitTonight ) Sfx.Play( "glassknock", .9f, .85f );
	}

	public void BackToTitle() { Run = null; BookOpen = false; Visitor.End(); Coworker.Away(); Player.SitDown(); Visit = null; Customer.Hide(); SetPhase( Phase.Title ); }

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
	public string Prompt => !Walking || !Playing || Phase == Phase.Dream || Coworker.Talking ? "" : Player.Aim switch
	{
		"door" when ShopClosed && Coworker.AtDoor => Coworker.State == CoworkerActor.Step.Outside ? "Mit Larry reden" : "",
		"coworker" => Coworker.State == CoworkerActor.Step.Teaching ? "Mit Larry reden" : Coworker.State == CoworkerActor.Step.Inside ? "Larry ansprechen" : "",
		"door" => ShopClosed ? "Tür aufschließen und Schicht beginnen" : Phase == Phase.Visit && Visitor.State == NightVisitor.Step.Knocking ? "An die Scheibe treten" : "",
		"tv" => Player.Zoom ? "Wegsehen" : "Genauer hinsehen",
		"mirror" => Player.Zoom ? "Wegsehen" : "In den Spiegel sehen",
		"window" or "bedwindow" => Player.Zoom ? "Wegsehen" : "Über die Stadt schauen",
		"counter" => "An die Kasse",
		"bed" when Phase == Phase.Night => CanSleep ? "Schlafen" : !NewsDone ? "Noch nicht müde. Die Nachrichten laufen noch." : "Erst an der Kasse über den Schutz entscheiden",
		_ => "",
	};

	/// <summary>Kleiner Text zu dem, was man gerade ansieht.</summary>
	public string Sight => !Walking || !Playing ? "" : Player.Aim switch
	{
		"door" when Phase == Phase.Visit => Visitor.State == NightVisitor.Step.Knocking ? Run.DoubleStage switch { 1 => "Etwas kauert dicht vor der Scheibe.", 2 or 3 => "Er steht dicht vor der Scheibe. Er trägt fast Ihren Kittel.", _ => "Sie stehen dicht vor der Scheibe. Draußen. Und drinnen." } : "",
		"door" => Phase == Phase.Day && step is Step.Approaching or Step.AtDoor ? $"{Visit.Person.Name} kommt. {Visit.DoorNote}" : "Die Straße ist leer. Eine Laterne brennt.",
		"mirror" => Run.Wounded ? "Das sind Sie. Der Riss in der Wange war gestern noch nicht da." : Run.VisitCount switch { 0 => "Das sind Sie. Braune Haare, grüner Kittel, müde Augen. Merken Sie sich das.", 1 => "Das sind Sie. Sie heben die Hand. Das Spiegelbild auch.", 2 or 3 => "Das sind Sie. Das Spiegelbild blinzelt ein wenig zu spät.", _ => "Einer von Ihnen beiden hat gerade gelächelt." },
		"window" or "bedwindow" => Run.Threat switch { < 25 => "Die Stadt leuchtet. Überall ist jemand zu Hause.", < 50 => "Einige Fenster bleiben heute dunkel.", < 75 => "Ganze Häuser sind schwarz. Niemand macht mehr Licht.", _ => "Kaum noch ein Fenster brennt. In einem winkt jemand." },
		_ => "",
	};

	public string Goal => Phase switch
	{
		Phase.Dream => "",
		Phase.Day when ShopClosed && Coworker.State == CoworkerActor.Step.Teaching => "Reden Sie mit Larry. Oder schließen Sie gleich auf.",
		Phase.Day when ShopClosed && Coworker.AtDoor => "Larry klopft an die Glastür. Ist er es noch?",
		Phase.Day when ShopClosed => "Schließen Sie die Glastür auf, um die Schicht zu beginnen.",
		Phase.Visit when Visitor.State == NightVisitor.Step.Knocking => Run.Day == 0 ? "Etwas klopft an die Glastür im Laden. Sehen Sie nach." : "Jemand klopft an die Glastür. Sehen Sie nach.",
		Phase.Day when CanAct && Walking => "An der Theke wartet Kundschaft.",
		Phase.Night when !NewsDone => $"Im Fernsehen laufen die Nachrichten ({NewsIndex + 1}/{News.Count}). Zusehen ist freiwillig.",
		Phase.Night when CanSleep => "Legen Sie sich im Schlafzimmer hin (Tür hinten rechts).",
		Phase.Night => "Entscheiden Sie an der Kasse über den Schutz.",
		_ => "",
	};

	public void Interact()
	{
		if ( !Walking || !Playing ) return;
		switch ( Player.Aim )
		{
			case "door": UseDoor(); break;
			case "coworker": Coworker.Talk(); break;
			case "tv" or "window" or "bedwindow" or "mirror": Player.Zoom = !Player.Zoom; break;
			case "counter": Player.SitDown(); break;
			case "bed": GoToSleep(); break;
		}
	}

	public void Say( string who, string text, string note = "" ) { Speaker = who; Speech = text; Narration = note ?? ""; typed = 0; lastBlip = 0; }

	void BeginNight()
	{
		Coworker.Away(); SetPhase( Phase.Night ); News = Run.BuildNews(); NewsIndex = 0; NewsDone = false; ChosenSecurity = null; Speech = ""; Narration = ""; CanAct = false; ShowNews();
	}
	void ShowNews() { Tv = News[NewsIndex]; lineTime = 0; Sfx.Play( "static", .5f ); }

	/// <summary>Mitten in der Nacht: aus dem Bett, durch den dunklen Laden, zur Glastür.</summary>
	void BeginVisit()
	{
		SetPhase( Phase.Visit ); Say( "", "" ); Tv = new( "static0", "", "" ); Visitor.Begin();
		Player.SitDown(); Player.StandUp( new Vector3( 10, -320, 0 ), new Angles( 2, 95, 0 ) ); Banner = "3:17 UHR"; bannerUntil = 2.5f;
	}
	/// <summary>Einmalig: Larry steht im Schlafzimmer.</summary>
	void BeginDream()
	{
		SetPhase( Phase.Dream ); Say( "", "" ); Tv = new( "static0", "", "" ); Player.SitDown(); Player.StandUp( new Vector3( -20, -308, 0 ), new Angles( 2, -20, 0 ) ); Coworker.BeginDream();
	}
	public void EndDream( bool shot ) { Run.WakeUp(); SleepText = shot ? Colleague.WakeShot : Colleague.WakeCaught; Say( "", "" ); SetPhase( Phase.Sleeping ); }
	public void Flicker( float seconds ) => flicker = seconds;

	int tip = -1; string whisper = "";
	/// <summary>Was Larry einem gerade zuruft: am ersten Tag Tipps, später ein Flüstern.</summary>
	public string Tip => Phase != Phase.Day || Coworker.State != CoworkerActor.Step.Inside ? "" : Run.Day == 1 && tip >= 0 && tip < Colleague.Tips.Length ? Colleague.Tips[tip] : whisper;
	void UpdateTip()
	{
		if ( Run.Day != 1 || Visit is null ) return;
		var asked = CanAct && Visit.Cart.Any( x => x.Asked );
		tip = index switch { 1 => !CanAct ? 0 : asked ? 2 : 1, 2 => 3, 3 => 4, 4 => 5, _ => -1 };
	}
	public void EndVisit( string text ) { SleepText = text; Say( "", "" ); Player.Zoom = false; SetPhase( Phase.Sleeping ); }

	void BeginDay()
	{
		Run.StartDay(); index = 0; SetPhase( Phase.Day ); Banner = $"TAG {Run.Day}"; bannerUntil = 3; Speech = ""; Narration = ""; Speaker = ""; Visit = null; SetStep( Step.Preparing );
		Player.SitDown(); Player.StandUp( new Vector3( 84, 136, 0 ), new Angles( 4, -25, 0 ) ); Coworker.Morning(); tip = -1; whisper = "";
	}

	protected override void OnUpdate()
	{
		if ( bannerUntil ) Banner = "";
		TypeSpeech();
		switch ( Phase )
		{
			case Phase.Day: UpdateDay(); if ( Phase == Phase.Day ) UpdateTip(); UpdateDayTv(); break;
			case Phase.Night: if ( !NewsDone && lineTime > 3.5f + Tv.Text.Length * .055f ) NextNews(); break;
			case Phase.Sleeping:
				if ( phaseTime > (Run.Day == 0 ? 3.5f : 6f) ) { if ( Run.Ending != Ending.None ) SetPhase( Phase.Ending ); else if ( Run.DreamTonight ) BeginDream(); else if ( Run.VisitTonight ) BeginVisit(); else BeginDay(); }
				break;
			case Phase.Title or Phase.Ending or Phase.Visit or Phase.Dream or Phase.Intro: if ( tvTime > .12f ) { tvTime = 0; Tv = new( $"static{tvSlot++ % 3}", "", "" ); } break;
		}
		UpdateLook(); Keys();
	}

	void UpdateDay()
	{
		switch ( step )
		{
			case Step.None when stepTime > (index == 0 ? 1.5f : .7f):
				if ( index >= Run.Today.Count ) { Say( "", "", "Ladenschluss. Sie drehen das Schild um." ); SetStep( Step.Closing ); break; }
				Visit = Run.Today[index++]; Customer.Approach( Visit.Person.Image( Visit.Look ) ); Say( "", "" ); SetStep( Step.Approaching );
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
				if ( stepTime > .9f && Customer.State == CustomerVisual.Move.Standing ) { if ( Visit.Outcome == Outcome.Served ) Customer.Leave(); else Customer.Take(); }
				if ( stepTime > (Visit.Outcome == Outcome.Served ? .9f + CustomerVisual.LeaveTime + .5f : 2.8f) ) { Customer.Hide(); Visit = null; Say( "", "" ); SetStep( Step.None ); }
				break;
			case Step.Closing when stepTime > 2.5f: Run.CloseShop(); BeginNight(); break;
		}
	}

	void UpdateDayTv()
	{
		if ( tvTime < 7 ) return;
		tvTime = 0; var p = Run.Plan;
		Tv = (tvSlot++ % 4) switch
		{
			0 => new( "ad_" + p.AdProduct, "WERBUNG", p.AdText ),
			2 => new( "ad_koingstrong", "WERBUNG", Catalog.DrinkSpot ),
			1 => new( "news", Catalog.Info( p.NewSign ).Title.ToUpperInvariant(), "" ),
			_ => new( "news", "VORRAT: " + Catalog.Get( p.PanicProduct ).Name.ToUpperInvariant(), "" ),
		};
	}

	void TypeSpeech()
	{
		if ( typed >= Speech.Length ) return;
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
		Sfx.Play( "beep", .4f );
	}
	void ClearItems() { foreach ( var i in Items ) i.Destroy(); Items.Clear(); }

	void Keys()
	{
		if ( Phase == Phase.Intro && Input.Keyboard.Pressed( "space" ) ) NextPage();
		if ( !Playing ) return;
		if ( Phase == Phase.Visit && Visitor.State != NightVisitor.Step.Knocking )
		{
			if ( Input.Keyboard.Pressed( "space" ) || Input.Keyboard.Pressed( "e" ) ) { if ( !SpeechDone ) typed = Speech.Length; else Visitor.Next(); }
			for ( var i = 0; i < 3; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) Visitor.Choose( i );
			if ( Input.Keyboard.Pressed( "4" ) ) Visitor.Silence();
			return;
		}
		if ( Phase == Phase.Dream ) { if ( Input.Pressed( "attack1" ) || Input.Keyboard.Pressed( "space" ) ) Coworker.Shoot(); return; }
		if ( Phase == Phase.Day && Coworker.State == CoworkerActor.Step.Choosing ) for ( var i = 0; i < 5; i++ ) if ( Input.Keyboard.Pressed( $"{i + 1}" ) ) { Coworker.Choose( i ); return; }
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
		if ( Input.Keyboard.Pressed( "1" ) ) Serve();
		if ( Input.Keyboard.Pressed( "2" ) ) Report();
		if ( Input.Keyboard.Pressed( "3" ) ) Talk();
		if ( Input.Keyboard.Pressed( "space" ) ) { if ( typed < Speech.Length ) typed = Speech.Length; else if ( TalkGoesOn ) Talk(); else NextNews(); }
	}

	void UpdateLook()
	{
		// Licht: Tag = Neon mit seltenem Flackern, Nacht = nur Fernseher
		var target = Phase == Phase.Day ? 1f : Phase == Phase.Night ? .22f : Phase == Phase.Visit ? .09f : Phase == Phase.Dream ? .05f : .12f;
		light = MathX.Lerp( light, target, Time.Delta * 2 );
		if ( Phase == Phase.Day && flicker && Game.Random.Float() < Time.Delta * (.04f + Run.Threat * .0015f) ) flicker = .25f;
		var l = light * (!flicker && Game.Random.Float() < .5f ? .35f : 1);
		red = MathX.Clamp( red - Time.Delta * .4f, 0, 1 );
		var pulse = red * (.6f + .4f * MathF.Sin( Time.Now * 12 ));
		var mul = new Color( l * (1 + pulse * .5f), l * (1 - pulse * .75f), l * (1 - pulse * .75f) );
		if ( Phase == Phase.Night ) mul = new Color( l * .75f, l * .95f, l * 1.25f );
		foreach ( var (s, c) in lights ) if ( s.IsValid() ) s.LightColor = new Color( c.r * mul.r, c.g * mul.g, c.b * mul.b, 1 );
		foreach ( var (s, c) in tubes ) if ( s.IsValid() ) s.SetTint( new Color( c.r * mul.r, c.g * mul.g, c.b * mul.b, 1 ) );

		var a = Phase == Phase.Day ? DayAngles : NightAngles;
		Player.Avoid = Customer.State is CustomerVisual.Move.Entering or CustomerVisual.Move.Leaving or CustomerVisual.Move.Standing ? Customer.Sprite.WorldPosition.WithZ( 0 ) : null;
		Player.MoveTarget( "coworker", Coworker.State is CoworkerActor.Step.Teaching or CoworkerActor.Step.Inside ? Coworker.Position + Vector3.Up * 16 : new Vector3( 0, 0, -9999 ) );
		Player.Tick( Playing && !(BookOpen && Player.AtCounter), a, Phase == Phase.Day ? 70 : 52, Run is { Wounded: true } ? MathF.Sin( Time.Now * .8f ) * 1.2f : 0 );
		if ( City.IsValid() ) City.SetLit( Run is null ? 1 : 1.12f - Run.Threat / 85f );

		var want = Phase == Phase.Day ? "hum" : "night";
		if ( ambience is null || ambience.IsStopped || ambienceName != want ) { ambience?.Stop( 1 ); ambience = Sfx.Play( want, .5f ); ambienceName = want; }
	}
}
