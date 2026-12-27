/// <summary>
/// Bewegt die Kunden-PNG: von der Straße vor die Glastür, dort warten, nach dem Öffnen an die Theke und zurück.
/// Die Karte dreht sich immer zum Spieler.
/// </summary>
[Title( "Customer Visual" ), Category( "Laden" )]
public sealed class CustomerVisual : Component
{
	public enum Move { Away, Approaching, Waiting, Entering, Standing, Leaving, Taken }
	public const float ApproachTime = 3.2f, EnterTime = 2.6f, LeaveTime = 4f;

	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	/// <summary>Weg von der Straße bis zur Theke. Punkt 1 ist der Warteplatz vor der Tür.</summary>
	[Property] public List<Vector3> Path { get; set; } = new();
	public Move State { get; private set; }
	TimeSince since; string normal, flash; TimeUntil flashUntil;

	public void Approach( string image ) { normal = image; Sprite.Image = image; Go( Move.Approaching ); }
	public void Enter() { Door.SetOpen( true ); Go( Move.Entering ); }
	public void Leave() => Go( Move.Leaving );
	public void Take() => Go( Move.Taken );
	public void Hide() { Go( Move.Away ); if ( Door.IsValid() ) Door.SetOpen( false ); }
	/// <summary>Zeigt für einen Augenblick das wahre Gesicht.</summary>
	public void Flash( string image, float seconds ) { flash = image; flashUntil = seconds; Sprite.Image = image; }
	void Go( Move m ) { State = m; since = 0; }

	/// <summary>Position auf dem Weg, a und b sind Wegpunkte, k = 0..1 nach Strecke.</summary>
	Vector3 Along( int a, int b, float k )
	{
		var total = 0f; for ( var i = a; i < b; i++ ) total += Path[i].Distance( Path[i + 1] );
		var d = total * MathX.Clamp( k, 0, 1 );
		for ( var i = a; i < b; i++ ) { var l = Path[i].Distance( Path[i + 1] ); if ( d <= l || i == b - 1 ) return Vector3.Lerp( Path[i], Path[i + 1], l > 0 ? d / l : 1 ); d -= l; }
		return Path[b];
	}

	protected override void OnUpdate()
	{
		if ( !Sprite.IsValid() || Path.Count < 4 ) return;
		if ( flash is not null && flashUntil ) { flash = null; Sprite.Image = normal; }
		var end = Path.Count - 1; float roll = 0, t = since; var pos = Path[end]; var step = MathF.Abs( MathF.Sin( t * 6 ) ) * 1.6f;
		switch ( State )
		{
			case Move.Approaching: pos = Along( 0, 1, t / ApproachTime ); pos.z += step; if ( t > ApproachTime ) Go( Move.Waiting ); break;
			case Move.Waiting: pos = Path[1]; pos.z += MathF.Sin( t * 1.5f ) * .2f; roll = MathF.Sin( t * .7f ) * .5f; break;
			case Move.Entering:
				var k = MathX.Clamp( (t - .45f) / (EnterTime - .45f), 0, 1 ); pos = Along( 1, end, 1 - (1 - k) * (1 - k) ); if ( k is > 0 and < .95f ) pos.z += step;
				if ( k > .62f ) Door.SetOpen( false );
				if ( k >= 1 ) Go( Move.Standing );
				break;
			case Move.Standing: pos.z += MathF.Sin( t * 1.5f ) * .25f; roll = MathF.Sin( t * .7f ) * .5f; break;
			case Move.Leaving:
				var q = t / LeaveTime; pos = Along( 0, end, 1 - q ); pos.z += step;
				var toDoor = MathF.Abs( pos.x - Door.WorldPosition.x ); Door.SetOpen( toDoor < 38 && pos.y < 125 );
				if ( q >= 1 ) { Door.SetOpen( false ); Go( Move.Away ); }
				break;
			case Move.Taken:
				var d = MathX.Clamp( (t - .9f) / .7f, 0, 1 ); pos += new Vector3( MathF.Sin( t * 60 ) * .6f, MathF.Sin( t * 71 ) * .8f, -95 * d * d ); roll = 16 * d;
				if ( d >= 1 ) Go( Move.Away );
				break;
		}
		// draußen ist es dunkel
		var light = MathX.Lerp( 1, .5f, MathX.Clamp( (pos.x - 170) / 40, 0, 1 ) );
		var cam = Scene.Camera; var yaw = cam.IsValid() ? Rotation.LookAt( (pos - cam.WorldPosition).WithZ( 0 ) ).Yaw() : 0;
		Sprite.GameObject.WorldPosition = pos;
		Sprite.GameObject.WorldRotation = Rotation.FromYaw( yaw ) * Rotation.FromRoll( roll );
		Sprite.Tint = new Color( light, light, light );
		Sprite.Enabled = State != Move.Away;
	}
}
