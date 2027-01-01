/// <summary>Gisela, solange sie bei einem wohnt: tagsüber auf der Theke, abends am Fußende, nachts oben an der Treppe.</summary>
[Title( "Cat" ), Category( "Laden" ), Icon( "pets" )]
public sealed class CatActor : Component
{
	[Property] public PngSprite Sprite { get; set; }
	/// <summary>Karton mit Kapitän Krümel, falls sie gestorben ist.</summary>
	[Property] public PngSprite Box { get; set; }
	[Property] public Vector3 Counter { get; set; } = new( 72, 32, 40.5f );
	[Property] public Vector3 Bed { get; set; } = new( 0, -617, 146 );
	[Property] public Vector3 StairTop { get; set; } = new( 24, -394, 120 );
	/// <summary>Höhe des Bildes, die Katze füllt es zu etwa 85 %.</summary>
	const float Size = 21;

	public Vector3 Position { get; private set; }
	/// <summary>Kurzer Hinweis, wenn man nachts an ihr vorbeigeht.</summary>
	public string Text => sinceHiss < 4.5f && G?.Phase == Phase.Visit ? Gisela.OnStairs : "";
	public bool OnBed { get; private set; }
	ShopGame G => ShopGame.Current; Run R => G?.Run; Visit judged; bool nightHiss, doorDone; TimeSince sinceHiss = 100, sinceJudge = 100; int day = -1;

	protected override void OnUpdate()
	{
		if ( !Sprite.IsValid() || !Box.IsValid() ) return;
		Box.Enabled = R is { CatBuried: true } && G.Player.IsUpstairs; if ( Box.Enabled ) Turn( Box );
		OnBed = false; if ( R is not { CatHere: true } r || G.Phase is not (Phase.Day or Phase.Night or Phase.Visit) ) { Sprite.Enabled = false; nightHiss = false; return; }
		if ( day != r.Day ) { day = r.Day; doorDone = false; judged = null; }
		var pose = "sleep"; var breath = MathF.Sin( Time.Now * 1.7f ) * .12f;
		if ( G.Phase == Phase.Day )
		{
			Position = Counter; var v = G.Visit;
			if ( r.CatSick ) pose = "sick";
			else if ( G.ShopClosed && G.Coworker.AtDoor ) { pose = r.CatHissesAtLarry ? "hiss" : "sit"; if ( !doorDone && G.SincePhase > 1.5f && r.CatAtDoor.Length > 0 ) { doorDone = true; Sfx.Play( r.CatHissesAtLarry ? "hiss" : "meow", .5f ); } }
			else if ( v is not null )
			{
				if ( G.CanAct && judged != v ) { judged = v; sinceJudge = 0; if ( v.Cat != 0 ) Sfx.Play( v.Cat > 0 ? "hiss" : "purr", v.Cat > 0 ? .6f : .45f, Game.Random.Float( .92f, 1.06f ) ); }
				pose = judged != v ? "sit" : v.Cat > 0 && sinceJudge < 9 ? "hiss" : v.Cat < 0 && sinceJudge < 12 ? "purr" : "sit";
			}
			else if ( G.AgentHere && r.Late ) pose = "hiss";
		}
		else if ( G.Phase == Phase.Night )
		{
			if ( G.CatCalls ) { Position = new( 166, 92, 0 ); Sprite.Enabled = true; Sprite.Image = "textures/world/gisela_sit.png"; Sprite.WorldPosition = Position + Vector3.Up * Size * .485f; Turn( Sprite ); return; }
			OnBed = G.Player.IsUpstairs; Position = OnBed ? Bed : Counter; pose = r.CatSick ? "sick" : r.CatHungry ? "sit" : r.CanPet ? "sleep" : "purr";
		}
		else
		{
			Position = StairTop; pose = "sit"; var near = G.Player.Lying <= 0 && G.Player.Feet.Distance( StairTop ) < 74;
			if ( near && !nightHiss ) { nightHiss = true; sinceHiss = 0; }
			if ( G.Player.Endless || r.CatSick || !G.Player.IsUpstairs && G.Player.Feet.y > -230 ) { Sprite.Enabled = false; return; }
		}
		Sprite.Enabled = true; Sprite.Image = $"textures/world/gisela_{pose}.png"; var shake = pose == "hiss" ? MathF.Sin( Time.Now * 46 ) * .12f : 0;
		Sprite.WorldPosition = Position + new Vector3( shake, shake, Size * .485f + (pose is "sleep" or "sick" or "purr" ? breath : 0) ); Turn( Sprite );
	}
	void Turn( PngSprite s ) => s.WorldRotation = Facing( s.WorldPosition, G.Camera.WorldPosition );
	/// <summary>Zum Betrachter drehen und bei Blick von oben mitkippen, sonst wirkt eine Karte am Boden platt.</summary>
	public static Rotation Facing( Vector3 at, Vector3 eye ) { var a = Rotation.LookAt( at - eye ).Angles(); return new Angles( MathX.Clamp( a.pitch, 0, 60 ) * .62f, a.yaw, 0 ).ToRotation(); }
}
