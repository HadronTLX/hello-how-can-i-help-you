/// <summary>Bewegt die Kunden-PNG: von der Straße durch die Glastür an die Theke und zurück.</summary>
[Title( "Customer Visual" ), Category( "Laden" )]
public sealed class CustomerVisual : Component
{
	public enum Move { Away, Entering, Standing, Leaving, Taken }
	/// <summary>Dauer von der Straße bis zur Theke.</summary>
	public const float EnterTime = 3f, LeaveTime = 2.6f;

	[Property] public PngSprite Sprite { get; set; }
	[Property] public ShopDoor Door { get; set; }
	/// <summary>Weg: Straße, Türschwelle, Theke. Skalierung, damit die Büste an der Tür lebensgroß ist.</summary>
	[Property] public Vector3 StreetPosition { get; set; }
	[Property] public Vector3 DoorPosition { get; set; }
	[Property] public Vector3 CounterPosition { get; set; }
	[Property] public float StreetScale { get; set; } = 1.45f;
	[Property] public float DoorScale { get; set; } = 1.3f;
	public Move State { get; private set; }
	TimeSince since; string normal, flash; TimeUntil flashUntil;

	public void Enter( string image ) { normal = image; Sprite.Image = image; Go( Move.Entering ); }
	public void Leave() => Go( Move.Leaving );
	public void Take() => Go( Move.Taken );
	public void Hide() { Go( Move.Away ); if ( Door.IsValid() ) Door.SetOpen( false ); }
	/// <summary>Zeigt für einen Augenblick das wahre Gesicht.</summary>
	public void Flash( string image, float seconds ) { flash = image; flashUntil = seconds; Sprite.Image = image; }
	void Go( Move m ) { State = m; since = 0; }

	/// <summary>0 = Straße, .4 = Türschwelle, 1 = Theke</summary>
	(Vector3 Position, float Scale) Path( float k )
	{
		if ( k < .4f ) { var a = k / .4f; return (Vector3.Lerp( StreetPosition, DoorPosition, a ), MathX.Lerp( StreetScale, DoorScale, a )); }
		var b = (k - .4f) / .6f; b = 1 - (1 - b) * (1 - b);
		return (Vector3.Lerp( DoorPosition, CounterPosition, b ), MathX.Lerp( DoorScale, 1, b ));
	}

	protected override void OnUpdate()
	{
		if ( !Sprite.IsValid() ) return;
		if ( flash is not null && flashUntil ) { flash = null; Sprite.Image = normal; }
		float light = 1, roll = 0, t = since; var (pos, scale) = Path( 1 );
		switch ( State )
		{
			case Move.Entering:
				var k = MathX.Clamp( t / EnterTime, 0, 1 ); (pos, scale) = Path( k );
				pos.z += MathF.Abs( MathF.Sin( t * 6 ) ) * 1.6f * (1 - k); light = MathX.Lerp( .3f, 1, MathX.Clamp( k * 1.8f, 0, 1 ) );
				Door?.SetOpen( k is > .14f and < .68f );
				if ( k >= 1 ) Go( Move.Standing );
				break;
			case Move.Standing: pos.z += MathF.Sin( t * 1.5f ) * .25f; roll = MathF.Sin( t * .7f ) * .5f; break;
			case Move.Leaving:
				var q = MathX.Clamp( t / LeaveTime, 0, 1 ); (pos, scale) = Path( 1 - q );
				pos.z += MathF.Abs( MathF.Sin( t * 6 ) ) * 1.6f; light = MathX.Lerp( 1, .3f, MathX.Clamp( (q - .4f) * 1.7f, 0, 1 ) );
				Door?.SetOpen( q is > .28f and < .8f );
				if ( q >= 1 ) Go( Move.Away );
				break;
			case Move.Taken:
				var d = MathX.Clamp( (t - .9f) / .7f, 0, 1 ); pos += new Vector3( MathF.Sin( t * 60 ) * .6f, MathF.Sin( t * 71 ) * .8f, -70 * d * d ); roll = 16 * d; light = 1 - d * .6f;
				if ( d >= 1 ) Go( Move.Away );
				break;
		}
		Sprite.GameObject.WorldPosition = pos;
		Sprite.GameObject.WorldRotation = Rotation.FromRoll( roll );
		Sprite.GameObject.LocalScale = scale;
		Sprite.Tint = new Color( light, light, light );
		Sprite.Enabled = State != Move.Away;
	}
}
