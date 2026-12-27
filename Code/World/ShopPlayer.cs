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
	[Property] public Vector3 RoomMin { get; set; } = new( -70, -372, 0 );
	[Property] public Vector3 RoomMax { get; set; } = new( 236, 206, 0 );

	public bool AtCounter { get; private set; } = true;
	public Vector3 Feet { get; private set; }
	public Angles Look { get; set; }
	/// <summary>Was gerade in der Bildmitte und nah genug ist.</summary>
	public string Aim { get; private set; } = "";
	/// <summary>Näher hinsehen (Fernseher, Fenster, Türglas).</summary>
	public bool Zoom { get; set; }

	/// <summary>Dinge, mit denen man etwas tun kann. Türmitte, Bildschirm, Kasse, Fenster, Matratze.</summary>
	public List<Target> Targets { get; } = new()
	{
		new( "door", new( 184, 88, 52 ), 125, .90f ),
		new( "tv", new( 120, -45, 71 ), 330, .965f ),
		new( "counter", new( 55, -20, 46 ), 100, .80f ),
		new( "window", new( -72, 0, 64 ), 170, .72f ),
		new( "coworker", new( 0, 0, -9999 ), 110, .86f ),
		new( "bed", new( -44, -330, 24 ), 95, .82f ),
		new( "mirror", new( 46, -370, 60 ), 150, .88f ),
		new( "bedwindow", new( -72, -292, 64 ), 120, .80f ),
	};

	/// <summary>Kundschaft im Laden: schiebt einen sanft zur Seite, statt durch einen hindurchzulaufen.</summary>
	public Vector3? Avoid { get; set; }

	/// <summary>Bewegliches Ziel verschieben (Larry).</summary>
	public void MoveTarget( string id, Vector3 pos ) { var i = Targets.FindIndex( x => x.Id == id ); if ( i >= 0 ) Targets[i] = Targets[i] with { Position = pos }; }

	List<Blocker> blockers = new(); float bob, stepAt; Vector3 velocity;
	protected override void OnStart() => blockers = Scene.GetAllComponents<Blocker>().ToList();

	public void SitDown() { AtCounter = true; Zoom = false; Aim = ""; }
	public void StandUp( Vector3? feet = null, Angles? look = null )
	{
		if ( AtCounter ) Look = look ?? Camera.WorldRotation.Angles().WithRoll( 0 );
		AtCounter = false; Feet = Resolve( feet ?? new Vector3( 4, 0, 0 ) ); velocity = 0;
		if ( look is { } l ) Look = l;
	}

	Vector3 Resolve( Vector3 p )
	{
		if ( Avoid is { } a && (p - a).WithZ( 0 ) is var off && off.Length < 40 ) p = (a + (off.Length > .5f ? off.Normal : Vector3.Right) * 40).WithZ( 0 );
		for ( var i = 0; i < 3; i++ ) foreach ( var b in blockers ) if ( b.IsValid() && b.Active ) p = b.Push( p, Radius );
		return new Vector3( MathX.Clamp( p.x, RoomMin.x + Radius, RoomMax.x - Radius ), MathX.Clamp( p.y, RoomMin.y + Radius, RoomMax.y - Radius ), 0 );
	}

	/// <summary>Einen Schritt laufen. wish: x = vor, y = links, Länge höchstens 1.</summary>
	public void Walk( Vector3 wish, float dt )
	{
		var want = Rotation.FromYaw( Look.yaw ) * wish.WithZ( 0 ).ClampLength( 1 ) * Speed;
		velocity = Vector3.Lerp( velocity, want, MathX.Clamp( dt * 10, 0, 1 ) );
		var before = Feet; Feet = Resolve( Feet + velocity * dt );
		bob += Feet.Distance( before ) * .085f;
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
		if ( AtCounter )
		{
			if ( free && Input.AnalogMove.Length > .1f ) { StandUp(); return; }
			Mouse.Visibility = MouseVisibility.Visible;
			Camera.WorldPosition = Vector3.Lerp( Camera.WorldPosition, CounterEye, Time.Delta * 6 );
			Camera.WorldRotation = Rotation.Slerp( Camera.WorldRotation, counterLook + sway, Time.Delta * (free ? 5 : 2) );
			Camera.FieldOfView = MathX.Lerp( Camera.FieldOfView, counterFov, Time.Delta * 2 );
			return;
		}
		Mouse.Visibility = free ? MouseVisibility.Hidden : MouseVisibility.Visible;
		if ( free )
		{
			var l = Look + Input.AnalogLook * (Zoom ? .4f : 1); Look = new Angles( MathX.Clamp( l.pitch, -80, 80 ), l.yaw, 0 );
			var move = Input.AnalogMove; if ( move.Length > .1f ) Zoom = false;
			Walk( move, Time.Delta );
		}
		var eye = Feet + Vector3.Up * (64 + MathF.Sin( bob * 2 ) * .9f);
		Camera.WorldPosition = Vector3.Lerp( Camera.WorldPosition, eye, MathX.Clamp( Time.Delta * 16, 0, 1 ) );
		Camera.WorldRotation = (Look + sway).ToRotation();
		Camera.FieldOfView = MathX.Lerp( Camera.FieldOfView, Zoom ? 32 : 78, Time.Delta * 6 );
		FindAim();
	}
}
