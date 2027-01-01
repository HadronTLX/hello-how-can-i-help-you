/// <summary>
/// Der Kassierer. Läuft in Ich-Perspektive durch den Laden oder steht an der Kasse
/// (feste Kamera, freie Maus). WASD = aufstehen, E auf die Kasse = zurück.
/// </summary>
[Title( "Shop Player" ), Category( "Laden" ), Icon( "directions_walk" )]
public sealed class ShopPlayer : Component
{
	public sealed record Target( string Id, Vector3 Position, float Range, float Cone );

	[Property] public CameraComponent Camera { get; set; }
	[Property] public Vector3 CounterEye { get; set; } = new( 0, 0, 62 );
	[Property] public float Speed { get; set; } = 105;
	[Property] public float Radius { get; set; } = 13;
	[Property] public Vector3 RoomMin { get; set; } = new( -70, -644, 0 );
	[Property] public Vector3 RoomMax { get; set; } = new( 236, 206, 0 );

	public bool AtCounter { get; private set; } = true;
	public Vector3 Feet { get; private set; }
	public Angles Look { get; set; }
	/// <summary>Was gerade in der Bildmitte und nah genug ist.</summary>
	public string Aim { get; private set; } = "";
	/// <summary>Näher hinsehen (Fernseher, Fenster, Türglas).</summary>
	public bool Zoom { get; set; }
	/// <summary>Beim Untersuchen beugt man sich über die Theke.</summary>
	public float Lean { get; set; }
	/// <summary>Gehtempo, 1 = normal. Nachts auf der Treppe geht man langsam.</summary>
	public float Slow { get; set; } = 1;
	/// <summary>1 = liegt auf dem Boden (aufwachen), 0 = steht.</summary>
	public float Lying { get; set; }
	Vector2 drift;
	/// <summary>Maus als Abstand zur Bildmitte, je -1 bis 1.</summary>
	public static Vector2 MouseOffset() => Controls.Pad ? Controls.Look : Screen.Width < 1 ? default : new Vector2( MathX.Clamp( Mouse.Position.x / Screen.Width * 2 - 1, -1, 1 ), MathX.Clamp( Mouse.Position.y / Screen.Height * 2 - 1, -1, 1 ) );
	/// <summary>Geht man gerade die langen Treppen der Nacht hinunter?</summary>
	public bool Endless { get; set; }
	/// <summary>Langsames Schwanken von außen: Winkel, Versatz, Blickweite.</summary>
	public Angles Wobble { get; set; }
	public Vector3 WobbleOffset { get; set; }
	public float WobbleFov { get; set; }
	public bool Moving => velocity.Length > 8;
	/// <summary>Unbemerkt auf die langen Treppen wechseln: gleiche Stelle, nur tiefer.</summary>
	public void EnterEndless() { var before = Feet; Endless = true; Feet = Resolve( Feet ); Camera.WorldPosition += Feet - before; }

	/// <summary>Fläche draußen, auf der man gerade läuft, oder nichts.</summary>
	public (Vector2 Min, Vector2 Max)? Outside { get; set; }
	/// <summary>Fremder Blick: Fernglas, Bett. Solange das gesetzt ist, läuft und zielt man nicht.</summary>
	public Vector3? EyeAt { get; set; }
	public float EyeSpeed { get; set; } = 8; Rotation eyeTurn; float eyeFov;
	public void See( Vector3 at, Rotation turn, float fov ) { EyeAt = at; eyeTurn = turn; eyeFov = fov; }

	/// <summary>Dinge, mit denen man etwas tun kann. Türmitte, Bildschirm, Kasse, Fenster, Matratze.</summary>
	public List<Target> Targets { get; } = new()
	{
		new( "door", new( 184, 88, 52 ), 125, .90f ),
		new( "tv", new( 120, -45, 71 ), 330, .965f ),
		new( "counter", new( 55, -20, 46 ), 100, .80f ),
		new( "window", new( -72, 0, 64 ), 170, .72f ),
		new( "coworker", new( 0, 0, -9999 ), 110, .86f ),
		new( "bed", new( -36, -616, 146 ), 100, .80f ),
		new( "bedwindow", new( 62, -642, 184 ), 130, .72f ),
		new( "mirror", new( 197, -436, 182 ), 95, .84f ),
		new( "toilet", new( 184, -466, 140 ), 70, .88f ),
		new( "laptop", new( 84, -478, 156 ), 80, .84f ),
		new( "stove", new( -58, -440, 156 ), 85, .84f ),
		new( "film", new( 98, -612, 158 ), 150, .90f ),
		new( "pflanze", new( 40, -640, 164 ), 75, .93f ),
		new( "puzzle", new( 109, -548, 160 ), 95, .92f ),
		new( "radio", new( -60, -466, 160 ), 80, .93f ),
		new( "cat", new( 0, 0, -9999 ), 125, .86f ),
		new( "wanne", new( 150, -404, 138 ), 88, .86f ),
		new( "brief", new( -52, -520, 152 ), 78, .86f ),
		new( "fund", new( 0, 0, -9999 ), 105, .90f ),
		new( "karton", new( 36, -632, 130 ), 80, .92f ),
	};

	/// <summary>Kundschaft im Laden: schiebt einen sanft zur Seite, statt durch einen hindurchzulaufen.</summary>
	public Vector3? Avoid { get; set; }

	/// <summary>Bewegliches Ziel verschieben (Larry).</summary>
	public void MoveTarget( string id, Vector3 pos ) { var i = Targets.FindIndex( x => x.Id == id ); if ( i >= 0 ) Targets[i] = Targets[i] with { Position = pos }; }

	/// <summary>Höhe der Wohnung über dem Laden.</summary>
	public const float Upstairs = 120;
	const float StairStart = -226, StairEnd = -386;
	/// <summary>Bodenhöhe: Laden unten, dann die Treppe, dann die Wohnung.</summary>
	public static float Ground( Vector3 p ) => MathX.Clamp( (StairStart - p.y) / (StairStart - StairEnd), 0, 1 ) * Upstairs;
	public bool IsUpstairs => Feet.y < StairEnd + 10 && Outside is null;

	List<Blocker> blockers = new(); List<ShopDoor> doors = new(); float bob, stepAt; Vector3 velocity;
	protected override void OnStart() { blockers = Scene.GetAllComponents<Blocker>().ToList(); doors = Scene.GetAllComponents<ShopDoor>().Where( x => x.WorldPosition.z > -100 ).ToList(); }

	public void SitDown() { AtCounter = true; EyeAt = null; Outside = null; Endless = false; Zoom = false; Aim = ""; }
	public void StandUp( Vector3? feet = null, Angles? look = null )
	{
		if ( AtCounter ) Look = look ?? Camera.WorldRotation.Angles().WithRoll( 0 );
		AtCounter = false; Feet = Resolve( feet ?? new Vector3( 4, 0, 0 ) ); velocity = 0;
		if ( look is { } l ) Look = l;
	}

	Vector3 Resolve( Vector3 p )
	{
		if ( Outside is { } o ) return new Vector3( MathX.Clamp( p.x, o.Min.x, o.Max.x ), MathX.Clamp( p.y, o.Min.y, o.Max.y ), 0 );
		if ( Endless ) { var y = MathX.Clamp( p.y, StairsHaunt.Top, 200 ); return new Vector3( MathX.Clamp( p.x, -3, 16 ), y, StairsHaunt.Height( y ) ); }
		if ( Avoid is { } a && (p - a).WithZ( 0 ) is var off && off.Length < 40 ) p = (a + (off.Length > .5f ? off.Normal : Vector3.Right) * 40).WithZ( 0 );
		for ( var i = 0; i < 3; i++ ) foreach ( var b in blockers ) if ( b.IsValid() && b.Active ) p = b.Push( p, Radius );
		foreach ( var d in doors ) if ( d.IsValid() ) p = d.Push( p, 9 );
		return new Vector3( MathX.Clamp( p.x, RoomMin.x + Radius, RoomMax.x - Radius ), MathX.Clamp( p.y, RoomMin.y + Radius, RoomMax.y - Radius ), Ground( p ) );
	}

	/// <summary>Einen Schritt laufen. wish: x = vor, y = links, Länge höchstens 1.</summary>
	public void Walk( Vector3 wish, float dt )
	{
		var want = Rotation.FromYaw( Look.yaw ) * wish.WithZ( 0 ).ClampLength( 1 ) * Speed * Slow;
		velocity = Vector3.Lerp( velocity, want, MathX.Clamp( dt * 10, 0, 1 ) );
		var before = Feet; Feet = Resolve( Feet + velocity * dt );
		bob += Feet.WithZ( 0 ).Distance( before.WithZ( 0 ) ) * .085f;
		if ( bob > stepAt + MathF.PI ) { stepAt = bob; Sfx.Play( $"step{Game.Random.Int( 0, 2 )}", .3f, Game.Random.Float( .92f, 1.08f ) ); }
	}

	public void FindAim()
	{
		var eye = Camera.WorldPosition; var fwd = Camera.WorldRotation.Forward;
		Aim = Targets.Select( t => (t, to: t.Position - eye) ).Where( x => x.to.Length < x.t.Range )
			.Select( x => (x.t, dot: fwd.Dot( x.to.Normal )) ).Where( x => x.dot > x.t.Cone )
			.OrderByDescending( x => (x.dot - x.t.Cone) / (1 - x.t.Cone) ).Select( x => x.t.Id ).FirstOrDefault() ?? "";
	}

	/// <summary>Wird von ShopGame jeden Frame aufgerufen. free = darf laufen.</summary>
	public void Tick( bool free, Angles counterLook, float counterFov, float roll )
	{
		var sway = new Angles( MathF.Sin( Time.Now * .6f ) * .25f, MathF.Sin( Time.Now * .43f ) * .35f, roll );
		if ( EyeAt is { } see )
		{
			Mouse.Visibility = MouseVisibility.Hidden; Aim = ""; velocity = 0; var k = MathX.Clamp( Time.Delta * EyeSpeed, 0, 1 );
			Camera.WorldPosition = Vector3.Lerp( Camera.WorldPosition, see, k ); Camera.WorldRotation = Rotation.Slerp( Camera.WorldRotation, eyeTurn, k ); Camera.FieldOfView = MathX.Lerp( Camera.FieldOfView, eyeFov, k ); return;
		}
		if ( AtCounter )
		{
			if ( free && Input.AnalogMove.Length > .1f ) { StandUp(); return; }
			Mouse.Visibility = MouseVisibility.Visible;
			// An der Kasse folgt der Blick ganz weich der Maus, und man atmet
			var still = Lean > 0 ? .3f : 1f; drift = Vector2.Lerp( drift, MouseOffset() * still, MathX.Clamp( Time.Delta * 1.7f, 0, 1 ) ); var t = Time.Now;
			var breath = new Angles( MathF.Sin( t * 1.15f ) * .32f + MathF.Sin( t * .37f ) * .4f, (MathF.Sin( t * .31f ) * 1.1f + MathF.Sin( t * .73f ) * .35f) * still, MathF.Sin( t * .27f ) * .35f + roll );
			var spot = CounterEye + new Vector3( 34, 5, 1 ) * Lean + new Vector3( 0, -drift.x * 3.5f, MathF.Sin( t * 1.15f ) * .35f );
			Camera.WorldPosition = Vector3.Lerp( Camera.WorldPosition, spot, Time.Delta * 6 );
			Camera.WorldRotation = Rotation.Slerp( Camera.WorldRotation, counterLook + new Angles( drift.y * 5, -drift.x * 10, 0 ) + breath, Time.Delta * (free ? 5 : 2) );
			Camera.FieldOfView = MathX.Lerp( Camera.FieldOfView, counterFov, Time.Delta * (Lean > 0 ? 5 : 2) );
			return;
		}
		Mouse.Visibility = free ? MouseVisibility.Hidden : MouseVisibility.Visible;
		if ( free )
		{
			var l = Look + Input.AnalogLook * GameSettings.Current.Look * (Zoom ? .4f : 1); Look = new Angles( MathX.Clamp( l.pitch, -80, 80 ), l.yaw, 0 );
			var move = Input.AnalogMove; if ( move.Length > .1f ) Zoom = false;
			Walk( Lying > .05f ? 0 : move, Time.Delta );
		}
		var up = 1 - Lying * Lying * (3 - 2 * Lying); var eye = Feet + Vector3.Up * (13 + 51 * up + MathF.Sin( bob * 2 ) * .9f);
		Camera.WorldPosition = Vector3.Lerp( Camera.WorldPosition, eye + WobbleOffset, MathX.Clamp( Time.Delta * 16, 0, 1 ) );
		Camera.WorldRotation = (Look + sway + Wobble + new Angles( 0, 0, (1 - up) * 62 )).ToRotation();
		Camera.FieldOfView = MathX.Lerp( Camera.FieldOfView, Zoom ? 32 : 78 + WobbleFov, Time.Delta * 6 );
		FindAim();
	}
}
