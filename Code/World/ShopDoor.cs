/// <summary>Glastür des Ladens. Dreht sich um das eigene GameObject (= Scharnier).</summary>
[Title( "Shop Door" ), Category( "Laden" ), Icon( "door_front" )]
public sealed class ShopDoor : Component
{
	[Property] public float OpenAngle { get; set; } = -88;
	[Property] public float Seconds { get; set; } = .55f;
	public bool IsOpen { get; private set; }
	public float Amount { get; private set; }
	Rotation closed;

	protected override void OnAwake() => closed = LocalRotation;
	public void SetOpen( bool open )
	{
		if ( open == IsOpen ) return;
		IsOpen = open; Sfx.Play( "door", .8f, open ? 1 : .86f );
	}
	protected override void OnUpdate()
	{
		Amount = MathX.Clamp( Amount + Time.Delta / Seconds * (IsOpen ? 1 : -1), 0, 1 );
		var k = Amount * Amount * (3 - 2 * Amount);
		LocalRotation = closed * Rotation.FromYaw( OpenAngle * k );
	}
}
