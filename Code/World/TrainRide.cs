/// <summary>
/// Das Ende im Zug. Vor dem Fenster zieht die Stadt vorbei, jedes Haus so, wie man es hinterlassen hat.
/// Wer noch lebt, sitzt mit im Abteil. Wenn keiner mehr lebt, sitzt dort nur der Aktenkoffer.
/// </summary>
[Title( "Train Ride" ), Category( "Laden" ), Icon( "train" )]
public sealed class TrainRide : Component
{
	/// <summary>Abteil und alles davor, nur im Abspann eingeschaltet.</summary>
	[Property] public GameObject Root { get; set; }
	[Property] public List<PngSprite> Houses { get; set; } = new();
	[Property] public List<PngSprite> Seats { get; set; } = new();
	[Property] public PngSprite Larry { get; set; }
	[Property] public PngSprite Cat { get; set; }
	[Property] public PngSprite Waving { get; set; }
	[Property] public SkyBox2D Sky { get; set; }
	[Property] public Vector3 Eye { get; set; } = new( -28, -42, 50 );
	[Property] public float Spacing { get; set; } = 250;

	public bool Riding { get; private set; }
	public bool Finished => Riding && line >= lines.Count;
	ShopGame G => ShopGame.Current;
	readonly List<string> lines = new(); int line; TimeSince since, sinceLine; Vector2 look; SoundHandle noise; float way, speed;

	public void Begin( Run r )
	{
		Riding = true; Root.Enabled = true; since = 0; way = speed = 0; line = -1; look = 0; lines.Clear(); lines.AddRange( Texts( r ) ); noise = Sfx.Play( "train", .5f );
		var ids = Town.Homes.Keys.Append( "larry" ).OrderBy( x => x == "larry" ? "zz" : Town.Of( x ).Address ).ToList();
		for ( var i = 0; i < Houses.Count; i++ ) { var id = ids[i % ids.Count]; var st = id == "larry" ? r.LarryHouse : r.HouseOf( id ); Houses[i].Image = $"textures/houses/{id}_{st switch { HomeState.Cold => "cold", HomeState.Dark => "dark", _ => "lit" }}.png"; }
		var alive = r.CityEmpty ? new List<Person>() : People.All.Where( x => !r.Gone.Contains( x.Id ) && !r.IsReplaced( x.Id ) ).OrderByDescending( x => r.TrustLevel( x.Id ) ).ToList();
		for ( var i = 0; i < Seats.Count; i++ ) { Seats[i].Enabled = i < alive.Count; if ( i < alive.Count ) Seats[i].Image = alive[i].Image( "base" ); }
		Larry.Enabled = r.LarryAlive; Larry.Image = "textures/people/larrysit_base.png"; Cat.Enabled = r.CatHere; Cat.Image = r.LarryAlive ? "textures/world/gisela_sleep.png" : "textures/world/gisela_sit.png"; Cat.WorldPosition = Root.WorldPosition + (r.LarryAlive ? new Vector3( 6, 40, 51 ) : new Vector3( 27, 45, 43 )); Next();
	}
	public void End() { if ( !Riding && !Root.Enabled ) return; Riding = false; Root.Enabled = false; noise?.Stop( 1 ); noise = null; }

	/// <summary>Nächster Satz. Nach dem letzten kommt die Abrechnung.</summary>
	public void Next() { if ( !Riding || line >= 0 && sinceLine < .4f ) return; line++; sinceLine = 0; if ( line < lines.Count ) G.Say( "", "", lines[line] ); }

	static IEnumerable<string> Texts( Run r )
	{
		var alive = People.All.Where( x => !r.Gone.Contains( x.Id ) && !r.IsReplaced( x.Id ) ).OrderByDescending( x => r.TrustLevel( x.Id ) ).Select( x => x.Name ).ToList();
		if ( r.CityEmpty )
		{
			yield return "Sechs Uhr zehn. Gleis eins. Auf dem Bahnsteig steht niemand. Der Zug hält trotzdem genau vor Ihnen.";
			yield return "Sie haben den Aktenkoffer genommen. Er ist leer. Aber man steigt nicht mit leeren Händen in einen Zug.";
			yield return "Hafengasse. Kirchberg. Lindenstraße. Nordring. Sie sprechen die Namen an den Klingeln mit. Es antwortet kein Licht.";
			yield return r.Innocents >= 4 ? $"{r.Innocents} von ihnen waren Menschen, und Sie haben sie holen lassen. Sie waren sich so sicher. Sie waren sich jedes Mal so sicher."
				: r.Fed >= 5 ? "Sie haben die Falschen satt gemacht, und die haben sich den Rest geholt. Es war immer gutes Trinkgeld." : "Sie haben fast alle erkannt. Es hat nicht gereicht. Es kam jede Nacht einer nach, und jeden Morgen fehlte einer mehr.";
			if ( r.CatHere && !r.LarryAlive ) yield return Gisela.TrainAlone;
			if ( r.LarryAlive ) yield return "Larry sitzt gegenüber und schaut hinaus. 'Vielleicht sind sie ja wirklich nur im Urlaub', sagt er. Er sieht Sie dabei an. Sie nicken." + (r.CatHere ? " Gisela schläft in seinen Armen." : "");
			else if ( r.CalledForLarry ) yield return "In Ihrer Manteltasche ist ein Beutel Kakao. Einer muss ja.";
			yield return "Sie kennen diesen Film. Der Mann am Fenster. Sie haben nie verstanden, warum er nicht traurig aussieht. Es ist nur keiner mehr da, vor dem man es zeigen könnte.";
			yield return "Am letzten Haus steht einer im grünen Kittel und winkt. Er hat schon aufgeschlossen.";
			yield break;
		}
		yield return "Sechs Uhr zehn. Gleis eins. Sie sind nicht allein auf dem Bahnsteig.";
		yield return $"{string.Join( ", ", alive.Take( 3 ) )}{(alive.Count > 3 ? $" und {alive.Count - 3} andere" : "")}. Keiner hat Gepäck. Alle haben eine Tüte aus Ihrem Laden dabei.";
		yield return "Draußen ziehen die Häuser vorbei. Bei jedem dunklen sagt jemand leise einen Namen. Sie kennen sie alle. Sie wissen, was jeder gekauft hat.";
		if ( r.LarryAlive ) yield return r.LarryStays ? "Larry hält den Platz neben sich frei. 'Fenster oder Gang?', fragt er. Er weiß noch, dass Sie Nein gesagt haben. Er wird es nie wieder erwähnen und nie vergessen." : "Larry verteilt Kakao. Er hat genau einen Becher zu viel gemacht. Er stellt ihn ans Fenster.";
		else if ( r.CatHere ) yield return Gisela.TrainAlone; else if ( r.CalledForLarry ) yield return "Der Platz gegenüber bleibt leer. Niemand hat gefragt. Alle haben sich einfach woanders hingesetzt.";
		if ( r.CatHere && r.LarryAlive ) yield return Gisela.TrainLarry;
		yield return r.Innocents > 0 ? $"Niemand spricht über die {(r.Innocents == 1 ? "eine Person" : r.Innocents + " Leute")}, bei denen Sie sich geirrt haben. Man lässt Ihnen einen Platz frei. Zwischen sich und Ihnen." : "Jemand fragt nach Ihrem Namen. Nicht nach der Kasse, nach Ihrem Namen. Dann wartet er. Auch wenn es dauert.";
		yield return "Am letzten Haus steht einer im grünen Kittel und winkt. Alle winken zurück. Sie auch. Sie sind höflich.";
	}

	protected override void OnUpdate()
	{
		if ( !Root.IsValid() ) return; if ( !Riding ) { if ( Root.Enabled ) Root.Enabled = false; return; }
		if ( noise is null || !noise.IsValid() || noise.IsStopped ) noise = Sfx.Play( "train", .5f );
		var o = Root.WorldPosition; speed = MathX.Lerp( speed, line >= lines.Count - 1 ? 38 : 170, Time.Delta * (line >= lines.Count - 1 ? 2 : .3f) ); way += Time.Delta * speed;
		for ( var i = 0; i < Houses.Count; i++ ) Houses[i].WorldPosition = o + new Vector3( 330 + (i % 3) * 26, 330 + i * Spacing - way, 128 );
		Waving.WorldPosition = o + new Vector3( 230, 330 + Houses.Count * Spacing - way, 34 ); Waving.WorldRotation = Rotation.FromRoll( MathF.Sin( Time.Now * 3 ) * 5 );
		// zum Schluss wird langsamer erzählt als gefahren: Beim letzten Satz ist der Winkende da
		if ( line == lines.Count - 1 && sinceLine < 1 ) way = MathF.Max( way, Houses.Count * Spacing - 40 );
		var cam = G.Camera; var m = ShopPlayer.MouseOffset(); look = Vector2.Lerp( look, m, Time.Delta * 1.5f ); var jolt = MathF.Sin( Time.Now * 6.28f ) * .25f + MathF.Sin( Time.Now * 17 ) * .08f;
		cam.WorldPosition = o + Eye + Vector3.Up * jolt; cam.WorldRotation = new Angles( 2 + look.y * 10, 37 - look.x * 26, MathF.Sin( Time.Now * 1.1f ) * .5f ).ToRotation(); cam.FieldOfView = 76;
		foreach ( var s in Seats.Append( Larry ).Append( Cat ) ) if ( s.IsValid() && s.Enabled ) s.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (s.WorldPosition - cam.WorldPosition).WithZ( 0 ) ).Yaw() );
		if ( Sky.IsValid() ) Sky.Tint = Color.Lerp( new Color( .3f, .3f, .42f ), new Color( 1.5f, .95f, .75f ), MathX.Clamp( since / 40, 0, 1 ) );
		if ( sinceLine > 11 ) Next();
	}
}
