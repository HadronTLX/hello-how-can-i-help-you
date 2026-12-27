/// <summary>Glastür des Ladens. Dreht sich um das eigene GameObject (= Scharnier).</summary>
[Title( "Shop Door" ), Category( "Laden" ), Icon( "door_front" )]
public sealed class ShopDoor : Component
{
	[Property] public float OpenAngle { get; set; } = -88;
	[Property] public float Seconds { get; set; } = .55f;
	[Property] public float Volume { get; set; } = .8f;
	public bool IsOpen { get; private set; }
	public float Amount { get; private set; }
	/// <summary>0..1: jemand rüttelt daran.</summary>
	public float Shake { get; set; }
	/// <summary>Geht von selbst auf, wenn der Spieler nah ist (Schlafzimmertür).</summary>
	[Property] public bool Automatic { get; set; }
	[Property] public Vector3 Middle { get; set; }
	Rotation closed;

	protected override void OnAwake() => closed = LocalRotation;
	public void SetOpen( bool open )
	{
		if ( open == IsOpen ) return;
		IsOpen = open; Sfx.Play( "door", Volume, (open ? 1 : .86f) * (Seconds > 1 ? .55f : 1) );
	}
	protected override void OnUpdate()
	{
		if ( Automatic && ShopGame.Current is { Walking: true } g ) SetOpen( g.Player.Feet.Distance( Middle.WithZ( 0 ) ) < 52 );
		Amount = MathX.Clamp( Amount + Time.Delta / Seconds * (IsOpen ? 1 : -1), 0, 1 );
		var k = Amount * Amount * (3 - 2 * Amount);
		LocalRotation = closed * Rotation.FromYaw( OpenAngle * k + (Shake > 0 ? MathF.Sin( Time.Now * 47 ) * 2.2f * Shake * MathF.Max( 0, MathF.Sin( Time.Now * 5 ) ) : 0) );
	}
}
