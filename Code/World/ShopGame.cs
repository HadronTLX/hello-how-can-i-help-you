public enum Phase { Title, Day, Night, Sleeping, Ending }

/// <summary>Zustandsmaschine des Spiels. Verbindet Regeln (Run), Welt und UI.</summary>
[Title( "Shop Game" ), Category( "Laden" )]
public sealed class ShopGame : Component
{
	public static ShopGame Current { get; private set; }

	[Property] public CustomerVisual Customer { get; set; }
	[Property] public CameraComponent Camera { get; set; }
	[Property] public ShopPlayer Player { get; set; }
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
	public bool Playing => Phase is Phase.Day or Phase.Night;
	public bool BookOpen { get; set; }
	public bool WatchingTv => Walking && Player.Aim == "tv";

	enum Step { Preparing, None, Approaching, AtDoor, Arriving, Talking, Going, Closing }
	Step step; TimeSince stepTime, phaseTime, lineTime, tvTime, knockTime; TimeUntil flicker, bannerUntil;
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
		Run = new Run( seed ?? Game.Random.Int( 1, 1000000 ) ); Visit = null; ClearItems(); Customer.Hide(); BookOpen = false; Player.SitDown(); BeginNight();
	}

	public void Ask( CartItem item )
	{
		if ( !CanAct || item.Asked || !Run.CanAsk( Visit ) ) return;
		Run.Ask( Visit, item ); talk = null; Say( Visit.Person.Name, item.Answer ); Sfx.Play( "paper", .6f );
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
		talk = null; ClearItems(); SetStep( Step.Going );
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
		else if ( Run.Day > 0 ) Sfx.Play( "knock", .7f );
	}

	public void BackToTitle() { Run = null; BookOpen = false; Player.SitDown(); Visit = null; Customer.Hide(); SetPhase( Phase.Title ); }

	// ------------------------------------------------------------ Ablauf
	/// <summary>Tür benutzen: morgens aufschließen, sonst den wartenden Kunden hereinlassen. Geht auch per Türöffner an der Kasse.</summary>
	public void UseDoor()
	{
		if ( ShopClosed ) { Sfx.Play( "lock", .8f ); Say( "", "", "Aufgeschlossen. Die Schicht beginnt." ); SetStep( Step.None ); return; }
		if ( !SomeoneWaits ) return;
		Customer.Enter(); Sfx.Play( "doorbell", .5f ); Say( "", "" ); SetStep( Step.Arriving );
	}

	/// <summary>Was E gerade tun würde; leer = nichts.</summary>
	public string Prompt => !Walking || !Playing ? "" : Player.Aim switch
	{
		"door" => ShopClosed ? "Tür aufschließen und Schicht beginnen" : SomeoneWaits ? "Hereinlassen" : "",
		"tv" => Player.Zoom ? "Wegsehen" : "Genauer hinsehen",
		"window" => Player.Zoom ? "Wegsehen" : "Über die Stadt schauen",
		"counter" => "An die Kasse",
		"bed" when Phase == Phase.Night => CanSleep ? "Schlafen" : !NewsDone ? "Noch nicht müde. Die Nachrichten laufen noch." : "Erst an der Kasse über den Schutz entscheiden",
		_ => "",
	};

	/// <summary>Kleiner Text zu dem, was man gerade ansieht.</summary>
	public string Sight => !Walking || !Playing ? "" : Player.Aim switch
	{
		"door" => SomeoneWaits ? $"{Visit.Person.Name} wartet vor der Tür. {Visit.DoorNote}" : "Die Straße ist leer. Eine Laterne brennt.",
		"window" => Run.Threat switch { < 25 => "Die Stadt leuchtet. Überall ist jemand zu Hause.", < 50 => "Einige Fenster bleiben heute dunkel.", < 75 => "Ganze Häuser sind schwarz. Niemand macht mehr Licht.", _ => "Kaum noch ein Fenster brennt. In einem winkt jemand." },
		_ => "",
	};

	public string Goal => Phase switch
	{
		Phase.Day when ShopClosed => "Schließen Sie die Glastür auf, um die Schicht zu beginnen.",
		Phase.Day when SomeoneWaits => "Jemand wartet vor der Tür.",
		Phase.Day when CanAct && Walking => "An der Theke wartet Kundschaft.",
		Phase.Night when !NewsDone => $"Im Fernsehen laufen die Nachrichten ({NewsIndex + 1}/{News.Count}). Zusehen ist freiwillig.",
		Phase.Night when CanSleep => "Legen Sie sich schlafen.",
		Phase.Night => "Entscheiden Sie an der Kasse über den Schutz.",
		_ => "",
	};

	public void Interact()
	{
		if ( !Walking || !Playing ) return;
		switch ( Player.Aim )
		{
			case "door": UseDoor(); break;
			case "tv" or "window": Player.Zoom = !Player.Zoom; break;
			case "counter": Player.SitDown(); break;
			case "bed": GoToSleep(); break;
		}
	}

	void Say( string who, string text, string note = "" ) { Speaker = who; Speech = text; Narration = note ?? ""; typed = 0; lastBlip = 0; }

	void BeginNight()
	{
		SetPhase( Phase.Night ); News = Run.BuildNews(); NewsIndex = 0; NewsDone = false; ChosenSecurity = null; Speech = ""; Narration = ""; CanAct = false; ShowNews();
	}
	void ShowNews() { Tv = News[NewsIndex]; lineTime = 0; Sfx.Play( "static", .5f ); }

	void BeginDay()
	{
		Run.StartDay(); index = 0; SetPhase( Phase.Day ); Banner = $"TAG {Run.Day}"; bannerUntil = 3; Speech = ""; Narration = ""; Speaker = ""; Visit = null; SetStep( Step.Preparing );
		Player.SitDown(); Player.StandUp( new Vector3( 84, 136, 0 ), new Angles( 4, -25, 0 ) );
	}

	protected override void OnUpdate()
	{
		if ( bannerUntil ) Banner = "";
		TypeSpeech();
		switch ( Phase )
		{
			case Phase.Day: UpdateDay(); UpdateDayTv(); break;
			case Phase.Night: if ( !NewsDone && lineTime > 3.5f + Tv.Text.Length * .055f ) NextNews(); break;
			case Phase.Sleeping:
				if ( phaseTime > (Run.Day == 0 ? 3.5f : 6f) ) { if ( Run.Ending != Ending.None ) SetPhase( Phase.Ending ); else BeginDay(); }
				break;
			case Phase.Title or Phase.Ending: if ( tvTime > .12f ) { tvTime = 0; Tv = new( $"static{tvSlot++ % 3}", "", "" ); } break;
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
				Say( "", "", "Jemand steht vor der Glastür." ); knockTime = 100; SetStep( Step.AtDoor );
				break;
			case Step.AtDoor when knockTime > 9: knockTime = 0; Sfx.Play( "glassknock", .6f, Game.Random.Float( .95f, 1.05f ) ); break;
			case Step.Arriving when stepTime > CustomerVisual.EnterTime + .1f:
				SpawnItems(); Say( Visit.Person.Name, Visit.Line, Visit.Note ); CanAct = true; SetStep( Step.Talking );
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
			0 or 2 => new( "ad_" + p.AdProduct, "WERBUNG", p.AdText ),
			1 => new( "news", Catalog.Info( p.NewSign ).Title.ToUpperInvariant(), "" ),
			_ => new( "news", "VORRAT: " + Catalog.Get( p.PanicProduct ).Name.ToUpperInvariant(), "" ),
		};
	}

	void TypeSpeech()
	{
		if ( typed >= Speech.Length ) return;
		typed += Time.Delta * 38;
		if ( (int)typed / 3 > lastBlip ) { lastBlip = (int)typed / 3; Sfx.Play( Visit is { Walker: true } && Run.Day < 3 ? "blip_wrong" : "blip", .35f, Game.Random.Float( .9f, 1.1f ) ); }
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
		if ( !Playing ) return;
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
		var target = Phase == Phase.Day ? 1f : Phase == Phase.Night ? .22f : .12f;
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
		Player.Tick( Playing && !(BookOpen && Player.AtCounter), a, Phase == Phase.Day ? 70 : 52, Run is { Wounded: true } ? MathF.Sin( Time.Now * .8f ) * 1.2f : 0 );
		if ( City.IsValid() ) City.SetLit( Run is null ? 1 : 1.12f - Run.Threat / 85f );

		var want = Phase == Phase.Day ? "hum" : "night";
		if ( ambience is null || ambience.IsStopped || ambienceName != want ) { ambience?.Stop( 1 ); ambience = Sfx.Play( want, .5f ); ambienceName = want; }
	}
}
