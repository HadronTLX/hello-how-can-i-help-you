/// <summary>
/// Ein Ding aus dem Laptop, das man danach wirklich sieht. Bild: textures/home/{Id}.png.
/// Pflanzen welken, das Puzzle wächst mit jeder Bestellung, die Tropfen sind am nächsten Tag leer.
/// </summary>
[Title( "Owned Prop" ), Category( "Laden" ), Icon( "redeem" )]
public sealed class OwnedProp : Component
{
	[Property] public string Thing { get; set; }
	[Property] public PngSprite Sprite { get; set; }
	/// <summary>Bei Dosen: die wievielte im Regal.</summary>
	[Property] public int Number { get; set; }
	/// <summary>Dreht sich zum Spieler, statt flach an der Wand zu bleiben.</summary>
	[Property] public bool Turns { get; set; } = true;

	protected override void OnUpdate()
	{
		var r = ShopGame.Current?.Run; if ( !Sprite.IsValid() ) return;
		Sprite.Enabled = r is not null && Thing switch { "suppe" => r.Soups >= Number, "futter" => r.CatHere && r.CatFood >= Number, "tropfen" => r.DropsHere, "puzzle" => r.Count( Thing ) > 0, _ => r.Owns( Thing ) };
		if ( !Sprite.Enabled ) return;
		var stage = Thing switch { "puzzle" => Math.Min( 3, r.Count( Thing ) - 1 ), "pflanze" => r.DaysOwned( Thing ) switch { < 2 => 0, < 4 => 1, _ => 2 }, _ => 0 };
		Sprite.Image = $"textures/home/{Thing}{(stage > 0 ? stage : "")}.png";
		if ( Turns && Scene.Camera.IsValid() ) Sprite.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (Sprite.WorldPosition - Scene.Camera.WorldPosition).WithZ( 0 ) ).Yaw() );
	}

	/// <summary>Was man dazu denkt, wenn man davorsteht.</summary>
	public static string Describe( string id, Run r ) => id switch
	{
		"radio" when r.Owns( id ) => "Das Radio. Es spielt leise. Zwischen den Liedern atmet jemand.",
		"pflanze" when r.Owns( id ) => r.DaysOwned( id ) switch { < 2 => "Die Pflanze. Sie haben ihr einen Namen gegeben und ihn gleich wieder vergessen.", < 4 => "Die Pflanze wird braun. Sie gießen sie. Daran liegt es nicht.", _ => "Die Pflanze ist tot. Sie stellen sie trotzdem jeden Morgen ins Licht." },
		"puzzle" when r.Count( id ) > 0 => r.Count( id ) switch { 1 => "1000 Teile Himmel. Sie haben mit dem Rand angefangen. Es gibt keinen Rand.", 2 => "Der Himmel wird größer. Manche Teile passen, obwohl sie es nicht sollten.", 3 => "Fast fertig. Jemand hat über Nacht weitergemacht.", _ => "Fertig, bis auf ein Teil. Durch das Loch sieht man die Wand. Die Wand sieht zurück." },
		_ => "",
	};
}

/// <summary>Die Ware im Regal hinten. Was jemand kauft, fehlt danach, bis Larry es auffüllt.</summary>
[Title( "Shelf Stock" ), Category( "Laden" ), Icon( "shelves" )]
public sealed class ShelfStock : Component
{
	[Property] public List<PngSprite> Items { get; set; } = new();
	readonly Dictionary<PngSprite, string> original = new(); readonly List<PngSprite> gaps = new();
	public int Gaps => gaps.Count;
	public PngSprite NextGap => gaps.FirstOrDefault( x => x.IsValid() );
	protected override void OnStart() { foreach ( var i in Items ) if ( i.IsValid() ) original[i] = i.Image; }

	/// <summary>Jemand nimmt die Ware mit an die Theke.</summary>
	public void Take( Product p )
	{
		var free = Items.Where( x => x.IsValid() && x.Enabled && original.GetValueOrDefault( x ) == p.Image ).ToList(); if ( free.Count == 0 ) return;
		var it = Game.Random.FromList( free ); it.Enabled = false; gaps.Add( it );
	}
	/// <summary>Eine Lücke füllen. Wer nicht weiß, was dorthin gehört, stellt Leber hin.</summary>
	public void Fill( PngSprite s, bool wrong ) { if ( !gaps.Remove( s ) || !s.IsValid() ) return; s.Image = wrong ? "textures/products/leber.png" : original.GetValueOrDefault( s, s.Image ); s.Enabled = true; }
	/// <summary>Neuer Tag. share = wie viel über Nacht aufgefüllt wurde.</summary>
	public void Morning( float share, bool wrong ) { foreach ( var g in gaps.ToList() ) if ( Game.Random.Float() < share ) Fill( g, wrong && Game.Random.Float() < .5f ); }
	public void Refill() { foreach ( var (s, img) in original ) if ( s.IsValid() ) { s.Image = img; s.Enabled = true; } gaps.Clear(); }
}
