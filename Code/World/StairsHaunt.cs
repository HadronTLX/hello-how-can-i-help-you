/// <summary>
/// Nachts führt die Treppe nicht in den Laden. Unten geht die Tür auf, und dahinter ist wieder Treppe.
/// Kein Schreck: nur Dunst, langsame Schritte, ein Schwanken, das sich aufschaukelt, und irgendwann wird es schwarz.
/// Die Treppen stehen als eigenes Stück tief unter dem Haus und schließen unmerklich an die echte an.
/// </summary>
[Title( "Stairs Haunt" ), Category( "Laden" ), Icon( "stairs" )]
public sealed class StairsHaunt : Component
{
	[Property] public ShopPlayer Player { get; set; }
	/// <summary>Bilder an der echten Treppe.</summary>
	[Property] public List<PngSprite> Frames { get; set; } = new();
	/// <summary>Die langen Treppen, nur eingeschaltet, solange man sie geht.</summary>
	[Property] public GameObject Below { get; set; }
	[Property] public List<ShopDoor> Doors { get; set; } = new();
	/// <summary>Bilder an den langen Treppen, nach unten hin werden es weniger.</summary>
	/// <summary>Lampen der langen Treppen, von oben nach unten. Hinter einem gehen sie aus.</summary>
	[Property] public List<PointLight> Lights { get; set; } = new();
	[Property] public List<PngSprite> BelowFrames { get; set; } = new();

	/// <summary>Eine Treppe mit Absatz und Tür: Länge, Höhe, Abstand zur Tür. Start ist die oberste Stufe.</summary>
	public const float Period = 194, Drop = 120, ToDoor = 178, Top = -386, Depth = -2000;
	public static float Height( float y ) { var s = MathF.Max( 0, y - Top ); var n = MathF.Floor( s / Period ); return Depth + Drop - n * Drop - MathX.Clamp( (s - n * Period) / 160, 0, 1 ) * Drop; }
	static float DoorY( int i ) => Top + i * Period + ToDoor;

	static readonly string[] Portraits = { "krause", "albers", "jonas", "lena", "timo", "demir", "nadja", "rosa", "sandner", "wanda", "gustav", "braut" };
	public bool Haunted { get; private set; }
	public bool OnStairs { get; private set; }
	/// <summary>Schwarzblende, 0 bis 1.</summary>
	public float Fade { get; private set; }
	public string Text => OnStairs && since > 5 && since < 10 && count > 1 && Player.Feet.y > Top + Period ? "Hier müsste der Laden sein." : "";
	Monster figure; bool met, echo; TimeSince stood; readonly Dictionary<PointLight, Color> lit = new();
	int count; bool arrived; float curve; TimeSince since, fading, back; bool dark; SoundHandle drone; ShopGame G => ShopGame.Current;

	protected override void OnStart() { foreach ( var l in Lights ) lit[l] = l.LightColor; Below.Enabled = false; Hang(); }

	/// <summary>Mitten in der Nacht geweckt. Je später, desto länger ist der Weg.</summary>
	public void Begin( Run r, bool cat ) { End(); count = cat || r.Day <= 1 ? 1 : r.Day <= 4 ? 2 : 3; Haunted = true; arrived = dark = met = echo = false; }
	public void End()
	{
		if ( OnStairs ) Leave(); Haunted = OnStairs = dark = false; Fade = 0; Below.Enabled = false; drone?.Stop( 2 ); drone = null; Hang();
	}
	void Leave() { OnStairs = false; if ( figure.IsValid() ) figure.Enabled = false; foreach ( var (l, c) in lit ) if ( l.IsValid() ) l.LightColor = c; Player.Endless = false; Player.Slow = 1; Player.Wobble = default; Player.WobbleOffset = 0; Player.WobbleFov = 0; Below.Enabled = false; }

	/// <summary>Porträts der Bewohner. Wer nicht mehr da ist, dessen Rahmen ist leer.</summary>
	void Hang()
	{
		var r = G?.Run; string Img( int i ) { var id = Portraits[i % Portraits.Length]; return r is not null && r.Gone.Contains( id ) ? "textures/world/black.png" : $"textures/frames/{id}_base.png"; }
		for ( var i = 0; i < Frames.Count; i++ ) if ( Frames[i].IsValid() ) Frames[i].Image = Img( i );
		for ( var i = 0; i < BelowFrames.Count; i++ ) if ( BelowFrames[i].IsValid() ) BelowFrames[i].Image = i < Frames.Count ? Img( i ) : "textures/world/black.png";
	}

	protected override void OnUpdate()
	{
		if ( !Player.IsValid() || G is null || !Haunted ) return;
		if ( G.Run is null || G.Phase is not (Phase.Visit or Phase.Cat) ) { End(); return; }
		if ( dark ) { UpdateDark(); return; }
		if ( Player.AtCounter || Player.Lying > 0 ) return;
		var y = Player.Feet.y;
		if ( !OnStairs )
		{
			if ( arrived ) return;
			if ( y > -330 ) { arrived = true; return; }          // schon unten
			if ( y < Top + 3 ) return;
			OnStairs = true; since = 0; curve = 0; Below.Enabled = true; foreach ( var d in Doors ) d.SetOpen( false ); Player.EnterEndless(); drone = Sfx.Play( "murmur", .001f, .5f ); y = Player.Feet.y;
		}
		var end = DoorY( count - 1 ); var k = MathX.Clamp( (y - Top) / (end - Top), 0, 1 );
		Player.Slow = MathX.Lerp( .46f, .30f, k ); if ( drone is { } h && h.IsValid() ) h.Volume = .05f + k * .16f;
		// Türen gehen von allein und sehr langsam auf
		for ( var i = 0; i < Doors.Count; i++ ) Doors[i].SetOpen( y > DoorY( i ) - 125 && y < DoorY( i ) + 74 );   // und hinter einem fallen sie wieder zu
		for ( var i = 0; i < Lights.Count; i++ ) if ( y > Top + i * Period + 96 ) Lights[i].LightColor = Color.Lerp( Lights[i].LightColor, Color.Black, Time.Delta * .9f );
		Company( y );

		// Schwanken: sehr langsam, wächst als Kurve mit dem Weg, und beim Gehen stärker als im Stehen
		curve = MathX.Lerp( curve, Player.Moving ? 1 : .35f, Time.Delta * .5f ); var a = k * k * (3 - 2 * k) * curve; float t = since;
		Player.Wobble = new Angles( (MathF.Sin( t * .71f ) + .5f * MathF.Sin( t * 1.27f + 1 )) * 2.6f * a, (MathF.Sin( t * .47f + 2 ) + .4f * MathF.Sin( t * 1.03f )) * 7f * a, (MathF.Sin( t * .59f ) + .45f * MathF.Sin( t * .97f + .5f )) * 11f * a );
		Player.WobbleOffset = new Vector3( MathF.Sin( t * .53f ) * 3.2f * a, 0, MathF.Sin( t * .83f ) * 2.2f * a ); Player.WobbleFov = MathF.Sin( t * .41f ) * 7 * a + 9 * a;

		if ( y > end - 40 ) { dark = true; fading = 0; Fade = 0; back = -100; }
	}

	/// <summary>
	/// Man ist nicht allein. Vor einem geht jemand die Treppe hinunter, immer knapp am Rand des Dunstes, in die gleiche Richtung.
	/// Bleibt man stehen, bleibt er stehen. Nur ein einziger Schritt kommt zu spät, und der kommt von hinten.
	/// </summary>
	void Company( float y )
	{
		if ( Player.Moving ) { echo = true; stood = 0; } else if ( echo && stood > .55f ) { echo = false; if ( y > Top + 40 ) Sfx.Play( "step0", .3f, .62f ); }
		if ( count < 2 ) return; figure ??= MonsterCast.Make( "Der vor einem geht", 1 ); if ( figure is null ) return; var from = Top + Period * .55f; var end = DoorY( count - 1 ) - 30; var at = y + 128; figure.Enabled = y > from && at < end && !met; if ( y > from && at >= end ) met = true; if ( !figure.Enabled ) return;
		figure.Use( Math.Min( 2, G.Run.DoubleStage ) ); figure.Stance = Player.Moving ? Stance.Back : Stance.Stand; figure.Watch = null; figure.Nervous = .1f; figure.Ease = 2.5f; figure.Place( new Vector3( 6.5f, at, Height( at ) ), 90 ); figure.Tint = new Color( .5f, .52f, .54f );
	}

	/// <summary>Schwarz werden, unten stehen, langsam wieder sehen.</summary>
	void UpdateDark()
	{
		if ( OnStairs )
		{
			Fade = MathX.Clamp( fading / 2.6f, 0, 1 ); Player.Slow = .3f * (1 - Fade); if ( fading < 3.5f ) return;
			Leave(); arrived = true; Player.StandUp( new Vector3( 22, -176, 0 ), new Angles( 3, 58, 0 ) ); drone?.Stop( 3 ); drone = null; back = 0; return;
		}
		Fade = MathX.Clamp( 1 - (back - .5f) / 2.8f, 0, 1 ); Player.Slow = MathX.Lerp( 1, .35f, Fade ); if ( Fade <= 0 ) { dark = false; Player.Slow = 1; }
	}
}
