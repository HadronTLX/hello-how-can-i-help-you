/// <summary>
/// Das Aufwachen um 3:17. Leise und verhangen: Man liegt auf dem Boden, das Licht ist kaum da, Dunst steht in den Zimmern.
/// Weit weg summt jemand, das Radio murmelt. Es passiert nichts. Das ist das Unangenehme.
/// </summary>
[Title( "Night Mood" ), Category( "Laden" ), Icon( "dark_mode" )]
public sealed class NightMood : Component
{
	[Property] public ShopPlayer Player { get; set; }
	[Property] public StairsHaunt Stairs { get; set; }
	[Property] public PointLight Bed { get; set; }
	[Property] public PointLight Kitchen { get; set; }
	[Property] public PointLight Laptop { get; set; }
	[Property] public PointLight Bath { get; set; }
	[Property] public PointLight Stair { get; set; }
	[Property] public RoomBox BathTube { get; set; }
	[Property] public RoomBox LaptopScreen { get; set; }
	[Property] public SpotLight Torch { get; set; }
	[Property] public Fog Fog { get; set; }

	static readonly string[] Radio = { "(Radio, sehr leise) ... Temperatur neun Grad. Es folgen die Stühle.", "(Radio, sehr leise) ... es wird gebeten, die Tür nicht zu öffnen. Danke.", "(Radio, sehr leise) ... er fragte: Ist es schlimm? Der Arzt sagte: Hören Sie einfach weiter zu.", "(Radio, sehr leise) Hallo. Wie kann ich Ihnen helfen? Hallo ..." };

	public bool Awake { get; private set; }
	/// <summary>Augenlider: 1 = zu.</summary>
	public float Lid { get; private set; }
	/// <summary>Was man gerade hört oder merkt.</summary>
	public string Text { get; private set; } = "";
	/// <summary>0 bis 1, wie dicht der Dunst ist. Wächst mit den Tagen.</summary>
	public float Haze { get; private set; }

	readonly Dictionary<Light, Color> normal = new(); Color tube, screen; float vignette, grain, aberration; TimeSince since, sinceRadio; bool radioPlayed, dream; Rotation torchLag; SoundHandle hum, radio;
	ShopGame G => ShopGame.Current;
	Vignette V => Player.Camera.Components.Get<Vignette>(); FilmGrain N => Player.Camera.Components.Get<FilmGrain>(); ChromaticAberration A => Player.Camera.Components.Get<ChromaticAberration>();

	protected override void OnStart()
	{
		foreach ( var l in new Light[] { Bed, Kitchen, Laptop, Bath, Stair } ) normal[l] = l.LightColor; tube = BathTube.Tint; screen = LaptopScreen.Tint; vignette = V.Intensity; grain = N.Intensity; aberration = A.Scale; Torch.Enabled = false; Fog.Enabled = false;
	}

	/// <summary>dream = Albtraum im Schlafzimmer: nur gedämpft, ohne Taschenlampe.</summary>
	public void Begin( Run r, bool isDream = false )
	{
		End(); Awake = true; dream = isDream; since = 0; radioPlayed = false; Text = ""; Haze = MathX.Clamp( (r.Day - 1) / 8f, 0, 1 ); torchLag = Player.Camera.WorldRotation;
		if ( dream ) return;
		Player.Lying = 1; Lid = 1; Sfx.Play( "breath", .18f, .8f );
	}
	public void End()
	{
		if ( !Awake ) return; Awake = false; Text = ""; Lid = 0; Player.Lying = 0; Torch.Enabled = Fog.Enabled = false;
		foreach ( var (l, c) in normal ) l.LightColor = c; BathTube.SetTint( tube ); LaptopScreen.SetTint( screen ); V.Intensity = vignette; N.Intensity = grain; A.Scale = aberration;
		hum?.Stop( 1 ); radio?.Stop( 1 ); hum = radio = null;
	}

	protected override void OnUpdate()
	{
		if ( !Awake ) return; if ( G?.Run is null ) { End(); return; }
		if ( G.Phase is not (Phase.Visit or Phase.Cat or Phase.Dream or Phase.Paralysis) ) { End(); return; }
		V.Intensity = MathX.Lerp( V.Intensity, .55f, Time.Delta ); N.Intensity = .03f; A.Scale = aberration;
		if ( dream ) { Bed.LightColor = normal[Bed] * .3f; Kitchen.LightColor = Bath.LightColor = Laptop.LightColor = Color.Black; return; }

		// Aufwachen: langsam, die Augen gehen einmal halb auf, wieder zu, dann auf
		float t = since; Lid = t < 1.2f ? 1 : t < 2.4f ? 1 - (t - 1.2f) * .4f : t < 3.2f ? .52f + (t - 2.4f) * .6f : MathX.Clamp( 1 - (t - 3.2f) * .5f, 0, 1 );
		Player.Lying = MathX.Clamp( 1 - (t - 4) / 2.8f, 0, 1 ); var feet = Player.Feet; var up = !Player.Endless && feet.y < -380;

		// kaum Licht, nichts flackert, alles atmet nur ein wenig
		var slow = .85f + .15f * MathF.Sin( Time.Now * .5f ); Bed.LightColor = new Color( .13f, .16f, .21f ) * .55f * slow; Kitchen.LightColor = new Color( .30f, .28f, .24f ) * .42f * slow; Laptop.LightColor = normal[Laptop] * .3f; LaptopScreen.SetTint( new Color( screen.r * .25f, screen.g * .25f, screen.b * .25f ) );
		Stair.LightColor = new Color( .26f, .28f, .28f ) * .34f * slow; Bath.LightColor = new Color( .30f, .36f, .38f ) * .4f * slow; BathTube.SetTint( new Color( tube.r * .3f, tube.g * .33f, tube.b * .35f ) );

		// weit weg: ein Summen und das Radio
		if ( t > 4 && (hum is null || !hum.IsValid() || hum.IsStopped) ) hum = Sfx.Play( "humsong", .02f, .7f ); if ( hum is not null ) hum.Volume = up ? .09f : .02f;
		if ( !radioPlayed && t > 8 && up && feet.y > -496 ) { radioPlayed = true; sinceRadio = 0; radio = Sfx.Play( "radio", .1f, .8f ); }
		Text = radioPlayed && sinceRadio < 7 && up ? Radio[Math.Min( Radio.Length - 1, (G.Run.Day - 1) / 2 )] : ""; if ( radio is { } ra && ra.IsValid() ) ra.Volume = up ? .1f : .02f;

		// ein weicher, breiter Lichtschein statt eines Kegels
		var cam = Player.Camera; torchLag = Rotation.Slerp( torchLag, cam.WorldRotation, MathX.Clamp( Time.Delta * 2.5f, 0, 1 ) ); Torch.Enabled = t > 4.5f; Torch.WorldPosition = cam.WorldPosition + cam.WorldRotation * new Vector3( 2, -5, -8 ); Torch.WorldRotation = torchLag; Torch.LightColor = new Color( .92f, .95f, 1 ) * MathX.Clamp( (t - 4.5f) * .4f, 0, 1 ) * (Player.Endless ? .4f : .8f);
		Fog.Enabled = true; Fog.Color = new Color( .034f, .038f, .042f ); Fog.DistanceRange = Player.Endless ? new Vector2( 0, MathX.Lerp( 185, 145, Haze ) ) : new Vector2( 14, MathX.Lerp( 380, 270, Haze ) );
	}
}
