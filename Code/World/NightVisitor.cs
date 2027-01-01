/// <summary>
/// Der Doppelgänger vor der Glastür. Klopft, redet, versucht die Tür. Ob sie hält, entscheidet Run.ResolveVisit.
/// </summary>
[Title( "Night Visitor" ), Category( "Laden" ), Icon( "person_off" )]
public sealed class NightVisitor : Component
{
	public enum Step { None, Knocking, Talking, Choosing, Trying, Outcome, Inside }
	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	/// <summary>Licht vor der Tür: Lampe des Wachmanns oder Blaulicht der Agentur.</summary>
	[Property] public PointLight Alarm { get; set; }
	[Property] public Vector3 Place { get; set; } = new( 205, 88, 40.5f );

	public Step State { get; private set; }
	public List<DoubleTopic> Topics { get; private set; } = new();
	public int TopicsLeft { get; private set; }
	public bool Active_ => State != Step.None;
	public Vector3 Position => pos + Flee * retreat;
	/// <summary>Der bezahlte Schutz hat ihn verjagt.</summary>
	public bool Repelled => outcome == VisitOutcome.Held && !shotHim && level >= 2;
	Vector3 Flee => level >= 2 && !shotHim ? new Vector3( 46, 210, 0 ) : new Vector3( 90, 70, 0 );

	ShopGame G => ShopGame.Current;
	Run R => G.Run;
	readonly Queue<string> lines = new(); TimeSince since, knock; VisitOutcome outcome; bool closing; float retreat; Vector3 pos;
	SoundHandle breath; Monster him;
	/// <summary>Sein Bild im Gespräch: dieselbe Gestalt, flach wie alle anderen.</summary>
	public string Portrait => State is Step.Talking or Step.Choosing or Step.Outcome && retreat <= 0 ? $"textures/people/double{R.DoubleStage}_base.png" : "";

	public void Begin()
	{
		him ??= MonsterCast.Make( "Er", 1 ); him.Use( R.DoubleStage ); him.Enabled = false; Topics = R.Script.Topics.ToList(); TopicsLeft = Run.MaxTopics;
		lines.Clear(); closing = stood = false; shotHim = caught = false; level = 0; outcome = VisitOutcome.Mock; retreat = 0; pos = Place; Go( Step.Knocking ); knock = 100; Alarm.Enabled = false; Door.SetOpen( false );
	}
	public void End() { State = Step.None; Sprite.Enabled = false; if ( him.IsValid() ) him.Enabled = false; if ( Alarm.IsValid() ) Alarm.Enabled = false; breath?.Stop( 1 ); breath = null; if ( Door.IsValid() ) { Door.Shake = 0; Door.SetOpen( false ); } }
	void Go( Step s ) { State = s; since = 0; }

	/// <summary>An die Tür getreten: Er fängt an zu reden.</summary>
	public void Face()
	{
		if ( State != Step.Knocking ) return;
		foreach ( var l in R.DoubleOpening() ) lines.Enqueue( l );
		breath = Sfx.Play( "breath", .5f ); Go( Step.Talking ); Next();
	}

	/// <summary>Nächster Satz.</summary>
	public void Next()
	{
		if ( State == Step.Outcome ) { if ( since > 1.2f ) Finish(); return; }
		if ( State != Step.Talking ) return;
		if ( lines.Count > 0 ) { G.Say( R.DoubleStage < 3 ? "???" : "Sie", lines.Dequeue() ); return; }
		if ( closing ) { Try(); return; }
		if ( TopicsLeft <= 0 || Topics.Count == 0 ) { Close(); return; }
		G.Say( "", "", "Er wartet. Sein Atem beschlägt das Glas nicht." ); Go( Step.Choosing );
	}

	/// <summary>Er ist drin, und in der Schublade liegt eine Pistole.</summary>
	public bool CanShoot => State == Step.Inside && R.Bullets > 0 && (float)since is > .5f and < 2.8f;
	public void Shoot()
	{
		if ( !CanShoot || !R.ShootHim() ) return;
		outcome = VisitOutcome.Held; shotHim = true; Sfx.Play( "shot", 1 ); G.Flicker( .3f ); Door.SetOpen( false ); pos = Place;
		G.Say( "", "", $"Der Knall ist lauter als der Laden. Er sieht das Loch in seinem Kittel an, dann das Loch in Ihrem Blick. 'Das', sagt er, 'habe ich auch von dir.' Patronen übrig: {R.Bullets}." ); Go( Step.Outcome );
	}
	bool shotHim;

	public void Choose( int i )
	{
		if ( State != Step.Choosing || i < 0 || i >= Topics.Count ) return;
		var t = Topics[i]; Topics.RemoveAt( i ); TopicsLeft--; foreach ( var l in R.AskDouble( t ) ) lines.Enqueue( l );
		Go( Step.Talking ); Next();
	}

	/// <summary>Nichts mehr sagen. Er kommt trotzdem.</summary>
	public void Silence() { if ( State == Step.Choosing ) Close(); }

	void Close() { closing = true; lines.Enqueue( R.Script.Closing ); Go( Step.Talking ); Next(); }

	void Try()
	{
		var tier = Math.Max( 0, Array.IndexOf( Run.Protection, R.Tonight ) ); outcome = R.ResolveVisit();
		if ( R.Ending == Ending.Captured ) { level = 3; G.Say( "", "", DoubleTalk.Captured ); Sfx.Play( "siren", .7f ); Sfx.Play( "alarm", .3f ); Alarm.Enabled = true; caught = true; Go( Step.Outcome ); return; }
		Go( Step.Trying );
		G.Say( "", "", "Die Klinke bewegt sich." ); Sfx.Play( "rattle", outcome == VisitOutcome.Mock ? .3f : .9f ); level = tier;
	}
	int level; bool caught, stood;

	void Reveal()
	{
		if ( outcome is VisitOutcome.Breach or VisitOutcome.Fatal )
		{
			G.Say( "", "", DoubleTalk.Breach[level] ); Door.Shake = 0; Door.SetOpen( true ); Sfx.Play( "stinger", .9f ); Go( Step.Inside ); return;
		}
		if ( R.StoodTonight ) { G.Say( "", "", Street.Stands ); Sfx.Play( "murmur", .5f, .7f ); stood = true; }
		else if ( outcome == VisitOutcome.Mock ) G.Say( "???", DoubleTalk.IntroMock[level] );
		else
		{
			G.Say( "", "", DoubleTalk.Held[level] );
			if ( level == 3 ) Sfx.Play( "siren", .7f ); if ( level == 2 ) Sfx.Play( "knock", .8f );
			Alarm.Enabled = level >= 2;
		}
		Go( Step.Outcome );
	}

	void Finish()
	{
		var text = stood ? Street.StandsSleep : caught ? DoubleTalk.CapturedSleep : outcome switch
		{
			VisitOutcome.Mock => "Als Sie wieder hinsehen, ist die Straße leer. An der Scheibe ist ein Handabdruck. Er hat Ihre Größe.",
			VisitOutcome.Held => R.Ending == Ending.Survived ? "Es wird hell. Irgendwo pfeift ein Zug. Es ist kein Mensch, der so pfeift, es ist wirklich ein Zug." : shotHim ? "Kein Blut auf den Fliesen. Nur eine Hülse, und die ist warm wie eine Hand." : "Die Straße ist leer. Sie schlafen nicht mehr ein.",
			VisitOutcome.Breach => DoubleTalk.Wound,
			_ => DoubleTalk.Death,
		};
		End(); G.EndVisit( text );
	}

	protected override void OnUpdate()
	{
		if ( State == Step.None || !Sprite.IsValid() || G?.Run is null ) { if ( Sprite.IsValid() ) Sprite.Enabled = false; if ( him.IsValid() ) him.Enabled = false; return; }
		var stage = R.DoubleStage; var t = Time.Now;
		switch ( State )
		{
			case Step.Knocking:
				if ( knock > 6 ) { knock = 0; Sfx.Play( "glassknock", .8f, .85f ); }
				break;
			// Reden und Ausgang laufen nie von selbst weiter: Seine Sätze soll man zu Ende lesen können.
			case Step.Trying: Door.Shake = outcome == VisitOutcome.Mock ? .15f : 1; if ( since > 2.6f ) { Door.Shake = 0; Reveal(); } break;
			case Step.Outcome:
				if ( outcome == VisitOutcome.Held && !caught ) retreat = MathX.Clamp( (since - (level >= 2 && !shotHim ? 1.7f : 0)) * .5f, 0, 1 );
				break;
			case Step.Inside:
				var cam = G.Camera.WorldPosition; var k = MathX.Clamp( (since - 1.1f) / 1.5f, 0, 1 );
				var front = cam + (Place - cam).WithZ( 0 ).Normal * 27; pos = Vector3.Lerp( Place, front.WithZ( cam.z - 20 ), k * k );
				if ( since > 3.2f ) Finish();
				if ( State == Step.None ) return;
				break;
		}
		// er steht zu still, dann zuckt er; je ähnlicher, desto schlimmer
		var twitch = MathF.Sin( t * 1.7f ) * MathF.Sin( t * .31f ) > .92f ? 1 : 0;
		var p = Position.WithZ( 0 ); var eye = G.Camera.WorldPosition; Sprite.Enabled = false; if ( !him.IsValid() ) return;
		him.Stance = State switch { Step.Knocking => stage == 1 ? Stance.Crouch : Stance.Knock, Step.Trying => Stance.Reach, Step.Inside => Stance.Reach, Step.Outcome when outcome == VisitOutcome.Mock => Stance.Wave, Step.Outcome when retreat > 0 => Stance.Walk, _ => Stance.Stand };
		him.Ease = State == Step.Inside ? 14 : 4; him.Nervous = State is Step.Trying or Step.Inside ? 3 : 1 + (twitch > 0 ? 2 : 0); him.Face( p, eye ); if ( retreat > 0 ) { him.Place( p, Rotation.LookAt( Flee ).Yaw() ); him.Watch = null; }
		var l = (State == Step.Knocking ? .8f : 1f) * (1 - retreat * .8f); him.Tint = new Color( l, l, l ); him.Enabled = retreat < 1;
		if ( Alarm.Enabled ) Alarm.LightColor = level == 3 ? (MathF.Sin( t * 11 ) > 0 ? new Color( .1f, .2f, 1 ) : new Color( 1, .05f, .05f )) * 5 : new Color( 1, .9f, .6f ) * (3 + MathF.Sin( t * 23 ));
	}
}
