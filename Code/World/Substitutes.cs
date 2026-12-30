/// <summary>
/// Ersatz für die Modelle aus Half-Life 2. In der eigenen exe gibt es sie nicht (s&amp;box packt sie nicht ein, und sie
/// gehören Valve), genauso wenig bei jemandem ohne Half-Life 2. Dann baut das Spiel die Dinge selbst aus Quadern
/// und s&amp;box-Modellen. Sind die Originale da, passiert hier nichts.
/// </summary>
public static class Substitutes
{
	const string Hl2 = "mount://hl2/models/";
	/// <summary>Wie viele Modelle beim letzten Mal ersetzt wurden.</summary>
	public static int Count { get; private set; }

	/// <summary>force = auch ersetzen, wenn das Original da ist (zum Ansehen).</summary>
	public static void Apply( Scene scene, bool force = false )
	{
		Count = 0;
		foreach ( var r in scene.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).ToList() )
		{
			var path = r.Model?.Name ?? ""; if ( !path.StartsWith( Hl2 ) || !force && !r.Model.IsError ) continue;
			var name = path[(path.LastIndexOf( '/' ) + 1)..].Split( '.' )[0]; r.Enabled = false; Count++; Build( name, r.GameObject );
		}
		if ( Count > 0 ) Log.Info( $"Half-Life 2 fehlt: {Count} Modelle ersetzt." );
	}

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
		var m = Model.Load( $"models/{model}.vmdl" ); var k = height / m.Bounds.Size.z; var go = new GameObject( on, true, "Ersatz" ); go.LocalScale = k; go.LocalRotation = Rotation.Identity; go.LocalPosition = Vector3.Up * (bottom - m.Bounds.Mins.z * k);
		var r = go.Components.Create<ModelRenderer>(); r.Model = m; r.Tint = tint;
	}

	static void Build( string name, GameObject o )
	{
		switch ( name )
		{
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
