/// <summary>
/// Der bezahlte Schutz, sichtbar: Uwe Hartwig oder zwei vom Agentur-Team. Sie stehen vor der Tür, sobald man bezahlt hat,
/// und morgens noch einen Augenblick. Wenn Er an der Klinke rüttelt, kommen sie angerannt.
/// </summary>
[Title( "Guard" ), Category( "Laden" ), Icon( "local_police" )]
public sealed class GuardActor : Component
{
	[Property] public PngSprite First { get; set; }
	[Property] public PngSprite Second { get; set; }
	/// <summary>Taschenlampe am Posten.</summary>
	[Property] public PointLight Lamp { get; set; }
	[Property] public Vector3 Post { get; set; } = new( 228, 118, 41 );

	ShopGame G => ShopGame.Current; Run R => G?.Run;
	TimeSince running = 100; bool charging;
	/// <summary>2 = Wachmann, 3 = Agentur-Team, sonst 0.</summary>
	public int Kind { get { if ( R is null ) return 0; var s = G.Phase == Phase.Night ? G.ChosenSecurity : R.Tonight; var i = Array.IndexOf( global::Run.Protection, s ); return i >= 2 ? i : 0; } }
	/// <summary>Steht gerade jemand sichtbar am Posten?</summary>
	public bool AtPost => Kind > 0 && (G.Phase == Phase.Night && G.Decided || G.Phase == Phase.Cat || G.Phase == Phase.Day && G.ShopClosed && G.SincePhase < 22 && R.Day > 1);
	/// <summary>Reden kann man nur mit Uwe.</summary>
	public bool CanChat => AtPost && Kind == 2;

	protected override void OnUpdate()
	{
		if ( !First.IsValid() || !Second.IsValid() ) return;
		First.Enabled = Second.Enabled = false; Lamp.Enabled = false;
		var kind = Kind; if ( kind == 0 ) { charging = false; return; }
		var team = kind == 3; First.Image = team ? "textures/people/agent_shades.png" : "textures/people/wachmann_base.png"; Second.Image = "textures/people/agent_shades.png";
		if ( AtPost )
		{
			charging = false; var idle = new Vector3( 0, 0, MathF.Sin( Time.Now * 1.4f ) * .25f ); Lamp.Enabled = !team || MathF.Sin( Time.Now * 2 ) > -.4f; Lamp.WorldPosition = Post + new Vector3( -10, -8, 12 );
			Place( First, Post + idle, .62f, 0 ); if ( team ) Place( Second, Post + new Vector3( 26, -44, 0 ) - idle, .45f, 0 ); return;
		}
		if ( G.Phase != Phase.Visit ) { charging = false; return; }
		var v = G.Visitor;
		if ( v.State == NightVisitor.Step.Outcome && v.Repelled )
		{
			if ( !charging ) { charging = true; running = 0; Sfx.Play( "boots", .7f, 1.25f ); }
			var k = MathX.Clamp( running / .5f, 0, 1 ); var him = v.Position; var hop = MathF.Abs( MathF.Sin( running * 13 ) ) * 2.4f;
			Place( First, Vector3.Lerp( new Vector3( 330, 62, 41 ), him + new Vector3( -3, -13, 0 ), k ).WithZ( 41 + hop ), .8f, k < 1 ? 9 : MathF.Sin( running * 17 ) * 7 );
			if ( team ) Place( Second, Vector3.Lerp( new Vector3( 360, 100, 41 ), him + new Vector3( 24, -8, 0 ), k ).WithZ( 43 - hop ), .75f, k < 1 ? -9 : MathF.Sin( running * 15 ) * 7 );
			Lamp.Enabled = true; Lamp.WorldPosition = First.WorldPosition + new Vector3( -12, 6, 14 ); return;
		}
		// Er ist drin, und der Mann vor der Tür hat sie ihm aufgehalten
		if ( v.State == NightVisitor.Step.Inside ) { if ( !team ) First.Image = "textures/people/wachmann_teeth.png"; Place( First, new Vector3( 214, 114, 41 ), .7f, 0 ); if ( team ) Place( Second, new Vector3( 232, 78, 41 ), .5f, 0 ); }
	}

	void Place( PngSprite s, Vector3 p, float light, float roll )
	{
		var cam = G.Camera.WorldPosition; s.Enabled = true; s.WorldPosition = p; s.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (p - cam).WithZ( 0 ) ).Yaw() ) * Rotation.FromRoll( roll ); s.Tint = new Color( light, light, light * 1.05f );
	}
}
