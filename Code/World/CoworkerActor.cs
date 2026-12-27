/// <summary>Larry in der Welt: erklärt, klopft morgens, hilft im Laden, und einmal steht er nachts im Schlafzimmer.</summary>
[Title( "Coworker" ), Category( "Laden" ), Icon( "badge" )]
public sealed class CoworkerActor : Component
{
	public enum Step { Away, Teaching, Outside, Choosing, Entering, Inside, Leaving, Dream, DreamEnd }
	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	[Property] public ShopDoor BedroomDoor { get; set; }
	/// <summary>Pistole, hängt im Albtraum vor der Kamera.</summary>
	[Property] public GameObject Gun { get; set; }
	[Property] public Vector3 OutsidePlace { get; set; } = new( 205, 88, 39.5f );
	[Property] public Vector3 InsidePlace { get; set; } = new( 160, 58, 39.5f );
	[Property] public Vector3 DreamStart { get; set; } = new( 92, -318, 39.5f );

	public Step State { get; private set; }
	public Vector3 Position { get; private set; }
	public bool Talking { get; private set; }
	/// <summary>Zu nah oder erschossen, der Traum ist gleich vorbei.</summary>
	public bool CanShoot => State == Step.Dream && since > 2;
	ShopGame G => ShopGame.Current; Run R => G.Run;
	TimeSince since, knock; int line; bool shot; float recoil; int bullets;

	void Go( Step s ) { State = s; since = 0; }
	void Face( string look ) => Sprite.Image = $"textures/people/larry_{look}.png";

	public void Away() { State = Step.Away; Talking = false; if ( Sprite.IsValid() ) Sprite.Enabled = false; if ( Gun.IsValid() ) Gun.Enabled = false; if ( BedroomDoor.IsValid() ) BedroomDoor.Automatic = true; }

	/// <summary>Morgens: am ersten Tag wartet er drinnen, sonst klopft er.</summary>
	public void Morning()
	{
		Away(); if ( !R.ColleagueHere ) return;
		Face( R.ColleagueLook ); line = 0; knock = 4;
		if ( R.Day == 1 ) { Position = new( 150, 128, 39.5f ); Go( Step.Teaching ); } else { Position = OutsidePlace; Go( Step.Outside ); }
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
	public void BeginDream() { Away(); Face( "dream0" ); Position = DreamStart; line = 0; shot = false; bullets = 6; recoil = 0; BedroomDoor.Automatic = false; BedroomDoor.SetOpen( false ); Go( Step.Dream ); }

	public void Shoot()
	{
		if ( !CanShoot || bullets <= 0 ) return;
		bullets--; recoil = 1; Sfx.Play( "shot", 1, Game.Random.Float( .96f, 1.04f ) ); G.Flicker( .2f );
		var cam = G.Camera; var to = Position - cam.WorldPosition; var fwd = cam.WorldRotation.Forward;
		// Treffer, wenn der Strahl die Karte trifft (etwa 18 breit, 70 hoch)
		var flat = to.WithZ( 0 ).Length; var side = (fwd.WithZ( 0 ).Normal * flat - to.WithZ( 0 )).Length; var height = cam.WorldPosition.z + fwd.z / MathF.Max( .05f, fwd.WithZ( 0 ).Length ) * flat;
		if ( side > 17 || height is < 2 or > 76 ) return;
		shot = true; Position += to.WithZ( 0 ).Normal * MathF.Max( 0, 74 - flat ); Face( "base" ); G.Say( "", "", Colleague.DreamShot ); Go( Step.DreamEnd );
	}

	protected override void OnUpdate()
	{
		if ( State == Step.Away || !Sprite.IsValid() || G?.Run is null ) { if ( Sprite.IsValid() ) Sprite.Enabled = false; if ( Gun.IsValid() ) Gun.Enabled = false; return; }
		float light = 1, roll = MathF.Sin( Time.Now * .8f ) * .6f, drop = 0; var p = Position;
		switch ( State )
		{
			case Step.Outside: light = .6f; if ( knock > 7 ) { knock = 0; Sfx.Play( "glassknock", .6f, 1.1f ); } break;
			case Step.Choosing: light = .75f; break;
			case Step.Entering:
				var k = MathX.Clamp( (since - .3f) / 2.4f, 0, 1 ); var from = Position; var mid = new Vector3( 172, 88, 39.5f );
				p = R.Day == 1 ? Vector3.Lerp( from, InsidePlace, k ) : k < .45f ? Vector3.Lerp( from, mid, k / .45f ) : Vector3.Lerp( mid, InsidePlace, (k - .45f) / .55f );
				p.z += MathF.Abs( MathF.Sin( since * 6 ) ) * 1.4f * (k < 1 ? 1 : 0); if ( k > .55f ) Door.SetOpen( false );
				if ( k >= 1 ) { Position = InsidePlace; Go( Step.Inside ); }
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
		if ( Gun.Enabled ) { var r = G.Camera.WorldRotation; Gun.WorldPosition = cam + r * new Vector3( 17 - recoil * 3, -5.5f, -5.2f + MathF.Sin( Time.Now * 1.6f ) * .12f ); Gun.WorldRotation = r * Rotation.From( -recoil * 24, 3, 0 ); }
	}

	void Dream()
	{
		var cam = G.Camera; var to = (Position - cam.WorldPosition).WithZ( 0 ); var watched = cam.WorldRotation.Forward.WithZ( 0 ).Normal.Dot( to.Normal ) > .72f;
		if ( since > 1.5f && line == 0 ) { line = 1; G.Say( Colleague.Name, Colleague.Dream[0] ); knock = 0; }
		if ( line is > 0 and < 5 && knock > 6.5f ) { knock = 0; G.Say( Colleague.Name, Colleague.Dream[line++] ); }
		if ( since < 3 ) return;
		// schleicht, solange man hinsieht; rückt vor, sobald man wegsieht
		Position -= to.Normal * Time.Delta * (watched ? 2.6f + since * .16f : 46); var d = to.Length;
		Face( d > 105 ? "dream0" : d > 78 ? "dream1" : d > 54 ? "dream2" : "dream3" );
		if ( d < 30 ) { G.Say( "", "", Colleague.DreamCaught ); Sfx.Play( "stinger", 1 ); Go( Step.DreamEnd ); }
	}
}
