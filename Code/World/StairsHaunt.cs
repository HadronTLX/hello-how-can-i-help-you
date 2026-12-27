/// <summary>
/// Nachts hat die Treppe nach unten mehr Stufen als am Tag. Man geht, und man ist wieder weiter oben,
/// nur die Bilder an der Wand haben sich verändert. Je später und je schuldiger, desto länger.
/// </summary>
[Title( "Stairs Haunt" ), Category( "Laden" ), Icon( "stairs" )]
public sealed class StairsHaunt : Component
{
	[Property] public ShopPlayer Player { get; set; }
	[Property] public List<PngSprite> Frames { get; set; } = new();
	/// <summary>Drehpunkt der pendelnden Lampe, Licht hängt darunter.</summary>
	[Property] public GameObject Pendulum { get; set; }
	[Property] public PointLight Bulb { get; set; }
	[Property] public RoomBox Glow { get; set; }
	/// <summary>Das normale Treppenlicht, geht nachts aus.</summary>
	[Property] public PointLight StairLight { get; set; }
	/// <summary>Schwarze Flächen, hinter denen es scheinbar endlos weitergeht.</summary>
	[Property] public GameObject DarkBelow { get; set; }
	[Property] public GameObject DarkAbove { get; set; }
	[Property] public PngSprite Figure { get; set; }

	static readonly string[] Portraits = { "krause", "albers", "jonas", "lena", "timo", "demir", "nadja", "rosa", "sandner", "wanda", "gustav", "braut" };
	const float Step = 10.67f;
	/// <summary>Eine Runde sind acht Stufen.</summary>
	const float Loop = Step * 8;

	public bool Haunted { get; private set; }
	public string Text { get; private set; } = "";
	/// <summary>Für einen Wimpernschlag ist alles schwarz.</summary>
	public bool Blind => Haunted && !black;
	int left, done; TimeUntil black; TimeSince sinceSwing, sinceFigure; bool figureShown, isCat; SoundHandle murmur;
	ShopGame G => ShopGame.Current;

	/// <summary>Mitten in der Nacht geweckt: Der Weg nach unten beginnt.</summary>
	public void Begin( Run r, bool cat )
	{
		left = Math.Clamp( 1 + r.Day / 2 + (r.Guilt > 0 ? 1 : 0), 1, 5 ); if ( cat ) left = Math.Min( left, 2 );
		done = 0; Text = ""; figureShown = false; isCat = cat; Haunted = true; black = 0; Hang( 0 ); murmur?.Stop(); murmur = Sfx.Play( "murmur", .3f, .8f );
	}
	public void End() { Haunted = false; Text = ""; murmur?.Stop( 1 ); murmur = null; if ( Player.IsValid() ) Player.Slow = 1; if ( Figure.IsValid() ) Figure.Enabled = false; Hang( 0 ); }

	/// <summary>Bilder aufhängen. 0 = wie am Tag, später zerkratzt, zuletzt nur noch Sie.</summary>
	void Hang( int stage )
	{
		var r = G?.Run; for ( var i = 0; i < Frames.Count; i++ )
		{
			if ( !Frames[i].IsValid() ) continue; var id = Portraits[(i + stage * 3) % Portraits.Length]; var mode = r is not null && r.Gone.Contains( id ) ? "weg" : "base";
			if ( stage == 1 && i % 2 == 0 || stage is 2 ) mode = "weg"; if ( stage >= 3 || stage > 0 && left == 0 ) mode = "sie"; Frames[i].Image = $"textures/frames/{id}_{mode}.png";
		}
	}

	protected override void OnUpdate()
	{
		if ( !Player.IsValid() || G is null ) return;
		if ( Haunted && G.Phase is not (Phase.Visit or Phase.Cat) ) End();
		var y = Player.Feet.y; var on = Haunted && y < -212 && !Player.AtCounter;
		StairLight.Enabled = !Haunted; Pendulum.Enabled = Haunted; DarkBelow.Enabled = on && left > 0; DarkAbove.Enabled = on && done > 0 && y - 72 > -384;
		if ( !Haunted ) { Figure.Enabled = false; return; }
		var inside = y is > -392 and < -214; Player.Slow = inside ? .47f : 1;
		// Pendel
		var swing = MathF.Sin( Time.Now * 1.9f ) * (14 + done * 5); Pendulum.LocalRotation = Rotation.FromPitch( swing ); if ( sinceSwing > MathF.PI / 1.9f ) { sinceSwing = 0; Sfx.Play( "creak", inside ? .5f : .16f, Game.Random.Float( .8f, 1.05f ) ); }
		var red = MathX.Clamp( done / 4f, 0, 1 ); var f = Game.Random.Float() < .06f + red * .1f ? .2f : 1; var c = Color.Lerp( new Color( 1, .72f, .4f ), new Color( 1, .1f, .05f ), red ); Bulb.LightColor = c * f * .5f; Glow.SetTint( c * f );
		if ( murmur is { } m && m.IsValid() ) m.Volume = inside ? .5f : .18f; else if ( inside ) murmur = Sfx.Play( "murmur", .5f, .8f - done * .06f );
		if ( !on ) { Figure.Enabled = false; if ( y > -205 ) End(); return; }
		var d = MathF.Min( y + 74, -213 ); DarkBelow.WorldPosition = new Vector3( 6.5f, d, ShopPlayer.Ground( new Vector3( 0, d, 0 ) ) + 60 ); DarkBelow.WorldRotation = Rotation.FromYaw( 90 ); DarkAbove.WorldPosition = new Vector3( 6.5f, y - 72, ShopPlayer.Ground( new Vector3( 0, y - 72, 0 ) ) + 60 ); DarkAbove.WorldRotation = Rotation.FromYaw( -90 );
		if ( left > 0 && y > -264 )
		{
			// unbemerkt acht Stufen zurück nach oben
			left--; done++; Player.Shift( -Loop ); black = .14f; Text = Lore.Stairs[Math.Min( done, Lore.Stairs.Length ) - 1]; Hang( done ); Sfx.Play( done % 2 == 0 ? "slam" : "step1", done % 2 == 0 ? .45f : .6f, .7f ); return;
		}
		// zuletzt steht unten jemand
		if ( left == 0 && !isCat && !figureShown && done > 0 && y > -352 ) { figureShown = true; sinceFigure = 0; Figure.Image = $"textures/people/double{G.Run.DoubleStage}_base.png"; Figure.Size = G.Run.DoubleStage <= 2 ? new Vector2( 79, 79 ) : new Vector2( 40.5f, 81 ); }
		var there = figureShown && sinceFigure < 2.2f && y < -272; if ( Figure.Enabled && !there ) { black = .16f; Sfx.Play( "stinger", .3f, .7f ); Text = "Da war niemand. Da ist die Tür."; }
		Figure.Enabled = there; if ( there ) { Figure.WorldPosition = new Vector3( 6.5f + MathF.Sin( Time.Now * 31 ) * .3f, -224, 40 ); Figure.WorldRotation = Rotation.FromYaw( 90 ); Figure.Tint = new Color( .2f, .1f, .09f ); }
	}
}
