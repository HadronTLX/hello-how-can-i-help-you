/// <summary>
/// Quader mit einem s&amp;box-Material, das sich im Raum wiederholt statt sich zu dehnen.
/// Für Wände, Boden, Türrahmen und Glasscheiben.
/// </summary>
[Title( "Room Box" ), Category( "Laden" ), Icon( "crop_square" )]
public sealed class RoomBox : Component, Component.ExecuteInEditor
{
	[Property] public Vector3 Size { get; set; } = new( 100, 100, 4 );
	[Property] public Material Material { get; set; }
	[Property] public float UnitsPerTile { get; set; } = 128;
	[Property] public Color Tint { get; set; } = Color.White;

	ModelRenderer renderer;
	protected override void OnEnabled() => Build();
	protected override void OnValidate() { if ( Active ) Build(); }
	protected override void OnDisabled() { if ( renderer.IsValid() ) renderer.Destroy(); renderer = null; }

	/// <summary>Farbe ändern, ohne das Mesh neu zu bauen.</summary>
	public void SetTint( Color c ) { Tint = c; if ( renderer.IsValid() ) renderer.Tint = c; }

	void Build()
	{
		if ( Material is null ) return;
		var verts = new List<SimpleVertex>(); var idx = new List<int>(); var h = Size * .5f;
		foreach ( var n in new[] { Vector3.Forward, Vector3.Backward, Vector3.Left, Vector3.Right, Vector3.Up, Vector3.Down } )
		{
			var u = MathF.Abs( n.z ) > .5f ? Vector3.Forward : Vector3.Up.Cross( n ); var v = n.Cross( u ); var at = verts.Count;
			foreach ( var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) } )
			{
				var p = (n + u * a + v * b) * h;
				verts.Add( new SimpleVertex( p, n, u, new Vector2( p.Dot( u ), -p.Dot( v ) ) / UnitsPerTile ) );
			}
			idx.AddRange( new[] { at, at + 1, at + 2, at, at + 2, at + 3 } );
		}
		var mesh = new Mesh( Material );
		mesh.CreateVertexBuffer( verts.Count, verts );
		mesh.CreateIndexBuffer( idx.Count, idx );
		mesh.Bounds = new BBox( -h, h );
		if ( !renderer.IsValid() ) { renderer = Components.Create<ModelRenderer>(); renderer.Flags |= ComponentFlags.NotSaved | ComponentFlags.Hidden; }
		renderer.Model = Model.Builder.AddMesh( mesh ).Create(); renderer.Tint = Tint;
	}
}
