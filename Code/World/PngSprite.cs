/// <summary>
/// Stellt eine PNG als flache Karte in die 3D-Welt. Zum Austauschen der Grafik
/// reicht es, die Datei unter Assets/textures zu ersetzen.
/// </summary>
[Title( "PNG Sprite" ), Category( "Laden" ), Icon( "image" )]
public sealed class PngSprite : Component, Component.ExecuteInEditor
{
	string image; Vector2 size = 50; Color tint = Color.White;
	[Property, ImageAssetPath] public string Image { get => image; set { if ( image == value ) return; image = value; Apply(); } }
	[Property] public Vector2 Size { get => size; set { size = value; Apply(); } }
	[Property] public Color Tint { get => tint; set { tint = value; if ( sprite.IsValid() ) sprite.Color = value; } }
	/// <summary>Vom Licht im Laden beleuchtet?</summary>
	[Property] public bool Lit { get; set; }

	SpriteRenderer sprite;
	protected override void OnEnabled()
	{
		sprite = Components.Get<SpriteRenderer>( FindMode.EverythingInSelf );
		if ( !sprite.IsValid() ) { sprite = Components.Create<SpriteRenderer>(); sprite.Flags |= ComponentFlags.NotSaved | ComponentFlags.Hidden; }
		sprite.Enabled = true; Apply();
	}
	protected override void OnDisabled() { if ( sprite.IsValid() ) sprite.Enabled = false; }

	void Apply()
	{
		if ( !sprite.IsValid() || string.IsNullOrEmpty( image ) ) return;
		var tex = Texture.Load( image );
		if ( tex is null ) return;
		sprite.Sprite = Sprite.FromTexture( tex );
		// SpriteRenderer staucht die kürzere Seite selbst nach Seitenverhältnis, das rechnen wir heraus
		var aspect = tex.Width / (float)Math.Max( 1, tex.Height );
		sprite.Size = aspect >= 1 ? new Vector2( size.x, size.y * aspect ) : new Vector2( size.x / aspect, size.y );
		 sprite.Color = tint; sprite.Lighting = Lit; sprite.Shadows = false;
		sprite.Billboard = SpriteRenderer.BillboardMode.None;
		sprite.TextureFilter = Sandbox.Rendering.FilterMode.Point;
		// alle PNGs haben harte Kanten: opak zeichnen, dann stimmt die Tiefe
		sprite.Opaque = true; sprite.AlphaCutoff = .5f; sprite.FlipHorizontal = true; sprite.FogStrength = 0;
	}
}
