/// <summary>Man folgt Gisela durch die Sackgasse hinter dem Haus, bis zu den Stufen vor dem alten Kino. Siehe Street.cs.</summary>
[Title( "Cat Walk" ), Category( "Laden" ), Icon( "pets" )]
public sealed class CatWalk : Component
{
	public enum Step { Off, Walking, Talking, Choosing, After, Turning, Leaving }
	[Property] public PngSprite Cat { get; set; }
	[Property] public Watcher Watcher { get; set; }
	[Property] public Fog Fog { get; set; }
	[Property] public PointLight Steps_ { get; set; }
	[Property] public Vector3 Seat { get; set; } = new( 738, -1245, 19 );
	[Property] public List<Vector3> Path { get; set; } = new() { new( -470, -1010, 0 ), new( -250, -990, 0 ), new( -20, -965, 0 ), new( 130, -1000, 0 ), new( 430, -1010, 0 ), new( 640, -1120, 0 ), new( 716, -1222, 3 ) };
	public Step State { get; private set; }
	public float Fade { get; private set; }
	public bool Busy => State is Step.Talking or Step.Choosing or Step.After or Step.Turning or Step.Leaving;
	public bool InTalk => State is Step.Talking or Step.Choosing;
	Monster him; int leg, line, way; float along; TimeSince since, sinceSteps; bool facing; Vector3 catAt; SoundHandle hum; Color lamp; ShopGame G => ShopGame.Current;
	protected override void OnStart() { him = MonsterCast.Make( Street.Name, 0 ); lamp = Steps_.LightColor; Steps_.Enabled = false; }
	void Go( Step s ) { State = s; since = 0; }

	public void Begin()
	{
		leg = way = line = 0; along = 0; facing = false; catAt = Path[0]; Fade = 1; var p = G.Player; p.SitDown(); p.Outside = (new Vector2( -640, -1238 ), new Vector2( 742, -930 )); p.StandUp( new Vector3( -600, -1000, 0 ), new Angles( 4, 0, 0 ) ); p.Slow = .8f;
		him.Stance = Stance.Sit; him.Nervous = .25f; him.Place( Seat, 108 ); him.Watch = null; him.Tint = Color.White; him.Enabled = true; Steps_.Enabled = true; hum = Sfx.Play( "night", .25f, .7f ); G.Say( "", "", Street.Start ); Go( Step.Walking );
	}
	public void End()
	{
		if ( State == Step.Off ) return; State = Step.Off; Fade = 0; him.Enabled = false; Cat.Enabled = false; Steps_.Enabled = false; Fog.Enabled = false; hum?.Stop( 1 ); hum = null; Watcher.AtWindow( false ); var p = G.Player; p.Outside = null; p.Slow = 1; p.EyeAt = null;
	}

	/// <summary>Weiter im Gespräch.</summary>
	public void Next()
	{
		if ( State == Step.Talking ) { if ( !G.SpeechDone ) { G.FinishSpeech(); return; } if ( line >= Street.Talk.Length ) { G.Say( Street.Name, "", "Er wartet. Gisela schnurrt. Man hört es bis hierher." ); Go( Step.Choosing ); return; } G.Say( Street.Name, Street.Talk[line++] ); }
		else if ( State == Step.After ) { if ( !G.SpeechDone || since < 1 ) { G.FinishSpeech(); return; } G.Say( "", "" ); Go( Step.Turning ); Sfx.Play( "stinger", .12f, .5f ); }
		else if ( State == Step.Turning && since > 3.5f ) Go( Step.Leaving );
	}
	public void Choose( int i )
	{
		if ( State != Step.Choosing || i is < 0 or > 2 ) return; var t = G.Run.MeetFriend( i ); G.Say( "", "", t ); if ( i == 1 ) { Sfx.Play( "siren", .25f ); him.Watch = G.Camera.WorldPosition; } if ( i == 0 ) { Sfx.Play( "purr", .5f ); } Go( Step.After );
	}

	protected override void OnUpdate()
	{
		if ( State == Step.Off ) return; if ( G?.Run is null || G.Phase != Phase.Walk ) { End(); return; }
		var p = G.Player; Fog.Enabled = true; Fog.Color = new Color( .015f, .018f, .025f ); Fog.DistanceRange = new Vector2( 30, State >= Step.Turning ? 1500 : 560 ); Fade = State == Step.Leaving ? MathX.Clamp( since / 1.8f, 0, 1 ) : State == Step.Walking && leg == 0 ? MathX.Clamp( Fade - Time.Delta * .6f, 0, 1 ) : 0; if ( hum is null || !hum.IsValid() || hum.IsStopped ) hum = Sfx.Play( "night", .25f, .7f );
		Steps_.LightColor = lamp * (.85f + .15f * MathF.Sin( Time.Now * 9 ) * MathF.Sin( Time.Now * 2.3f ));
		// die Katze: immer ein Stück voraus
		var end = Path.Count - 1; var moving = false; if ( leg < end ) { var lead = Path[leg].Distance( p.Feet ); if ( p.Feet.WithZ( 0 ).Distance( catAt.WithZ( 0 ) ) < 150 || along > 0 ) { along += Time.Delta * 92 / Path[leg].Distance( Path[leg + 1] ); moving = true; if ( along >= 1 ) { along = 0; leg++; moving = false; if ( leg < end && G.Speech.Length == 0 && way < Street.Way.Length && leg is 1 or 2 or 3 or 4 && way < Street.Way.Length ) { G.Say( "", "", Street.Way[way++] ); Sfx.Play( "meow", .18f ); } } } catAt = leg < end ? Vector3.Lerp( Path[leg], Path[leg + 1], along ) : Path[end]; }
		Cat.Enabled = true; Cat.Image = leg >= end ? "textures/world/gisela_purr.png" : moving ? "textures/world/gisela_walk.png" : "textures/world/gisela_sit.png"; Cat.Size = 23; Cat.Tint = new Color( .74f, .7f, .68f ); Cat.WorldPosition = catAt + Vector3.Up * (11.2f + (moving ? MathF.Abs( MathF.Sin( Time.Now * 11 ) ) * .8f : 0)); Cat.WorldRotation = CatActor.Facing( Cat.WorldPosition, G.Camera.WorldPosition );
		// Schritte hinter einem: einer zu viel
		if ( State == Step.Walking && !p.Moving && sinceSteps > .5f && walked ) { walked = false; Sfx.Play( "step1", .22f, .7f ); } if ( p.Moving ) { walked = true; sinceSteps = 0; }
		var d = p.Feet.WithZ( 0 ).Distance( Seat.WithZ( 0 ) ); var eye = Seat + new Vector3( 0, 0, 40 );
		if ( State == Step.Walking && leg >= end && d < 125 ) { him.Watch = G.Camera.WorldPosition; G.Say( "", "", Street.Meet ); Go( Step.Talking ); Sfx.Play( "purr", .35f ); }
		if ( InTalk || State == Step.After ) { him.Watch = G.Camera.WorldPosition; Turn( eye, 2.5f ); }
		if ( State == Step.Turning ) { if ( !facing ) { facing = true; Watcher.AtWindow( true ); } Turn( new Vector3( 58, -640, 196 ), 1.1f ); p.Zoom = since > 1.8f; if ( since > 2.2f && G.Narration != Street.Window ) { G.Say( "", "", Street.Window ); Sfx.Play( "heart", .6f, .7f ); } if ( since > 16 ) Go( Step.Leaving ); }
		if ( State == Step.Leaving && since > 2.4f ) { End(); G.EndWalk(); }
	}
	bool walked;
	void Turn( Vector3 to, float speed ) { var p = G.Player; p.Look = Rotation.Slerp( p.Look.ToRotation(), Rotation.LookAt( to - G.Camera.WorldPosition ), MathX.Clamp( Time.Delta * speed, 0, 1 ) ).Angles().WithRoll( 0 ); }
}
