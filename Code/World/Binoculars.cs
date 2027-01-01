/// <summary>
/// Das Fernglas am Fenster hinter der Kasse. Abends zeigt es zuerst, was der Tag angerichtet hat, ein Bild nach dem anderen,
/// mitten in der echten Stadt. Danach darf man selbst suchen. Und gefunden werden.
/// </summary>
[Title( "Binoculars" ), Category( "Laden" ), Icon( "visibility" )]
public sealed class Binoculars : Component
{
	[Property] public StreetView Street { get; set; }
	[Property] public Watcher Watcher { get; set; }
	[Property] public Vector3 Eye { get; set; } = new( -66, 0, 68 );
	/// <summary>Figur, die vor dem Haus steht, und die Tüte auf der Straße.</summary>
	[Property] public PngSprite Figure { get; set; }
	[Property] public PngSprite Second { get; set; }

	public enum Mode { Off, Slides, Free }
	public Mode State { get; private set; }
	public bool InUse => State != Mode.Off;
	/// <summary>Schwarz zwischen zwei Bildern, 0 bis 1.</summary>
	public float Dark { get; private set; }
	public string Text { get; private set; } = "";
	public string Thought { get; private set; } = "";
	public int Index { get; private set; } public int Count => sights.Count;
	List<Sight> sights = new(); int seenDay = -1; TimeSince since; Angles look; float zoom = 16; bool switched; SoundHandle breath; Vector3 aim; float fov = 20;
	ShopGame G => ShopGame.Current;

	public void Use()
	{
		if ( InUse ) { Stop(); return; }
		Text = Thought = ""; look = new( 6, 180, 0 ); zoom = 16; breath = Sfx.Play( "breath", .14f, .85f );
		if ( G.Phase == Phase.Night && seenDay != G.Run.Day ) { seenDay = G.Run.Day; sights = G.Run.Sights(); Index = -1; State = Mode.Slides; Dark = 1; Next(); } else { State = Mode.Free; Dark = 1; since = 0; }
	}
	public void Stop() { State = Mode.Off; Text = Thought = ""; Figure.Enabled = Second.Enabled = false; breath?.Stop( .6f ); breath = null; G.Player.EyeAt = null; G.Player.Zoom = false; if ( G.Run is not null ) G.Say( "", "" ); }
	/// <summary>Nächstes Bild. Nach dem letzten sieht man selbst.</summary>
	public void Next()
	{
		if ( State != Mode.Slides || !switched && Index >= 0 ) return; if ( Index >= 0 && !G.SpeechDone ) { G.FinishSpeech(); return; }
		if ( ++Index >= sights.Count ) { State = Mode.Free; since = 0; Dark = 1; Figure.Enabled = Second.Enabled = false; var a = Rotation.LookAt( aim - Eye ).Angles(); look = new( a.pitch, a.yaw, 0 ); zoom = fov; G.Say( "", "" ); Text = Thought = ""; return; }
		since = 0; switched = false; Text = Thought = ""; G.Say( "", "" ); Sfx.Play( "lock", .12f, 1.5f );
	}

	void Show( Sight s )
	{
		Figure.Enabled = Second.Enabled = false; fov = 15; var house = Street.Houses.FirstOrDefault( x => x.House == s.Target );
		if ( house.IsValid() )
		{
			var far = house.WorldPosition.z > 0; aim = house.WorldPosition + new Vector3( 0, 0, far ? 78 : 62 ); fov = far ? 12.5f : 15; var at = house.WorldPosition + new Vector3( far ? 30 : 52, 34, far ? 23 : 21 );
			if ( s.Figure.Length > 0 ) { Put( Figure, s.Figure, at, 46 ); if ( s.Figure.Contains( "agent" ) ) Put( Second, s.Figure, at + new Vector3( 6, -52, 0 ), 48 ); }
		}
		else if ( s.Target == "strasse" ) { var n = G.Run.Today.Count( x => x.Walker && x.Outcome == Outcome.Served ); aim = n > 0 ? new( -500, 130, -132 ) : new( -1000, -120, 40 ); fov = n > 0 ? 13 : 42; if ( n > 0 ) Put( Figure, "textures/home/vor_tuete.png", new( -500, 130, -138 ), 24 ); if ( n > 1 ) Put( Second, "textures/home/vor_tuete.png", new( -500, 104, -138 ), 24 ); }
		else if ( s.Target == "laterne" ) { aim = new( -330, 470, -118 ); fov = 11; Put( Figure, s.Figure, new( -330, 470, -126 ), 48 ); }
		else if ( s.Target == "er" ) { Watcher.Stand(); aim = Watcher.Spot + Vector3.Up * 46; fov = 12; }
		G.Say( "", s.Text ); Text = s.Text; Thought = "";
	}
	void Put( PngSprite p, string img, Vector3 at, float h ) { p.Image = img; p.Size = img.Contains( "people" ) ? new Vector2( h / 2, h ) : h; p.WorldPosition = at; p.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (at - Eye).WithZ( 0 ) ).Yaw() ); p.Tint = new Color( .52f, .54f, .56f ); p.Enabled = true; }

	protected override void OnUpdate()
	{
		if ( State == Mode.Off ) return; if ( G?.Run is null || G.Phase is not (Phase.Night or Phase.Day) || G.Player.AtCounter ) { Stop(); return; }
		float t = Time.Now; var shake = new Angles( MathF.Sin( t * 1.1f ) * .10f + MathF.Sin( t * 2.7f ) * .035f, MathF.Sin( t * .8f ) * .13f + MathF.Sin( t * 2.1f ) * .04f, MathF.Sin( t * .6f ) * .5f ) * (G.Run.Nerves <= 4 ? 2.4f : 1);
		if ( State == Mode.Slides )
		{
			if ( !switched ) { Dark = MathX.Clamp( Dark + Time.Delta * 3.2f, 0, 1 ); if ( Dark >= 1 && since > .45f ) { switched = true; since = 0; Show( sights[Index] ); G.Player.EyeSpeed = 99; } }
			else { Dark = MathX.Clamp( 1 - since * 1.1f, 0, 1 ); G.Player.EyeSpeed = 12; if ( Thought.Length == 0 && G.SpeechDone && since > 1.5f ) { Thought = sights[Index].Thought; Sfx.Play( "heart", .25f, .8f ); } }
			if ( Index < sights.Count ) G.Player.See( Eye, (Rotation.LookAt( aim - Eye ).Angles() + shake).ToRotation(), fov * (1 - MathF.Min( since, 14 ) * .008f) );
			return;
		}
		Dark = MathX.Clamp( 1 - since * 1.4f, 0, 1 ); var turn = Controls.Pad ? new Angles( Controls.Look.y, -Controls.Look.x, 0 ) * Time.Delta * 26 : Input.AnalogLook * GameSettings.Current.Look * (zoom / 78); var l = look + turn; var yaw = Rotation.Difference( Rotation.FromYaw( 180 ), Rotation.FromYaw( l.yaw ) ).Angles().yaw; look = new( MathX.Clamp( l.pitch, -12, 38 ), 180 + MathX.Clamp( yaw, -58, 58 ), 0 );
		zoom = MathX.Clamp( zoom - Input.MouseWheel.y * 1.5f - (Input.AnalogMove.x > .3f ? 1 : Input.AnalogMove.x < -.3f ? -1 : 0) * Time.Delta * 12, 6, 24 ); G.Player.EyeSpeed = 20; G.Player.See( Eye, (look + shake * .6f).ToRotation(), zoom );
		Text = Street.Describe( Street.Aimed( Eye, look.Forward, .9975f ) ); if ( since > 1 && Watcher.Find( Eye, look.Forward ) is { Length: > 0 } found ) { Thought = found; foundAt = 0; } if ( Thought.Length > 0 ) { Text = ""; if ( foundAt > 11 ) Thought = ""; }
	}
	TimeSince foundAt;
}

/// <summary>Er steht abends irgendwo in der Stadt und sieht herüber. Wer ihn entdeckt, hat ihn danach im Schlafzimmer.</summary>
[Title( "Watcher" ), Category( "Laden" ), Icon( "person_search" )]
public sealed class Watcher : Component
{
	[Property] public List<Vector3> Spots { get; set; } = new();
	[Property] public Vector3 Window { get; set; } = new( -72, 0, 64 );
	/// <summary>Im Schlafzimmer, zwischen Spind und Sessel.</summary>
	[Property] public Vector3 Corner { get; set; } = new( 92, -541, 120 );
	[Property] public PointLight BedLight { get; set; }
	public Vector3 Spot => Spots.Count == 0 ? default : Spots[(G.Run.Day * 3 + 1) % Spots.Count];
	/// <summary>Was man gerade im Schlafzimmer gesehen hat.</summary>
	public string Text => sinceSeen < 7 ? text : "";
	public bool InRoom { get; private set; }
	Monster him; string text = ""; TimeSince sinceSeen = 99, aimed = 0, waved = 99, turned = 0, inRoom = 0; bool gone, roomDone, planned; int day = -1; Color bed; ShopGame G => ShopGame.Current;

	protected override void OnStart() { him = MonsterCast.Make( "Er, der zusieht", 1 ); if ( BedLight.IsValid() ) bed = BedLight.LightColor; }
	/// <summary>Spätestens wenn das Fernglas ihn zeigt, steht er da.</summary>
	public void Stand() { if ( !gone ) Appear( Spot, Window, Stance.Peer ); }
	void Appear( Vector3 at, Vector3 eye, Stance s ) { him.Use( G.Run.DoubleStage ); him.Stance = s; him.Face( at, eye ); him.Tint = Color.White; him.Enabled = true; }

	/// <summary>Blickt man genau auf ihn, merkt er es.</summary>
	public string Find( Vector3 eye, Vector3 forward )
	{
		if ( gone || G.Run.Day < 2 || G.Phase != Phase.Night || !him.Enabled ) return ""; var dot = forward.Dot( (Spot + Vector3.Up * 44 - eye).Normal ); if ( dot < .9991f ) { aimed = 0; return ""; }
		if ( aimed < .9f ) return ""; gone = true; waved = 0; him.Stance = Stance.Wave; Sfx.Play( "stinger", .22f, .6f ); Controls.Rumble( .5f, 250 ); return G.Run.Spot();
	}

	protected override void OnUpdate()
	{
		if ( !him.IsValid() ) return; var r = G?.Run; if ( r is null || G.Phase != Phase.Night ) { if ( G?.Phase is not Phase.Walk ) him.Enabled = false; if ( InRoom ) { InRoom = false; BedLight.LightColor = bed; } return; }
		if ( day != r.Day ) { day = r.Day; gone = roomDone = false; planned = r.Day >= 3 && new Random( r.Day * 131 + r.Innocents * 7 ).NextDouble() < .3; }
		if ( G.Player.IsUpstairs ) { Room(); return; }
		InRoom = false; if ( gone ) { if ( waved > 3.2f ) him.Enabled = false; return; } if ( r.Day >= 2 ) Appear( Spot, Window, G.Glasses.InUse ? Stance.Peer : Stance.Stand );
	}

	/// <summary>Er stellt sich hinter einen. Dreht man sich um, ist er einen Augenblick lang da.</summary>
	void Room()
	{
		var r = G.Run; var p = G.Player; if ( !InRoom ) him.Enabled = false; if ( roomDone || !(r.SpottedToday || planned) || p.Feet.y > -512 ) return;
		var to = (Corner + Vector3.Up * 60 - G.Camera.WorldPosition).Normal; var dot = G.Camera.WorldRotation.Forward.Dot( to );
		if ( !InRoom ) { if ( dot > .25f || p.Feet.WithZ( 0 ).Distance( Corner.WithZ( 0 ) ) < 46 ) turned = 0; if ( turned < 2.2f ) return; InRoom = true; inRoom = 0; aimed = 0; Appear( Corner, G.Camera.WorldPosition, Stance.Stand ); him.Tint = new Color( .5f, .52f, .55f ); Sfx.Play( "breath", .22f, .7f ); return; }
		him.Face( Corner, G.Camera.WorldPosition ); if ( dot < .8f ) { aimed = 0; if ( inRoom > 25 ) { InRoom = false; him.Enabled = false; roomDone = true; } return; }
		if ( aimed > .05f && aimed < .2f ) Sfx.Play( "static", .12f ); BedLight.LightColor = bed * (Game.Random.Float() < .5f ? .15f : .8f); if ( aimed < .6f ) return;
		InRoom = false; roomDone = true; him.Enabled = false; BedLight.LightColor = bed; text = r.SeenInBedroom(); sinceSeen = 0; Sfx.Play( "stinger", .3f, .7f ); Controls.Rumble( .7f, 300 );
	}

	/// <summary>Auf der Straße umgedreht: Oben im eigenen Fenster steht er.</summary>
	public void AtWindow( bool on ) { if ( on ) { Appear( new( 58, -634, 124 ), new( 700, -1180, 64 ), Stance.Wave ); him.Use( Math.Max( 4, G.Run.DoubleStage ) ); BedLight.LightColor = bed * 5; } else { him.Enabled = false; BedLight.LightColor = bed; } }
}
