/// <summary>
/// Ersatz für Modelle, die auf einem Rechner fehlen: Half-Life 2 ist nicht installiert (oder es ist die eigene exe, dort
/// gibt es diese Modelle nie, sie gehören Valve), oder s&amp;box hat die Cloud-Modelle noch nicht heruntergeladen.
/// Dann baut das Spiel die Dinge selbst aus Quadern und s&amp;box-Modellen, auch im Editor. Sind die Originale da,
/// passiert nichts. Kommen sie später an, verschwindet der Ersatz wieder.
/// </summary>
public static class Substitutes
{
	sealed record Swap( ModelRenderer Renderer, string Path, GameObject Root );
	static readonly Dictionary<Scene, List<Swap>> swaps = new();

	/// <summary>Was fehlt, für das Hauptmenü. Leer, wenn alles da ist.</summary>
	public static string Note( Scene scene )
	{
		if ( Application.IsStandalone || !swaps.TryGetValue( scene, out var l ) || l.Count == 0 ) return "";
		var hl2 = l.Any( x => IsHl2( x.Path ) ); var cloud = l.Any( x => !IsHl2( x.Path ) );
		return (hl2 ? "Half-Life 2 nicht gefunden. Das Spiel benutzt eigene Modelle. " : "") + (cloud ? "Einige Modelle von s&box fehlen noch. Bitte online bleiben, sie werden geladen." : "");
	}
	static bool IsHl2( string path ) => path.StartsWith( "mount:" );
	public static int Count( Scene scene ) => swaps.TryGetValue( scene, out var l ) ? l.Count : 0;

	/// <summary>Fehlende Modelle suchen und ersetzen. force = auch ersetzen, wenn das Original da ist (zum Ansehen).</summary>
	public static void Check( Scene scene, bool force = false )
	{
		foreach ( var gone in swaps.Keys.Where( x => !x.IsValid() ).ToList() ) swaps.Remove( gone );
		if ( !swaps.TryGetValue( scene, out var list ) ) swaps[scene] = list = new();
		list.RemoveAll( x => !x.Renderer.IsValid() ); var before = list.Count;
		foreach ( var r in scene.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).ToList() )
		{
			if ( r.Model is not { } m || !m.IsError && !(force && Known( m.Name )) || list.Any( x => x.Renderer == r ) ) continue;
			// NotSaved: Der Ersatz darf nie in der Szenendatei landen
			var root = new GameObject( r.GameObject, true, "Ersatz" ); root.Flags |= GameObjectFlags.NotSaved | GameObjectFlags.Hidden; root.LocalPosition = 0; root.LocalRotation = Rotation.Identity; root.LocalScale = 1;
			list.Add( new( r, m.Name, root ) ); Build( Short( m.Name ), root );
		}
		if ( list.Count > before ) Log.Info( $"{list.Count - before} Modelle fehlen und sind ersetzt: {string.Join( ", ", list.Skip( before ).Select( x => Short( x.Path ) ).Distinct() )}" );
		Hide( scene );
	}

	/// <summary>Das ERROR-Modell unsichtbar machen, ohne die Szene zu verändern. Jeden Frame, sonst taucht es wieder auf.</summary>
	public static void Hide( Scene scene )
	{
		if ( !swaps.TryGetValue( scene, out var list ) ) return;
		foreach ( var x in list ) if ( x.Renderer.IsValid() && x.Renderer.SceneObject is { } o && o.IsValid() ) o.RenderingEnabled = false;
	}

	/// <summary>Sind die Originale inzwischen da? Dann den Ersatz wegräumen.</summary>
	public static void Retry( Scene scene )
	{
		if ( !swaps.TryGetValue( scene, out var list ) ) return;
		foreach ( var g in list.Where( x => x.Renderer.IsValid() ).GroupBy( x => x.Path ).ToList() )
		{
			var m = Model.Load( g.Key ); if ( m is null || m.IsError ) continue;
			foreach ( var x in g.ToList() ) { x.Renderer.Model = m; if ( x.Renderer.SceneObject is { } o && o.IsValid() ) o.RenderingEnabled = true; if ( x.Root.IsValid() ) x.Root.Destroy(); list.Remove( x ); }
			Log.Info( $"Modell ist jetzt da: {g.Key}" );
		}
	}

	static string Short( string path ) => path[(path.LastIndexOf( '/' ) + 1)..].Split( '.' )[0];
	static bool Known( string path ) => path.StartsWith( "mount:" ) || path.Contains( "rust_props/" ) || path.Contains( "vista/" ) || path.Contains( "sbox_props/" ) || path.Contains( "terraced_houses/" );

	static readonly Color Card = new( .55f, .42f, .28f ), Steel = new( .5f, .52f, .5f ), Dark = new( .12f, .12f, .13f );
	static Material Wood => Material.Load( "materials/sbox/trimsheets/wood/wood_trim_polished.vmat" );
	static Material Metal => Material.Load( "materials/sbox/trimsheets/metal/metal_trim_galvanized.vmat" );
	static Material Plain => Material.Load( "materials/sbox/wall/plaster_b.vmat" );

	static void Box( GameObject on, Vector3 at, Vector3 size, Material m, Color tint, float tile = 64 )
	{
		var go = new GameObject( on, false, "Ersatz" ); go.LocalPosition = at; go.LocalRotation = Rotation.Identity; go.LocalScale = 1;
		var b = go.Components.Create<RoomBox>(); b.Size = size; b.Material = m; b.UnitsPerTile = tile; b.Tint = tint; go.Enabled = true;
	}
	/// <summary>s&amp;box-Modell in die Höhe des Originals bringen, Unterkante bei bottom.</summary>
	static void Prop( GameObject on, string model, float bottom, float height, Color tint )
	{
		var m = Model.Load( $"models/{model}.vmdl" ); if ( m.IsError ) { Box( on, Vector3.Up * (bottom + height * .4f), new( height * .36f, height * .36f, height * .8f ), Plain, new( .35f, .3f, .2f ) ); Box( on, Vector3.Up * (bottom + height * .9f), new( height * .16f, height * .16f, height * .2f ), Plain, Dark ); return; }
		var k = height / m.Bounds.Size.z; var go = new GameObject( on, true, "Ersatz" ); go.LocalScale = k; go.LocalRotation = Rotation.Identity; go.LocalPosition = Vector3.Up * (bottom - m.Bounds.Mins.z * k);
		var r = go.Components.Create<ModelRenderer>(); r.Model = m; r.Tint = tint;
	}

	static Material Brick => Material.Load( "materials/sbox/wall/concrete_rough_a.vmat" );
	static void House( GameObject o, float x, float y, float z ) { Box( o, Vector3.Up * z * .5f, new( x, y, z ), Brick, new( .2f, .2f, .23f ), 900 ); Box( o, Vector3.Up * (z + 40), new( x * .5f, y * .5f, 90 ), Brick, new( .14f, .14f, .16f ), 900 ); }

	static void Build( string name, GameObject o )
	{
		switch ( name )
		{
			// ---- Cloud-Modelle von s&box
			case "supermarket_shelves_a":
				Box( o, new( 0, 2.2f, 50 ), new( 120, 2, 100 ), Metal, new( .72f, .74f, .7f ), 48 );
				foreach ( var z in new[] { 5f, 24, 42, 60, 79 } ) Box( o, new( 0, 14.6f, z ), new( 119, 26, 1.4f ), Metal, new( .85f, .87f, .83f ), 48 );
				foreach ( var x in new[] { -59.4f, 59.4f } ) Box( o, new( x, 8, 50 ), new( 1.2f, 13, 100 ), Metal, Steel, 48 );
				break;
			case "supermarket_counter_a": Box( o, new( 0, 0, 19 ), new( 80, 38, 38 ), Wood, new( .62f, .56f, .46f ) ); Box( o, new( 0, 0, 39 ), new( 80.2f, 42, 2 ), Metal, new( .3f, .31f, .33f ) ); break;
			case "supermarket_magazine_stand_a":
				Box( o, new( 2, 0, 44 ), new( 2, 31, 88 ), Metal, Steel );
				for ( var n = 0; n < 5; n++ ) { Box( o, new( 15 - n * 2.4f, 0, 10 + n * 16 ), new( 8, 31, 1 ), Metal, Steel ); Box( o, new( 18 - n * 2.4f, 0, 13 + n * 16 ), new( .8f, 30, 6 ), Plain, n % 2 == 0 ? new( .5f, .2f, .16f ) : new( .2f, .3f, .42f ) ); }
				break;
			case "beer_bottle": Box( o, new( 0, 0, 2.8f ), new( 2.3f, 2.3f, 5.6f ), Plain, new( .3f, .18f, .08f ) ); Box( o, new( 0, 0, 7.3f ), new( 1, 1, 3.4f ), Plain, new( .3f, .18f, .08f ) ); Box( o, new( 0, 0, 2.8f ), new( 2.4f, 2.4f, 2.4f ), Plain, new( .8f, .76f, .62f ) ); break;
			case "street_lamp_short": Box( o, new( 0, 0, 142 ), new( 7, 7, 285 ), Metal, Dark ); Box( o, new( 46, 0, 284 ), new( 94, 4, 4 ), Metal, Dark ); Box( o, new( 84, 0, 281 ), new( 28, 11, 5 ), Metal, Steel ); break;
			case "terrace_houses_03": Box( o, new( 18, 0, 200 ), new( 800, 1873, 400 ), Brick, new( .5f, .34f, .28f ), 256 ); Box( o, new( 18, 0, 420 ), new( 840, 1873, 40 ), Brick, new( .2f, .19f, .2f ), 256 ); foreach ( var y in new[] { -700f, -230, 240, 710 } ) Box( o, new( 18, y, 476 ), new( 60, 90, 80 ), Brick, new( .42f, .28f, .24f ), 128 ); break;
			case "vista_tower_01": House( o, 515, 515, 6305 ); break;
			case "vista_tower_02": House( o, 1300, 1900, 3920 ); break;
			case "vista_tower_03": case "vista_tower_05": House( o, 2040, 2040, 4100 ); break;
			case "vista_tower_04": House( o, 1870, 1250, 5256 ); break;
			case "vista_flat_01": House( o, 1920, 1216, 2496 ); break;
			case "vista_flat_02": House( o, 1152, 1856, 2304 ); break;
			case "vista_flat_03": House( o, 1280, 1376, 2448 ); break;
			// ---- Half-Life 2
			case "popcan01a": Prop( o, "sbox/kitchen/cola_can/cola_can", -3.7f, 7.3f, Color.White ); break;
			case "garbage_metalcan001a": Prop( o, "sbox/kitchen/packaged_food/can_long", -3.9f, 8, Color.White ); break;
			case "metal_paintcan001a": Prop( o, "sbox/kitchen/packaged_food/can_long", -6.8f, 13.4f, new( .8f, .75f, .7f ) ); break;
			case "garbage_glassbottle001a": case "garbage_glassbottle003a": Prop( o, "sbox_props/beer_bottle/beer_bottle", -8.5f, 16.2f, Color.White ); break;
			case "garbage_plasticbottle003a": Prop( o, "sbox_props/beer_bottle/beer_bottle", -11.1f, 21, new( .75f, .9f, 1 ) ); break;
			case "garbage_milkcarton002a": Box( o, new( 0, 0, -1.4f ), new( 6.4f, 6, 14.2f ), Plain, new( .86f, .87f, .84f ) ); Box( o, new( 0, 0, 6.9f ), new( 1, 6, 2.6f ), Plain, new( .3f, .42f, .62f ) ); Box( o, new( 0, 0, -1 ), new( 6.6f, 6.2f, 4 ), Plain, new( .3f, .42f, .62f ) ); break;
			case "garbage_takeoutcarton001a": Box( o, new( 0, 0, -.6f ), new( 7, 6.6f, 10.2f ), Plain, new( .82f, .76f, .66f ) ); Box( o, new( 0, 0, 0 ), new( 7.2f, 6.8f, 3 ), Plain, new( .62f, .2f, .15f ) ); break;
			case "cardboard_box004a": Box( o, 0, new( 12.4f, 11.2f, 8.6f ), Plain, Card ); break;
			case "cardboard_box001a": case "cardboard_box002a": Box( o, 0, new( 32.8f, 39.2f, 24.4f ), Plain, Card ); Box( o, new( 0, 0, 12.3f ), new( 33, 4, .4f ), Plain, new( .7f, .62f, .46f ) ); break;
			case "wood_crate001a":
				Box( o, 0, new( 37, 37, 37 ), Wood, new( .6f, .5f, .38f ) );
				foreach ( var x in new[] { -18.4f, 18.4f } ) foreach ( var y in new[] { -18.4f, 18.4f } ) Box( o, new( x, y, 0 ), new( 3.6f, 3.6f, 40 ), Wood, new( .5f, .4f, .3f ) );
				break;
			case "tv_monitor01":
				// Gehäuse hinten, Rahmen vorn: Dazwischen sitzt der eigene Bildschirm
				Box( o, new( -1.8f, 0, 0 ), new( 11, 21, 15.6f ), Metal, Dark );
				foreach ( var z in new[] { -7.6f, 7.6f } ) Box( o, new( 5.2f, 0, z ), new( 3.6f, 22.4f, 1.4f ), Metal, new( .2f, .2f, .2f ) );
				foreach ( var y in new[] { -10.6f, 10.6f } ) Box( o, new( 5.2f, y, 0 ), new( 3.6f, 1.3f, 16.4f ), Metal, new( .2f, .2f, .2f ) );
				break;
			case "vendingmachinesoda01a":
				Box( o, 0, new( 42, 52, 96.4f ), Metal, new( .5f, .1f, .08f ), 128 ); Box( o, new( 21.2f, 5, 10 ), new( 1.2f, 34, 62 ), Plain, new( .82f, .8f, .7f ) );
				Box( o, new( 21.4f, -19, 12 ), new( 1.4f, 7, 26 ), Metal, Dark ); Box( o, new( 21.4f, 4, -34 ), new( 1.4f, 30, 11 ), Metal, Dark ); break;
			case "clock01": Box( o, new( 0, 0, 1.4f ), new( 15.4f, 15.4f, 2.6f ), Metal, Dark ); Box( o, new( 0, 0, 2.9f ), new( 13.2f, 13.2f, .6f ), Plain, new( .85f, .83f, .75f ) ); Box( o, new( 2.2f, 0, 3.4f ), new( 5, .8f, .3f ), Plain, Dark ); Box( o, new( 0, 2.2f, 3.4f ), new( .6f, 6, .3f ), Plain, Dark ); break;
			case "w_357":
				Box( o, new( 8.5f, 0, 2.9f ), new( 11, 1.1f, 1.3f ), Metal, Steel, 24 ); Box( o, new( 2.6f, 0, 2.2f ), new( 3.6f, 2.4f, 2.6f ), Metal, Steel, 24 ); Box( o, new( .4f, 0, 2.4f ), new( 3, 1.3f, 3 ), Metal, Steel, 24 );
				Box( o, new( -.6f, 0, -1.6f ), new( 2, 1.4f, 5.4f ), Wood, new( .42f, .26f, .16f ), 24 ); break;
			case "briefcase001a": Box( o, new( 0, 0, -1.2f ), new( 19.4f, 6.2f, 15 ), Plain, new( .16f, .11f, .08f ) ); Box( o, new( 0, 0, 7.8f ), new( 6.4f, 1.2f, 1.1f ), Plain, Dark ); foreach ( var x in new[] { -2.8f, 2.8f } ) Box( o, new( x, 0, 7 ), new( .9f, 1.2f, 1.6f ), Metal, Steel ); break;
			case "traincar_seats001":
				Box( o, new( 1.5f, 0, 13 ), new( 25, 117, 7 ), Plain, new( .3f, .34f, .26f ) ); Box( o, new( -11, 0, 31 ), new( 5.6f, 117, 32 ), Plain, new( .3f, .34f, .26f ) );
				foreach ( var y in new[] { -56f, 0, 56 } ) Box( o, new( 0, y, 5 ), new( 23, 3, 10 ), Metal, Steel );
				break;
			case "traincar_rack001": foreach ( var x in new[] { -9f, -3, 3, 9 } ) Box( o, new( x + 2, 0, -1 ), new( 1, 121, 1 ), Metal, Steel ); foreach ( var y in new[] { -58f, 0, 58 } ) Box( o, new( 2, y, -2 ), new( 24, 1.4f, 1.4f ), Metal, Steel ); break;
		}
	}
}

/// <summary>Sucht in jeder Szene nach fehlenden Modellen, im Spiel und im Editor.</summary>
public sealed class SubstituteSystem : GameObjectSystem<SubstituteSystem>
{
	RealTimeUntil check = 0, retry = 10; RealTimeSince born = 0;
	public SubstituteSystem( Scene scene ) : base( scene ) => Listen( Stage.FinishUpdate, 100, Tick, "Ersatz fuer fehlende Modelle" );
	void Tick()
	{
		if ( check ) { check = 2; Substitutes.Check( Scene ); } else Substitutes.Hide( Scene );
		// Downloads kommen in den ersten Minuten an. In der exe gibt es keine.
		if ( retry && born < 900 && !Application.IsStandalone ) { retry = 10; Substitutes.Retry( Scene ); }
	}
}
