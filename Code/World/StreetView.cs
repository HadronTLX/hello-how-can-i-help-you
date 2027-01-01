/// <summary>Haus eines Bewohners. Das Bild wechselt mit dem, was darin wohnt.</summary>
[Title( "House Card" ), Category( "Laden" ), Icon( "home" )]
public sealed class HouseCard : Component
{
	/// <summary>Personen-Id, "larry" oder ein leeres Haus.</summary>
	[Property] public string House { get; set; }
	/// <summary>Fester Zustand für Häuser ohne Bewohner im Spiel (empty, cold).</summary>
	[Property] public string Fixed { get; set; } = "";
	/// <summary>Was man über ein festes Haus sagen kann.</summary>
	[Property, TextArea] public string About { get; set; } = "";
	[Property] public PngSprite Sprite { get; set; }
	public Vector3 Door => WorldPosition;
}

/// <summary>Taucht auf (oder verschwindet), sobald die Stadt weit genug zerfallen ist.</summary>
[Title( "Decay Item" ), Category( "Laden" ), Icon( "delete_sweep" )]
public sealed class DecayItem : Component
{
	[Property, Range( 0, 1 )] public float From { get; set; }
	[Property, Range( 0, 2 )] public float Until { get; set; } = 2;
}

/// <summary>
/// Leben und Sterben draußen: Häuser, Passanten, Autos, Laternen, Müll, Rauch.
/// Es laufen nur Leute herum, die es im Spiel wirklich gibt. Wer abgeholt wurde, fehlt.
/// </summary>
[Title( "Street View" ), Category( "Laden" ), Icon( "holiday_village" )]
public sealed class StreetView : Component
{
	[Property] public List<HouseCard> Houses { get; set; } = new();
	[Property] public List<PointLight> Lamps { get; set; } = new();
	[Property] public List<PngSprite> Pedestrians { get; set; } = new();
	[Property] public PngSprite Taxi { get; set; }
	[Property] public PngSprite Van { get; set; }
	[Property] public PngSprite Truck { get; set; }
	[Property] public PngSprite Anton { get; set; }
	[Property] public PngSprite Barrel { get; set; }
	[Property] public PointLight Fire { get; set; }
	[Property] public SkyBox2D Sky { get; set; }
	/// <summary>Bordstein: x der Gehwege, z des Bodens, halbe Länge der Straße.</summary>
	[Property] public Vector3 Near { get; set; } = new( -330, 0, -150 );
	[Property] public Vector3 Far { get; set; } = new( -700, 0, -150 );
	[Property] public float HalfLength { get; set; } = 1250;
	[Property] public float RoadX { get; set; } = -520;

	sealed class Walker { public Person P; public float Y, Speed, Phase; public bool Far; }
	readonly Dictionary<PngSprite, Walker> walkers = new(); readonly Dictionary<PointLight, Color> lampColor = new(); List<DecayItem> decay = new(); TimeSince refresh = 100; float shownDecay = -1; float taxiY = 900, vanY = -300;
	ShopGame G => ShopGame.Current; Run R => G?.Run;

	protected override void OnStart() { foreach ( var l in Lamps ) lampColor[l] = l.LightColor; decay = Scene.GetAllComponents<DecayItem>().ToList(); foreach ( var d in Scene.GetAllObjects( false ).Select( x => x.Components.Get<DecayItem>( FindMode.EverythingInSelf ) ) ) if ( d.IsValid() && !decay.Contains( d ) ) decay.Add( d ); }

	static string Look( HomeState s ) => s switch { HomeState.Cold => "cold", HomeState.Dark => "dark", _ => "lit" };
	public HomeState StateOf( string id ) => R is null ? HomeState.Lit : id == "larry" ? R.LarryHouse : R.HouseOf( id );

	/// <summary>Welches Haus liegt in der Bildmitte?</summary>
	public HouseCard Aimed( Vector3 eye, Vector3 forward, float cone = .985f )
	{
		HouseCard best = null; var bestDot = cone;
		foreach ( var h in Houses ) { if ( !h.IsValid() ) continue; var dot = forward.Dot( (h.WorldPosition + Vector3.Up * 70 - eye).Normal ); if ( dot > bestDot ) { bestDot = dot; best = h; } }
		return best;
	}
	public string Describe( HouseCard h )
	{
		if ( h is null || R is null ) return "";
		if ( h.House == "larry" && (R.CatHere || R.CatBuried && R.LarryHouse == HomeState.Dark && !R.LarryStays) ) return R.CatBuried ? Gisela.HouseBuried : R.LarryHouse switch { HomeState.Cold => Gisela.HouseWrong, HomeState.Dark => Gisela.HouseDark, _ => Gisela.HouseLit };
		if ( h.House == "larry" ) return R.LarryHouse switch { HomeState.Cold => Town.LarryWrong, HomeState.Dark => R.LarryStays ? Town.LarryNoCat : Town.LarryEmpty, _ => R.CatDead ? Town.LarryCatDead : Town.LarryHouse };
		if ( h.Fixed.Length > 0 ) return h.About;
		var p = People.Get( h.House ); var home = Town.Of( h.House );
		return StateOf( h.House ) switch
		{
			HomeState.Lit => $"{p.Name}, {home.Address}. Es brennt Licht. Jemand ist zu Hause.",
			HomeState.Cold => $"{p.Name}, {home.Address}. In jedem Fenster steht jemand. Es ist immer dieselbe Person.",
			_ => R.WasInnocent( h.House ) ? $"{p.Name}, {home.Address}. {home.House} Das waren Sie." : $"{home.Address}. Hier wohnte {p.Name}. Was zuletzt hier wohnte, hat die Agentur in Säcken hinausgetragen.",
		};
	}

	protected override void OnUpdate()
	{
		if ( R is null && G?.Phase != Phase.Title ) return;
		var d = R?.Decay ?? 0; var night = G.Phase != Phase.Day;
		if ( refresh > .5f )
		{
			refresh = 0;
			foreach ( var h in Houses ) if ( h.IsValid() && h.Sprite.IsValid() ) h.Sprite.Image = $"textures/houses/{h.House}_{(h.Fixed.Length > 0 ? h.Fixed : Look( StateOf( h.House ) ))}.png";
			if ( MathF.Abs( d - shownDecay ) > .01f ) { shownDecay = d; foreach ( var x in decay ) if ( x.IsValid() ) x.GameObject.Enabled = d >= x.From && d < x.Until; }
			if ( Sky.IsValid() ) Sky.Tint = Color.Lerp( new Color( .45f, .45f, .5f ), new Color( .42f, .16f, .11f ), d ) * (G.Phase == Phase.Walk ? .22f : 1);
		}
		// Laternen sterben von außen nach innen; ohne Dirk flackert der Rest
		var broken = R is not null && R.Gone.Contains( "monteur" );
		for ( var i = 0; i < Lamps.Count; i++ )
		{
			if ( !Lamps[i].IsValid() ) continue; var on = i >= (int)(d * (Lamps.Count + .5f)); var f = MathF.Sin( Time.Now * (7 + i) + i * 2 ) * MathF.Sin( Time.Now * 1.3f + i );
			Lamps[i].LightColor = lampColor.GetValueOrDefault( Lamps[i], Color.White ) * (!on ? 0 : broken && f > .3f ? .1f : 1);
		}
		Walk( d, night ); Cars( night );
		if ( Fire.IsValid() ) Fire.LightColor = new Color( 1, .42f, .12f ) * (3.4f + MathF.Sin( Time.Now * 13 ) * .5f + MathF.Sin( Time.Now * 7.7f ) * .6f);
		if ( Barrel.IsValid() ) Barrel.Size = new Vector2( 46, 46 + MathF.Sin( Time.Now * 9 ) * 1.6f );
		if ( Anton.IsValid() ) { var day = R?.Day ?? 1; Anton.Enabled = day < 7 && G.Phase != Phase.Walk; }
	}

	void Walk( float d, bool night )
	{
		var alive = People.All.Where( p => R is null || !R.Gone.Contains( p.Id ) && G.Visit?.Person != p ).ToList(); var want = Math.Min( alive.Count, (int)MathF.Round( (night ? 4 : Pedestrians.Count) * (1 - d * .75f) ) );
		var wrong = night && R is not null ? alive.Where( p => StateOf( p.Id ) == HomeState.Cold ).ToList() : new List<Person>();
		for ( var i = 0; i < Pedestrians.Count; i++ )
		{
			var s = Pedestrians[i]; if ( !s.IsValid() ) continue;
			// nachts stehen die Falschen vor ihrem Haus und sehen herüber
			if ( i < wrong.Count && Houses.FirstOrDefault( x => x.House == wrong[i].Id ) is { } home && home.WorldPosition.z < 0 )
			{ walkers.Remove( s ); s.Enabled = true; s.Image = wrong[i].Image( "base" ); s.Tint = new Color( .4f, .46f, .42f ); s.WorldPosition = home.WorldPosition + new Vector3( 46, 40, 24 ); s.WorldRotation = Rotation.FromYaw( 180 ); continue; }
			if ( i >= want + wrong.Count ) { s.Enabled = false; walkers.Remove( s ); continue; }
			if ( !walkers.TryGetValue( s, out var w ) || !alive.Contains( w.P ) || MathF.Abs( w.Y ) > HalfLength )
			{
				var free = alive.Where( p => !walkers.Values.Any( x => x.P == p ) && !wrong.Contains( p ) ).ToList(); if ( free.Count == 0 ) { s.Enabled = false; continue; }
				var first = w is null; w = walkers[s] = new() { P = Game.Random.FromList( free ), Far = Game.Random.Float() < .6f, Speed = Game.Random.Float( 34, 62 ) * (Game.Random.Float() < .5f ? 1 : -1), Phase = Game.Random.Float( 0, 6 ) };
				w.Y = first ? Game.Random.Float( -1, 1 ) * HalfLength * .9f : -MathF.Sign( w.Speed ) * HalfLength * .98f; s.Image = w.P.Image( "base" );
			}
			w.Y += w.Speed * Time.Delta; var side = w.Far ? Far : Near; var t = Time.Now * 7 + w.Phase;
			s.Enabled = true; s.WorldPosition = new Vector3( side.x, w.Y, side.z + 24 + MathF.Abs( MathF.Sin( t ) ) * 1.6f ); s.WorldRotation = Rotation.FromYaw( 180 ) * Rotation.FromRoll( MathF.Sin( t ) * 2 ); var l = night ? .42f : .62f; s.Tint = new Color( l, l, l * 1.1f );
		}
	}

	void Cars( bool night )
	{
		if ( Taxi.IsValid() ) { taxiY -= Time.Delta * 210; if ( taxiY < -2400 ) taxiY = 2100; Place( Taxi, taxiY, RoadX + 40, R is null || !R.Gone.Contains( "demir" ) ); }
		if ( Van.IsValid() ) { vanY -= Time.Delta * 150; if ( vanY < -3600 ) vanY = 2100; Place( Van, vanY, RoadX - 30, (R is null || !R.Gone.Contains( "paketbotin" )) && !night ); }
		// abends steht der Wagen der Agentur vor dem Haus, das heute dunkel wurde
		if ( Truck.IsValid() )
		{
			var last = R?.Today.LastOrDefault( x => x.Outcome == Outcome.Reported ); var house = night && last is not null ? Houses.FirstOrDefault( x => x.House == last.Person.Id ) : null;
			Truck.Enabled = house.IsValid(); if ( house.IsValid() ) Truck.WorldPosition = new Vector3( house.WorldPosition.z < 0 ? Far.x + 70 : house.WorldPosition.x + 90, house.WorldPosition.y + 70, house.WorldPosition.z + 26 );
		}
	}
	void Place( PngSprite s, float y, float x, bool on ) { s.Enabled = on && MathF.Abs( y ) < 1600; s.WorldPosition = new Vector3( x, y, Near.z + 26 ); }
}
