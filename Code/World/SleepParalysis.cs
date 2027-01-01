/// <summary>
/// Schlaflähmung: Man liegt im Bett, die Augen sind offen, sonst geht nichts. Er kommt näher, sobald man ihn nicht ansieht.
/// Gewinnen heißt: einen einzigen Finger bewegen, und dabei hinsehen.
/// </summary>
[Title( "Sleep Paralysis" ), Category( "Laden" ), Icon( "bedtime" )]
public sealed class SleepParalysis : Component
{
	[Property] public Vector3 Pillow { get; set; } = new( -60, -621, 149 );
	/// <summary>Sein Weg: aus der Tür, am Bett entlang, aufs Bett.</summary>
	[Property] public List<Vector3> Path { get; set; } = new() { new( 12, -512, 120 ), new( 40, -552, 120 ), new( 42, -594, 120 ), new( 16, -598, 120 ), new( -16, -616, 139 ) };
	[Property] public PointLight Glow { get; set; }
	public bool Active_ { get; private set; }
	/// <summary>Wie weit der Finger schon ist, 0 bis 1.</summary>
	public float Finger { get; private set; }
	/// <summary>Lider, 1 = zu.</summary>
	public float Lid { get; private set; }
	public float Near { get; private set; }
	public bool Hint => Active_ && since > 7 && Finger < .25f;
	Monster him; TimeSince since, beat, ended; TimeUntil blink; float blinkLen; Angles look; int said; bool over, reached; SoundHandle breath, hum; ShopGame G => ShopGame.Current;

	protected override void OnStart() { him = MonsterCast.Make( "Er am Bett", 1 ); if ( Glow.IsValid() ) Glow.Enabled = false; }
	public void Begin() { Active_ = true; over = reached = false; since = 0; Finger = Near = 0; Lid = 1; said = 0; blink = 5; look = new( -5, 26, 0 ); him.Use( Math.Min( 2, G.Run.DoubleStage ) ); him.Nervous = 1.6f; breath = Sfx.Play( "breath", .3f, .7f ); hum = Sfx.Play( "murmur", .08f, .5f ); G.Say( "", "", Paralysis.Wake ); Glow.Enabled = true; }
	public void End() { Active_ = false; if ( him.IsValid() ) him.Enabled = false; if ( Glow.IsValid() ) Glow.Enabled = false; breath?.Stop( 1 ); hum?.Stop( 1 ); breath = hum = null; Lid = 0; if ( G?.Player is { } p ) p.EyeAt = null; }

	Vector3 Along( float k ) { var s = k * (Path.Count - 1); var i = Math.Min( (int)s, Path.Count - 2 ); return Vector3.Lerp( Path[i], Path[i + 1], s - i ); }

	protected override void OnUpdate()
	{
		if ( !Active_ ) return; if ( G?.Run is null || G.Phase != Phase.Paralysis ) { End(); return; }
		float t = since; var turn = Controls.Pad ? new Angles( Controls.Look.y, -Controls.Look.x, 0 ) * Time.Delta * 40 : Input.AnalogLook * GameSettings.Current.Look * .35f; look = new( MathX.Clamp( look.pitch + turn.pitch, -14, 22 ), MathX.Clamp( look.yaw + turn.yaw, -24, 62 ), 0 );
		G.Player.EyeSpeed = t < .3f ? 99 : 9; G.Player.See( Pillow, (look + new Angles( MathF.Sin( Time.Now * 1.1f ) * .5f, 0, 7 + MathF.Sin( Time.Now * .6f ) )).ToRotation(), 74 - Near * 8 );
		Glow.LightColor = new Color( .55f, .68f, 1f ) * (.55f + .2f * MathF.Sin( Time.Now * 17 ) * MathF.Sin( Time.Now * 5.3f ));
		if ( over ) { Lid = MathX.Clamp( ended * (reached ? .5f : 2.5f), 0, 1 ); if ( ended > (reached ? 2.6f : .7f) ) { var r = reached; End(); G.EndParalysis( r ); } return; }
		// Lider: fallen immer wieder zu, und jedes Mal etwas länger
		if ( blink ) { blinkLen = .22f + Near * .5f; blink = Game.Random.Float( 3.2f, 5.4f ); closing = 0; }
		var open = t < 2.4f ? MathX.Clamp( 1 - (t - .8f) / 1.6f, 0, 1 ) : 0; var b = closing < blinkLen ? MathF.Sin( MathF.PI * closing / blinkLen ) : 0; Lid = MathF.Max( open, b );
		if ( t < 3 ) return;
		him.Enabled = true; var at = Along( Near ); var eye = G.Camera.WorldPosition; var dot = G.Camera.WorldRotation.Forward.Dot( (at + Vector3.Up * 50 - eye).Normal ); var seen = dot > .8f && Lid < .6f; him.Face( at, eye ); him.Stance = Near > .9f ? Stance.Crouch : seen ? Stance.Stand : Stance.Walk; him.Ease = seen ? 2 : 9;
		Near = MathX.Clamp( Near + Time.Delta * (seen ? .027f : .10f), 0, 1 );
		var hold = Input.Keyboard.Down( "space" ) || Controls.HoldCloser; Finger = MathX.Clamp( Finger + Time.Delta * (hold ? .052f : -.02f), 0, 1 );
		if ( beat > MathX.Lerp( 1.3f, .48f, Near ) ) { beat = 0; Sfx.Play( "heart", .3f + Near * .6f ); Controls.Rumble( .15f + Near * .5f, 90 ); }
		if ( said < Paralysis.Lines.Length && Near > .12f + said * .2f ) { G.Say( "???", Paralysis.Lines[said++] ); }
		if ( Finger >= 1 ) { over = true; ended = 0; Sfx.Play( "breath", .7f, 1.3f ); } else if ( Near >= 1 && arrived > 3.2f ) { over = reached = true; ended = 0; Sfx.Play( "humsong", .25f, .6f ); } if ( Near < 1 ) arrived = 0;
	}
	TimeSince closing = 99, arrived = 0;
}
