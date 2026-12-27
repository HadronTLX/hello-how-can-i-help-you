/// <summary>Unsichtbares Hindernis (Grundfläche) für den Spieler.</summary>
[Title( "Blocker" ), Category( "Laden" ), Icon( "block" )]
public sealed class Blocker : Component
{
	[Property] public Vector2 Size { get; set; } = new( 40, 40 );

	protected override void DrawGizmos() => Gizmo.Draw.LineBBox( new BBox( new Vector3( -Size.x / 2, -Size.y / 2, 0 ), new Vector3( Size.x / 2, Size.y / 2, 60 ) ) );

	/// <summary>Schiebt einen Kreis aus der Fläche heraus.</summary>
	public Vector3 Push( Vector3 p, float radius )
	{
		var c = WorldPosition; var h = Size / 2; var d = new Vector2( p.x - c.x, p.y - c.y );
		var near = new Vector2( MathX.Clamp( d.x, -h.x, h.x ), MathX.Clamp( d.y, -h.y, h.y ) ); var off = d - near;
		if ( off.Length >= radius ) return p;
		if ( off.Length > .001f ) { var o = near + off.Normal * radius; return new Vector3( c.x + o.x, c.y + o.y, p.z ); }
		// Mittelpunkt liegt in der Fläche: kürzester Weg hinaus
		var dx = h.x + radius - MathF.Abs( d.x ); var dy = h.y + radius - MathF.Abs( d.y );
		return dx < dy ? new Vector3( c.x + MathF.CopySign( h.x + radius, d.x ), p.y, p.z ) : new Vector3( p.x, c.y + MathF.CopySign( h.y + radius, d.y ), p.z );
	}
}
