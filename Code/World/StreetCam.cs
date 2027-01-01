/// <summary>Die Kamera über der Glastür. Zeigt am Laptop, was letzte Nacht davor los war: dieselbe Straße, echte Aufnahme.</summary>
[Title( "Street Cam" ), Category( "Laden" ), Icon( "videocam" )]
public sealed class StreetCam : Component
{
	[Property] public CameraComponent Lens { get; set; }
	[Property] public PngSprite Figure { get; set; }
	/// <summary>Infrarotlicht, nur während der Aufnahme.</summary>
	[Property] public PointLight Infra { get; set; }
	public bool Open { get; private set; }
	public Texture Feed { get; private set; }
	public Clip Now => Open && Index < clips.Count ? clips[Index] : null;
	public int Index { get; private set; } public int Count => clips.Count;
	/// <summary>Bildstörung, 0 bis 1.</summary>
	public float Noise => MathX.Clamp( 1 - since * 2.2f, 0, 1 );
	public bool Blind => Now is { Act: 4 } && (float)since is > 3 and < 7;
	public string Clock { get { if ( Now is not { } c ) return ""; var s = (int)since % 60; return $"{c.Time}:{s:00}"; } }
	List<Clip> clips = new(); TimeSince since; Monster him; ShopGame G => ShopGame.Current;
	static readonly Vector3 Door = new( 214, 88, 0 );

	protected override void OnStart() { Lens.Enabled = false; Infra.Enabled = false; him = MonsterCast.Make( "Er auf dem Band", 1 ); }
	public void Toggle() { if ( Open ) { Close(); return; } clips = G.Run.Footage(); Index = 0; since = 0; Open = true; Feed ??= Texture.CreateRenderTarget( "strassenkamera", ImageFormat.RGBA8888, new Vector2( 960, 540 ) ); Lens.RenderTarget = Feed; Lens.Enabled = true; Infra.Enabled = true; Sfx.Play( "static", .35f ); }
	public void Close() { if ( !Open ) return; Open = false; Lens.Enabled = false; Infra.Enabled = false; Figure.Enabled = false; if ( him.IsValid() ) him.Enabled = false; Sfx.Play( "beep", .2f ); }
	public void Next() { if ( !Open ) return; if ( ++Index >= clips.Count ) { Close(); return; } since = 0; Sfx.Play( "static", .3f ); }

	protected override void OnUpdate()
	{
		if ( !Open ) return; if ( G?.Run is null || !G.LaptopOpen ) { Close(); return; } if ( Now is not { } c ) return; float t = since; var eye = Lens.WorldPosition; var pos = Door; var show = true; Figure.Enabled = him.Enabled = false;
		switch ( c.Act )
		{
			case 0: var w = t % 16; pos = new Vector3( 262, w < 6 ? 250 - w * 27 : w < 9 ? 88 : w < 12 ? 88 + (w - 9) * 30 : 178 - (w - 12) * 60, 0 ); break;
			case 1: pos = new Vector3( t < 3 ? 250 - t * 13 : 211, 88 + MathX.Clamp( t - 9, 0, 5 ) * 40, 0 ); break;
			case 2: pos = Door + new Vector3( 4, MathF.Sin( t * .5f ) * 1.5f, 0 ); break;
			case 3: show = false; him.Enabled = true; him.Use( G.Run.DoubleStage ); him.Stance = t < 7 ? Stance.Wave : Stance.Stand; him.Face( Door + new Vector3( 16, 6, 0 ), eye ); him.Watch = t is > 7 and < 10 ? new Vector3( 180, 88, 260 ) : eye; break;
			default: show = false; break;
		}
		if ( !show ) return; Figure.Image = c.Image; Figure.Size = new( 39.5f, 79 ); Figure.Enabled = true; Figure.Tint = Color.White; Figure.WorldPosition = pos + Vector3.Up * (39.5f + (c.Act == 0 ? MathF.Abs( MathF.Sin( t * 6 ) ) * 1.4f : 0)); var a = Rotation.LookAt( Figure.WorldPosition - eye ).Angles(); Figure.WorldRotation = new Angles( a.pitch * .55f, a.yaw, 0 ).ToRotation();
	}
}
