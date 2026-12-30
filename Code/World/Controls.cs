/// <summary>
/// Controller unter kurzen Namen. Benutzt die Standardbelegung aus Input.config, reagiert aber nur,
/// solange wirklich ein Controller in der Hand ist (sonst wäre z. B. die Taste R plötzlich "abkassieren").
/// </summary>
public static class Controls
{
	public static bool Pad => Input.UsingController;
	static bool Hit( string action ) => Pad && Input.Pressed( action );
	public static bool A => Hit( "Jump" );
	public static bool B => Hit( "Duck" );
	public static bool X => Hit( "Reload" );
	public static bool Y => Hit( "Use" );
	public static bool LB => Hit( "SlotPrev" );
	public static bool LT => Hit( "Attack2" );
	public static bool Back => Hit( "Score" );
	public static bool Start => Hit( "Menu" );
	/// <summary>Melden muss man gedrückt halten, damit niemand aus Versehen abgeholt wird.</summary>
	public static bool HoldReport => Pad && Input.Down( "SlotNext" );
	/// <summary>Beim Untersuchen näher herangehen.</summary>
	public static bool HoldCloser => Pad && (Input.Down( "Jump" ) || Input.Down( "Attack1" ));

	/// <summary>Rechter Stick, je -1 bis 1, wie der Abstand der Maus zur Bildmitte.</summary>
	public static Vector2 Look => new( Input.GetAnalog( InputAnalog.RightStickX ), Input.GetAnalog( InputAnalog.RightStickY ) );

	/// <summary>Richtung zum Auswählen: Steuerkreuz, auf Wunsch auch der linke Stick. y zeigt nach unten.</summary>
	public static Vector2 Direction( bool stick )
	{
		if ( !Pad ) return default;
		if ( Input.Down( "Flashlight" ) ) return new( 0, -1 ); if ( Input.Down( "Slot3" ) ) return new( 0, 1 );
		if ( Input.Down( "Slot1" ) ) return new( -1, 0 ); if ( Input.Down( "Slot2" ) ) return new( 1, 0 );
		var m = stick ? Input.AnalogMove : default; if ( MathF.Max( MathF.Abs( m.x ), MathF.Abs( m.y ) ) < .55f ) return default;
		return MathF.Abs( m.x ) > MathF.Abs( m.y ) ? new( 0, -MathF.Sign( m.x ) ) : new( -MathF.Sign( m.y ), 0 );
	}

	public static void Rumble( float strength, int ms ) { if ( Pad && GameSettings.Current.Rumble ) Input.TriggerHaptics( strength, strength * .6f, 0, 0, ms ); }

	/// <summary>Beschriftung: Taste auf der Tastatur oder Knopf auf dem Controller.</summary>
	public static string Name( string key, string button ) => !Pad ? key : !PlayStation ? button : button switch { "A" => "Kreuz", "B" => "Kreis", "X" => "Quadrat", "Y" => "Dreieck", "LB" => "L1", "RB" => "R1", "LT" => "L2", "RT" => "R2", "View" => "Create", "Menü" => "Options", _ => button };
	static bool PlayStation => Input.GetButtonOrigin( "Jump" ) is { } n && (n.Contains( "cross", StringComparison.OrdinalIgnoreCase ) || n.Contains( "playstation", StringComparison.OrdinalIgnoreCase ));
	/// <summary>Nummer vor einer Auswahl. Mit Controller wählt man mit dem Steuerkreuz.</summary>
	public static string Number( int n ) => Pad ? "" : $"[{n}] ";
}
