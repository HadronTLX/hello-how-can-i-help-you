/// <summary>
/// Bewegt die Kunden-PNG: von der Straße vor die Glastür, dort warten, nach dem Öffnen an die Theke und zurück.
/// Die Karte dreht sich immer zum Spieler.
/// </summary>
[Title( "Customer Visual" ), Category( "Laden" )]
public sealed class CustomerVisual : Component
{
	public enum Move { Away, Approaching, Waiting, Entering, Standing, Leaving, Taken }
	public const float ApproachTime = 3.2f, EnterTime = 2.6f, LeaveTime = 4f, TakeTime = 6.2f;

	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	/// <summary>Die zwei Männer, die jemanden abholen.</summary>
	[Property] public PngSprite GuardA { get; set; }
	[Property] public PngSprite GuardB { get; set; }
	/// <summary>Weg von der Straße bis zur Theke. Punkt 1 ist der Warteplatz vor der Tür.</summary>
	[Property] public List<Vector3> Path { get; set; } = new();
	public Move State { get; private set; }
	TimeSince since; string normal, flash; TimeUntil flashUntil;

	public void Approach( string image ) { Unmasked = false; normal = image; Sprite.Image = image; Go( Move.Approaching ); }
	/// <summary>Steht sofort draußen vor der Glastür (Titelbild).</summary>
	public void WaitOutside( string image ) { Show( image ); Go( Move.Waiting ); aside = 15; }
	public void Enter() { Door.SetOpen( true ); Go( Move.Entering ); }
	public void Leave() => Go( Move.Leaving );
	public void Take() => Go( Move.Taken );
	public void Hide() { Unmasked = false; Go( Move.Away ); if ( Door.IsValid() ) Door.SetOpen( false ); }
	/// <summary>Zeigt für einen Augenblick das wahre Gesicht.</summary>
	public void Flash( string image, float seconds ) { flash = image; flashUntil = seconds; Sprite.Image = image; }
	/// <summary>Anderes Gesicht aufsetzen, ohne sich zu bewegen.</summary>
	public void Show( string image ) { normal = image; flash = null; Sprite.Image = image; }
	/// <summary>Ohne Haut: ab jetzt steht da die 3D-Figur. stage 0 = ohne Gesicht, 1 = grinst.</summary>
	public void Unmask( int stage ) { beast ??= MonsterCast.Make( "Was darunter war", stage ); if ( beast is null ) return; beast.Use( stage ); beast.Stance = Stance.Stand; Unmasked = true; }
	public bool Unmasked { get; private set; } Monster beast;
	float aside;   // auf dem Titelbild steht man etwas weiter links, sonst verdeckt der Rahmen das Gesicht
	void Go( Move m ) { State = m; since = 0; aside = 0; }

	/// <summary>Position auf dem Weg, a und b sind Wegpunkte, k = 0..1 nach Strecke.</summary>
	Vector3 Along( int a, int b, float k )
	{
		var total = 0f; for ( var i = a; i < b; i++ ) total += Path[i].Distance( Path[i + 1] );
		var d = total * MathX.Clamp( k, 0, 1 );
		for ( var i = a; i < b; i++ ) { var l = Path[i].Distance( Path[i + 1] ); if ( d <= l || i == b - 1 ) return Vector3.Lerp( Path[i], Path[i + 1], l > 0 ? d / l : 1 ); d -= l; }
		return Path[b];
	}

	void Guard( PngSprite s, Vector3 coming, Vector3 holding, float t )
	{
		if ( !s.IsValid() ) return;
		var p = t < 2.1f ? coming : Vector3.Lerp( coming, holding, MathX.Clamp( (t - 2.1f) * 3, 0, 1 ) ); p.z = 41 + MathF.Abs( MathF.Sin( t * 8 ) ) * (t is > 2.1f and < 3.2f ? .3f : 1.8f); var cam = Scene.Camera; var l = MathX.Lerp( .8f, .35f, MathX.Clamp( (p.x - 170) / 40, 0, 1 ) );
		s.Enabled = t > .5f; s.WorldPosition = p; s.WorldRotation = Rotation.FromYaw( Rotation.LookAt( (p - cam.WorldPosition).WithZ( 0 ) ).Yaw() ); s.Tint = new Color( l, l, l );
	}

	protected override void OnUpdate()
	{
		if ( !Sprite.IsValid() || Path.Count < 4 ) return;
		if ( flash is not null && flashUntil ) { flash = null; Sprite.Image = normal; }
		var end = Path.Count - 1; float roll = 0, t = since; var pos = Path[end]; var step = MathF.Abs( MathF.Sin( t * 6 ) ) * 1.6f;
		switch ( State )
		{
			case Move.Approaching: pos = Along( 0, 1, t / ApproachTime ); pos.z += step; if ( t > ApproachTime ) Go( Move.Waiting ); break;
			case Move.Waiting: pos = Path[1]; pos.y += aside; pos.z += MathF.Sin( t * 1.5f ) * .2f; roll = MathF.Sin( t * .7f ) * .5f; break;
			case Move.Entering:
				var k = MathX.Clamp( (t - .45f) / (EnterTime - .45f), 0, 1 ); pos = Along( 1, end, 1 - (1 - k) * (1 - k) ); if ( k is > 0 and < .95f ) pos.z += step;
				if ( k > .62f ) Door.SetOpen( false );
				if ( k >= 1 ) Go( Move.Standing );
				break;
			case Move.Standing: pos.z += MathF.Sin( t * 1.5f ) * .25f; roll = MathF.Sin( t * .7f ) * .5f; break;
			case Move.Leaving:
				var q = t / LeaveTime; pos = Along( 0, end, 1 - q ); pos.z += step;
				Door.SetOpen( pos.x < 204 && pos.y < 125 );   // geht auf, bevor man sie erreicht, und fällt erst hinter einem zu
				if ( q >= 1 ) { Door.SetOpen( false ); Go( Move.Away ); }
				break;
			case Move.Taken:
				// herein, zugreifen, hinausschleifen
				var come = MathX.Clamp( (t - .5f) / 1.6f, 0, 1 ); var drag = MathX.Clamp( (t - 3.2f) / 2.8f, 0, 1 ); var fight = t is > 2f and < 3.4f ? 1.6f : t >= 3.4f ? .7f : .2f;
				pos = Along( 0, end, 1 - drag * .8f ) + new Vector3( MathF.Sin( t * 43 ), MathF.Sin( t * 51 ) * 1.4f, 0 ) * fight; roll = MathF.Sin( t * 17 ) * 5 * fight + (t > 3.2f ? 11 : 0); if ( t > 3.2f ) pos.z -= 5;
				Door.SetOpen( t is > .3f and < 2f || t > 3.1f && t < 5.7f );
				Guard( GuardA, Vector3.Lerp( Path[1], Path[end] + new Vector3( 10, 19, 0 ), come ), pos + new Vector3( 8, 17, 0 ), t ); Guard( GuardB, Vector3.Lerp( Path[1] + new Vector3( 14, 10, 0 ), Path[end] + new Vector3( 12, -19, 0 ), come ), pos + new Vector3( 10, -17, 0 ), t );
				if ( t > TakeTime ) { Door.SetOpen( false ); Go( Move.Away ); }
				break;
		}
		if ( State != Move.Taken && GuardA.IsValid() ) { GuardA.Enabled = false; GuardB.Enabled = false; }
		// draußen ist es dunkel
		var light = MathX.Lerp( 1, .5f, MathX.Clamp( (pos.x - 170) / 40, 0, 1 ) );
		var cam = Scene.Camera; var yaw = cam.IsValid() ? Rotation.LookAt( (pos - cam.WorldPosition).WithZ( 0 ) ).Yaw() : 0;
		Sprite.GameObject.WorldPosition = pos;
		Sprite.GameObject.WorldRotation = Rotation.FromYaw( yaw ) * Rotation.FromRoll( roll );
		Sprite.Tint = new Color( light, light, light );
		Sprite.Enabled = State != Move.Away && !Unmasked;
		if ( !beast.IsValid() ) return; beast.Enabled = Unmasked && State != Move.Away; if ( !beast.Enabled ) return; var taken = State == Move.Taken && since > 2; beast.Stance = taken ? Stance.Struggle : Stance.Stand; beast.Nervous = taken ? 3 : .6f;
		beast.Face( pos.WithZ( 0 ), cam.WorldPosition ); beast.WorldRotation *= Rotation.FromRoll( taken ? roll * .5f : 0 ); beast.Tint = new Color( light, light, light );
	}
}
