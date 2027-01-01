/// <summary>Larry in der Welt: erklärt, klopft morgens, hilft im Laden, und einmal steht er nachts im Schlafzimmer.</summary>
[Title( "Coworker" ), Category( "Laden" ), Icon( "badge" )]
public sealed class CoworkerActor : Component
{
	public enum Step { Away, Teaching, Outside, Choosing, Entering, Inside, Leaving, Dream, DreamEnd, Stocking, Cold }
	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	[Property] public ShopDoor BedroomDoor { get; set; }
	[Property] public ShelfStock Shelf { get; set; }
	/// <summary>Pistole, hängt im Albtraum vor der Kamera.</summary>
	[Property] public GameObject Gun { get; set; }
	/// <summary>Lage vor der Kamera. Der Lauf des Modells steigt leicht an, das wird hier ausgeglichen.</summary>
	[Property] public Vector3 GunPlace { get; set; } = new( 16, -5.4f, -4.8f );
	[Property] public Angles GunTurn { get; set; } = new( 14, 6, 0 );
	[Property] public Vector3 OutsidePlace { get; set; } = new( 205, 88, 39.5f );
	[Property] public Vector3 InsidePlace { get; set; } = new( 137, 85, 39.5f );
	[Property] public Vector3 DreamStart { get; set; } = new( 92, -590, 159.5f );

	public Step State { get; private set; }
	public Vector3 Position { get; private set; }
	public bool Talking { get; private set; }
	/// <summary>Zu nah oder erschossen, der Traum ist gleich vorbei.</summary>
	public bool CanShoot => State == Step.Dream && since > 2;
	ShopGame G => ShopGame.Current; Run R => G.Run;
	TimeSince since, knock; int line; bool shot; float recoil; int bullets;

	void Go( Step s ) { State = s; since = 0; }
	void Face( string look ) => Sprite.Image = $"textures/people/{(State == Step.Inside && look != "true" ? "larrysit" : "larry")}_{look}.png";

	public void Away() { State = Step.Away; Talking = false; if ( Sprite.IsValid() ) Sprite.Enabled = false; if ( Gun.IsValid() ) Gun.Enabled = false; if ( BedroomDoor.IsValid() ) BedroomDoor.Automatic = true; }

	/// <summary>Morgens: am ersten Tag wartet er drinnen, sonst klopft er.</summary>
	public void Morning()
	{
		Away(); if ( !R.ColleagueHere ) return;
		Face( R.ColleagueLook ); line = 0; knock = 4;
		if ( R.LarryStays ) { R.DecideColleague( true, out _ ); Position = InsidePlace; Go( Step.Inside ); Face( R.ColleagueLook ); G.Say( Colleague.Name, R.ColleagueGreeting() ); return; }
		if ( R.Day == 1 ) { Position = new( 150, 128, 39.5f ); Go( Step.Teaching ); } else { Position = OutsidePlace; Go( Step.Outside ); }
	}

	/// <summary>Abends steht er noch unten, wenn man ihn draußen gelassen hat. Vom Schlafzimmer aus zu sehen.</summary>
	public void Cold() { Away(); Face( "base" ); Position = new( 96, -985, 39.5f ); Go( Step.Cold ); }

	PngSprite gap; bool placed; TimeSince idle; float wait = 4;
	/// <summary>Regal auffüllen, solange niemand den Weg kreuzt.</summary>
	void LookForWork()
	{
		if ( !Shelf.IsValid() || Shelf.NextGap is not { } g || idle < wait || G.Phase != Phase.Day || G.AgentHere || G.InAftermath || G.Trouble is not null ) return;
		if ( G.Customer.State is not (CustomerVisual.Move.Standing or CustomerVisual.Move.Away) ) return;
		gap = g; placed = false; Go( Step.Stocking ); Face( R.ColleagueLook );
	}

	/// <summary>Wartet er noch auf eine Entscheidung?</summary>
	public bool AtDoor => State is Step.Outside or Step.Choosing;

	public void Talk()
	{
		if ( State == Step.Teaching )
		{
			Talking = true; if ( line >= Colleague.Lesson.Length ) { Talking = false; G.Say( "", "" ); Go( Step.Entering ); return; }
			G.Say( Colleague.Name, Colleague.Lesson[line++] );
		}
		else if ( State == Step.Outside ) { G.Say( Colleague.Name, R.ColleagueGreeting() ); Go( Step.Choosing ); }
		else if ( State == Step.Inside && G.Walking ) G.Say( Colleague.Name, R.ColleagueSmallTalk() );
	}

	/// <summary>1..3 fragen, 4 hereinlassen, 5 draußen lassen.</summary>
	public void Choose( int i )
	{
		if ( State != Step.Choosing ) return;
		if ( i < Colleague.Tests.Length ) { var a = R.TestColleague( i ); if ( a is not null ) G.Say( Colleague.Name, a ); return; }
		var letIn = i == Colleague.Tests.Length; var text = R.DecideColleague( letIn, out var spoken );
		G.Say( spoken ? Colleague.Name : "", spoken ? text : "", spoken ? "" : text );
		if ( letIn ) { Door.SetOpen( true ); Sfx.Play( "doorbell", .5f ); Go( Step.Entering ); } else { if ( R.ColleagueUnmasked ) { Face( "true" ); Sfx.Play( "stinger", .4f ); } Go( Step.Leaving ); }
	}

	// ------------------------------------------------------------ Albtraum
	public void BeginDream() { Away(); Face( R.MercyDream ? "base" : "dream0" ); Position = DreamStart; line = 0; shot = false; bullets = 6; recoil = 0; BedroomDoor.Automatic = false; BedroomDoor.SetOpen( false ); Go( Step.Dream ); }

	public void Shoot()
	{
		if ( !CanShoot || bullets <= 0 ) return;
		bullets--; recoil = 1; Sfx.Play( "shot", 1, Game.Random.Float( .96f, 1.04f ) ); G.Flicker( .2f );
		var cam = G.Camera; var to = Position - cam.WorldPosition; var fwd = cam.WorldRotation.Forward;
		// Treffer, wenn der Strahl die Karte trifft (etwa 18 breit, 70 hoch)
		var flat = to.WithZ( 0 ).Length; var side = (fwd.WithZ( 0 ).Normal * flat - to.WithZ( 0 )).Length; var height = cam.WorldPosition.z - ShopPlayer.Upstairs + fwd.z / MathF.Max( .05f, fwd.WithZ( 0 ).Length ) * flat;
		if ( side > 17 || height is < 2 or > 76 ) return;
		shot = true; Position += to.WithZ( 0 ).Normal * MathF.Max( 0, 74 - flat ); Face( "base" ); G.Say( "", "", R.MercyDream ? Colleague.MercyShot : Colleague.DreamShot ); Go( Step.DreamEnd );
	}

	protected override void OnUpdate()
	{
		if ( State == Step.Away || !Sprite.IsValid() || G?.Run is null ) { if ( Sprite.IsValid() ) Sprite.Enabled = false; if ( Gun.IsValid() ) { Gun.Enabled = G?.Run is not null && G.Phase == Phase.Visit && G.Visitor.CanShoot; if ( Gun.Enabled ) Hold(); } return; }
		float light = 1, roll = MathF.Sin( Time.Now * .8f ) * .6f, drop = 0; var p = Position;
		switch ( State )
		{
			case Step.Outside: light = .6f; if ( knock > 7 ) { knock = 0; Sfx.Play( "glassknock", .6f, 1.1f ); } break;
			case Step.Choosing: light = .75f; break;
			case Step.Entering:
				var k = MathX.Clamp( (since - .3f) / 2.4f, 0, 1 ); var from = Position; var mid = new Vector3( 172, 88, 39.5f );
				p = R.Day == 1 ? Vector3.Lerp( from, InsidePlace, k ) : k < .45f ? Vector3.Lerp( from, mid, k / .45f ) : Vector3.Lerp( mid, InsidePlace, (k - .45f) / .55f );
				p.z += MathF.Abs( MathF.Sin( since * 6 ) ) * 1.4f * (k < 1 ? 1 : 0); if ( k > .96f ) Door.SetOpen( false );
				if ( k >= 1 ) { Position = InsidePlace; Go( Step.Inside ); Face( R.ColleagueLook ); }
				break;
			case Step.Inside: LookForWork(); break;
			case Step.Cold: light = .42f; if ( G.Phase != Phase.Night ) { Away(); return; } break;
			case Step.Stocking:
				if ( !gap.IsValid() ) { gap = null; Go( Step.Inside ); Face( R.ColleagueLook ); break; }
				var front = new Vector3( 196, gap.WorldPosition.y, 39.5f ); var way = InsidePlace.Distance( front ) / 85; var walk = since < way ? since / way : since < way + 1.1f ? 1 : 1 - (since - way - 1.1f) / way;
				if ( !placed && since > way + .7f ) { placed = true; Shelf.Fill( gap, R.StocksWrong ); Sfx.Play( "paper", .35f, .8f ); }
				p = Vector3.Lerp( InsidePlace, front, MathX.Clamp( walk, 0, 1 ) ); if ( since < way || since > way + 1.1f ) p.z += MathF.Abs( MathF.Sin( since * 6 ) ) * 1.3f;
				if ( since > way * 2 + 1.1f ) { gap = null; idle = 0; wait = Game.Random.Float( 3, 7 ); p = InsidePlace; Go( Step.Inside ); Face( R.ColleagueLook ); }
				break;
			case Step.Leaving: var q = since / 3f; p = Position + new Vector3( q * 50, q * 190, 0 ); light = .6f * (1 - q * .6f); if ( q >= 1 ) { Away(); return; } break;
			case Step.Dream: Dream(); if ( State == Step.Away ) return; p = Position; light = .34f; roll = MathF.Sin( Time.Now * .5f ) * 4; break;
			case Step.DreamEnd:
				if ( shot ) { drop = MathX.Clamp( since * 1.4f, 0, 1 ); drop *= drop; light = .5f; roll = 84 * drop; }
				if ( since > (shot ? 5f : 2.2f) ) { var s = shot; Away(); G.EndDream( s ); return; }
				break;
		}
		var cam = G.Camera.WorldPosition; var yaw = Rotation.LookAt( (p - cam).WithZ( 0 ) ).Yaw();
		Sprite.GameObject.WorldPosition = p - Vector3.Up * 32 * drop; Sprite.GameObject.WorldRotation = Rotation.FromYaw( yaw ) * Rotation.FromRoll( roll );
		Sprite.Tint = new Color( light, light, light ); Sprite.Enabled = true;
		// Waffe vor der Kamera
		Gun.Enabled = State is Step.Dream or Step.DreamEnd && since > 0 && (State == Step.DreamEnd || CanShoot); recoil = MathX.Lerp( recoil, 0, Time.Delta * 9 );
		if ( Gun.Enabled ) Hold();
	}

	/// <summary>Die Pistole liegt in der Hand und zeigt dorthin, wo man hinsieht.</summary>
	void Hold()
	{
		{ var cam = G.Camera.WorldPosition; var r = G.Camera.WorldRotation; Gun.WorldPosition = cam + r * new Vector3( GunPlace.x - recoil * 3, GunPlace.y, GunPlace.z + MathF.Sin( Time.Now * 1.6f ) * .12f ); Gun.WorldRotation = r * (GunTurn + new Angles( -recoil * 24, 0, 0 )).ToRotation(); }
	}

	string[] Lines => R.MercyDream ? Colleague.MercyDream : Colleague.Dream;
	void Dream()
	{
		var cam = G.Camera; var to = (Position - cam.WorldPosition).WithZ( 0 ); var watched = cam.WorldRotation.Forward.WithZ( 0 ).Normal.Dot( to.Normal ) > .72f;
		if ( since > 1.5f && line == 0 ) { line = 1; G.Say( Colleague.Name, Lines[0] ); knock = 0; }
		if ( line is > 0 and < 5 && knock > 6.5f ) { knock = 0; G.Say( Colleague.Name, Lines[line++] ); }
		if ( since < 3 ) return;
		// schleicht, solange man hinsieht; rückt vor, sobald man wegsieht
		Position -= to.Normal * Time.Delta * (watched ? 2.6f + since * .16f : 46); var d = to.Length;
		if ( R.MercyDream ) Face( "base" ); else Face( d > 105 ? "dream0" : d > 78 ? "dream1" : d > 54 ? "dream2" : "dream3" );
		if ( d < 30 ) { G.Say( "", "", R.MercyDream ? Colleague.MercyCaught : Colleague.DreamCaught ); if ( !R.MercyDream ) Sfx.Play( "stinger", 1 ); Go( Step.DreamEnd ); }
	}
}
