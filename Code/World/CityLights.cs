/// <summary>
/// Beleuchtete Fenster der Skyline. Je satter die Skinwalker, desto mehr Fenster bleiben dunkel.
/// Jedes Kind mit einem ModelRenderer ist ein Haus.
/// </summary>
[Title( "City Lights" ), Category( "Laden" ), Icon( "location_city" )]
public sealed class CityLights : Component
{
	[Property] public Material Material { get; set; }
	[Property] public float Density { get; set; } = .16f;
	ModelRenderer renderer; float shown = -1;

	protected override void OnStart() { if ( shown < 0 ) SetLit( 1 ); }

	/// <summary>1 = Stadt lebt, 0 = alles dunkel.</summary>
	public void SetLit( float lit )
	{
		lit = MathX.Clamp( lit, 0, 1 ); if ( MathF.Abs( lit - shown ) < .01f || Material is null ) return;
		shown = lit; var verts = new List<SimpleVertex>(); var idx = new List<int>(); var rng = new Random( 77 ); var all = BBox.FromPositionAndSize( 0, 20 );
		foreach ( var house in GameObject.Children )
		{
			var r = house.Components.Get<ModelRenderer>(); if ( !r.IsValid() || r == renderer ) continue;
			var b = r.Bounds; var x = b.Maxs.x + 6;   // Seite zum Laden
			for ( var z = b.Mins.z + b.Size.z * .06f; z < b.Maxs.z - b.Size.z * .1f; z += 44 )
				for ( var y = b.Mins.y + b.Size.y * .12f; y < b.Maxs.y - b.Size.y * .12f; y += 38 )
				{
					// beide Würfe immer ziehen, damit beim Verdunkeln dieselben Fenster übrig bleiben
					var on = rng.NextDouble() < Density; var stays = rng.NextDouble() < lit;
					if ( !on || !stays ) continue;
					var at = verts.Count; var p = new Vector3( x, y, z ) - WorldPosition;
					foreach ( var (a, c) in new[] { (0, 0), (17, 0), (17, 23), (0, 23) } ) verts.Add( new SimpleVertex( p + new Vector3( 0, a, c ), Vector3.Forward, Vector3.Left, new Vector2( a / 17f, c / 23f ) ) );
					idx.AddRange( new[] { at, at + 1, at + 2, at, at + 2, at + 3 } ); all = all.AddPoint( p );
				}
		}
		if ( !renderer.IsValid() ) { renderer = Components.Create<ModelRenderer>(); renderer.Flags |= ComponentFlags.NotSaved | ComponentFlags.Hidden; renderer.Tint = new Color( 1f, .72f, .36f ); }
		renderer.Enabled = verts.Count > 0; if ( verts.Count == 0 ) return;
		var mesh = new Mesh( Material ); mesh.CreateVertexBuffer( verts.Count, verts ); mesh.CreateIndexBuffer( idx.Count, idx ); mesh.Bounds = all;
		renderer.Model = Model.Builder.AddMesh( mesh ).Create();
	}
}
