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
		IsOpen = open; if ( !open && Amount < .03f ) return;   // war noch gar nicht auf
		Sfx.Play( "door", Volume, (open ? 1 : .86f) * (Seconds > 1 ? .55f : 1) );
	}
	protected override void OnUpdate()
	{
		if ( Automatic && ShopGame.Current is { Walking: true } g ) SetOpen( g.Player.Feet.WithZ( 0 ).Distance( Middle.WithZ( 0 ) ) < (IsOpen ? 70 : 54) );   // zwei Grenzen, sonst flattert sie
		Amount = MathX.Clamp( Amount + Time.Delta / Seconds * (IsOpen ? 1 : -1), 0, 1 );
		var k = Amount * Amount * (3 - 2 * Amount);
		LocalRotation = closed * Rotation.FromYaw( OpenAngle * k + (Shake > 0 ? MathF.Sin( Time.Now * 47 ) * 2.2f * Shake * MathF.Max( 0, MathF.Sin( Time.Now * 5 ) ) : 0) );
	}

	/// <summary>Breite des Türblatts ab dem Scharnier und wohin es geschlossen zeigt.</summary>
	[Property] public float Width { get; set; } = 40.8f;
	[Property] public Vector3 LeafSide { get; set; } = Vector3.Right;

	/// <summary>Schiebt jemanden vor dem Türblatt her, statt es durch ihn hindurchzudrehen.</summary>
	public Vector3 Push( Vector3 p, float radius )
	{
		if ( Amount < .02f || Amount > .98f && !IsOpen ) return p;
		var h = WorldPosition; var dir = (WorldRotation * LeafSide).WithZ( 0 ).Normal; var to = (p - h).WithZ( 0 );
		var near = dir * MathX.Clamp( to.Dot( dir ), 0, Width ); var off = to - near; if ( off.Length >= radius ) return p;
		var side = new Vector3( -dir.y, dir.x, 0 ) * MathF.Sign( OpenAngle );   // in Öffnungsrichtung
		return (h + near + (off.Length > .5f ? off.Normal : side) * radius).WithZ( p.z );
	}
}
