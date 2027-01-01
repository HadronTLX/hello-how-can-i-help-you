/// <summary>Mesh und Skelett einer Figur, gebaut von art_source/monster.py. Lage und Gewichte stecken gepackt im Text.</summary>
[AssetType( Name = "Monster", Extension = "monster", Category = "Laden" )]
public sealed class MonsterMesh : GameResource
{
	public int Vertices { get; set; }
	public List<Vector3> Joints { get; set; } = new();
	public List<int> Parents { get; set; } = new();
	public string VertexData { get; set; } = "";
	public string IndexData { get; set; } = "";
}

/// <summary>Haltungen der 3D-Figuren.</summary>
public enum Stance { Stand, Wave, Walk, Reach, Knock, Sit, Crouch, Struggle, Peer, Back }

/// <summary>
/// Eine Figur aus echtem 3D. In einer Welt aus Papier haben nur die Monster ein Volumen.
/// Mesh und Skelett kommen aus der .monster-Datei, bewegt wird hier: 16 Gelenke, jede Ecke hängt an höchstens zweien.
/// Die Verformung selbst rechnet die Grafikkarte.
/// </summary>
[Title( "Monster" ), Category( "Laden" ), Icon( "accessibility_new" )]
public sealed class Monster : Component
{
	/// <summary>0 = ohne Gesicht, 1 bis 5 = der Doppelgänger, wie er einem immer ähnlicher wird.</summary>
	[Property] public List<MonsterMesh> Meshes { get; set; } = new();
	[Property] public List<Material> Skins { get; set; } = new();
	[Property] public Color Tint { get; set; } = Color.White;
	public Stance Stance { get; set; }
	/// <summary>Wohin der Kopf sieht, oder nichts.</summary>
	public Vector3? Watch { get; set; }
	/// <summary>1 = ruhig, mehr = zuckt.</summary>
	public float Nervous { get; set; } = 1;
	/// <summary>Wie schnell eine neue Haltung eingenommen wird.</summary>
	public float Ease { get; set; } = 5;
	public int Stage { get; private set; } = -1;
	public void Use( int stage ) { stage = Math.Clamp( stage, 0, Meshes.Count - 1 ); if ( stage == Stage ) return; Stage = stage; Load(); }

	// die Gelenke, A ist seine rechte Seite (y < 0), B die linke
	const int Hip = 0, Chest = 1, Neck = 2, Head = 3, ArmA = 4, ElbowA = 5, HandA = 6, ArmB = 7, ElbowB = 8, HandB = 9, LegA = 10, KneeA = 11, FootA = 12, LegB = 13, KneeB = 14, FootB = 15;
	struct Corner
	{
		[VertexLayout.Position] public Vector3 Position; [VertexLayout.Normal] public Vector3 Normal; [VertexLayout.Tangent] public Vector4 Tangent; [VertexLayout.TexCoord] public Vector2 Uv;
		[VertexLayout.BlendIndices] public Color32 Bones; [VertexLayout.BlendWeight] public Color32 Weights;
	}
	static readonly string[] Names = { "becken", "brust", "hals", "kopf", "schulter_a", "ellbogen_a", "hand_a", "schulter_b", "ellbogen_b", "hand_b", "huefte_a", "knie_a", "fuss_a", "huefte_b", "knie_b", "fuss_b" };
	sealed class Loaded { public Model Model; public Vector3[] Joints; public int[] Parents; }
	static readonly Dictionary<MonsterMesh, Loaded> cache = new();
	Loaded body; SkinnedModelRenderer renderer; readonly Angles[] now = new Angles[16], want = new Angles[16]; float drop, wantDrop; static bool inWorld, tested; int settled; TimeSince twitch = 9; float twitchAt = 2; Angles twitchBy; bool fresh;

	static Loaded Read( MonsterMesh m, Material skin )
	{
		if ( cache.TryGetValue( m, out var l ) && l.Model.IsValid() && l.Model.BoneCount == 16 && l.Model.Bones.AllBones[3].Parent is null ) return l; var d = Convert.FromBase64String( m.VertexData ); var x = Convert.FromBase64String( m.IndexData ); l = new() { Joints = m.Joints.ToArray(), Parents = m.Parents.ToArray() }; const int S = 16;
		float Short( int o ) => (short)(d[o] | d[o + 1] << 8); float Half( int o ) => (ushort)(d[o] | d[o + 1] << 8) / 65535f; var corners = new List<Corner>( m.Vertices ); var index = new List<int>( x.Length / 2 );
		for ( var i = 0; i < m.Vertices; i++ )
		{
			var o = i * S; var n = new Vector3( (sbyte)d[o + 6], (sbyte)d[o + 7], (sbyte)d[o + 8] ).Normal; var t = new Vector3( -n.y, n.x, 0 ); t = t.Length < .01f ? Vector3.Left : t.Normal;
			corners.Add( new() { Position = new Vector3( Short( o ), Short( o + 2 ), Short( o + 4 ) ) / 200f, Normal = n, Tangent = new Vector4( t.x, t.y, t.z, 1 ), Uv = new( Half( o + 9 ), Half( o + 11 ) ), Bones = new Color32( d[o + 13], d[o + 14], 0, 0 ), Weights = new Color32( d[o + 15], (byte)(255 - d[o + 15]), 0, 0 ) } );
		}
		for ( var i = 0; i < x.Length; i += 2 ) index.Add( x[i] | x[i + 1] << 8 );
		var mesh = new Mesh( skin ); mesh.CreateVertexBuffer( corners.Count, corners ); mesh.CreateIndexBuffer( index.Count, index ); mesh.Bounds = new BBox( new Vector3( -70, -70, -50 ), new Vector3( 70, 70, 100 ) );
		var b = Model.Builder.AddMesh( mesh ); for ( var i = 0; i < 16; i++ ) b.AddBone( Names[i], l.Joints[i], Rotation.Identity, null );   // ohne Eltern: Die Kette rechnet OnPreRender, dann ist egal, ob s&box das absolut oder relativ liest
		l.Model = b.Create(); return cache[m] = l;
	}

	void Load()
	{
		if ( Meshes.Count == 0 || Meshes[Stage] is not { } m ) return; body = Read( m, Skins[Stage] );
		if ( !renderer.IsValid() ) { renderer = Components.Create<SkinnedModelRenderer>( Active ); renderer.Flags |= ComponentFlags.NotSaved | ComponentFlags.Hidden; } renderer.Model = body.Model; fresh = true;
	}

	protected override void OnEnabled() { if ( Stage < 0 ) Use( 1 ); else if ( renderer.IsValid() ) renderer.Enabled = true; fresh = true; }
	protected override void OnDisabled() { if ( renderer.IsValid() ) renderer.Enabled = false; }

	/// <summary>Hinstellen: Füße auf dem Boden, Blick in eine Richtung.</summary>
	public void Place( Vector3 feet, float yaw ) { WorldPosition = feet; WorldRotation = Rotation.FromYaw( yaw ); }
	/// <summary>Hinstellen und zu einem Punkt drehen.</summary>
	public void Face( Vector3 feet, Vector3 eye ) { Place( feet, Rotation.LookAt( (eye - feet).WithZ( 0 ) ).Yaw() ); Watch = eye; }

	void Aim()
	{
		for ( var i = 0; i < 16; i++ ) want[i] = default; wantDrop = 0; float t = Time.Now, s = MathF.Sin( t * .9f ), b = MathF.Sin( t * 1.3f ); var thin = Stage < 3;
		want[Hip] = new( 0, 0, s * 1.2f ); want[Chest] = new( thin ? 9 + b * 1.2f : 2 + b * .8f, 0, -s * 1.5f ); want[Neck] = new( thin ? 12 : 3, 0, 0 ); want[Head] = new( thin ? -16 : -3, 0, thin ? 11 : 4 );
		want[ArmA] = new( thin ? -7 : 0, 0, s ); want[ArmB] = new( thin ? -4 : 0, 0, s ); want[ElbowA] = new( thin ? -14 : -4, 0, 0 ); want[ElbowB] = new( thin ? -9 : -4, 0, 0 );
		switch ( Stance )
		{
			case Stance.Wave: want[ArmB] = new( -10, 0, 138 ); want[ElbowB] = new( 0, 0, 22 + 24 * MathF.Sin( t * 3.1f ) ); want[HandB] = new( 0, 0, 14 * MathF.Sin( t * 3.1f - .6f ) ); break;
			case Stance.Peer: want[ArmB] = new( -66, 0, -6 ); want[ElbowB] = new( -118, 0, -12 ); want[Head] = new( -8, 0, 6 ); break;
			case Stance.Walk: Steps( t * 5.2f, 24 ); break;
			case Stance.Back: Steps( t * 2.6f, 11 ); want[Head] = new( 4, 0, 16 ); break;
			case Stance.Reach: want[Chest] = new( 24, 0, 0 ); want[ArmA] = new( -92 + 5 * s, 0, 6 ); want[ArmB] = new( -84 - 5 * s, 0, -6 ); want[ElbowA] = new( -12, 0, 0 ); want[ElbowB] = new( -18, 0, 0 ); want[HandA] = want[HandB] = new( -24, 0, 0 ); Steps( t * 7, 20, false ); break;
			case Stance.Knock: want[ArmB] = new( -78 + 10 * MathF.Max( 0, MathF.Sin( t * 9 ) ) * (t % 6 < 1.2f ? 1 : 0), 0, 4 ); want[ElbowB] = new( -62, 0, 0 ); want[Chest] = new( 13, 0, 0 ); break;
			case Stance.Sit: wantDrop = 24; want[Hip] = new( 0, 0, 0 ); want[Chest] = new( 24 + b * 1.5f, 0, 2 ); want[Neck] = new( 10, 0, 0 ); want[LegA] = new( -84, 0, -9 ); want[LegB] = new( -80, 0, 11 ); want[KneeA] = new( 78, 0, 0 ); want[KneeB] = new( 72, 0, 0 ); want[ArmA] = new( -34, 0, 8 ); want[ElbowA] = new( -34, 0, 0 ); want[ArmB] = new( -46 + 5 * s, 0, 2 ); want[ElbowB] = new( -22 + 6 * b, 0, 0 ); break;
			case Stance.Crouch: wantDrop = 27; want[Hip] = new( 22, 0, 0 ); want[Chest] = new( 34 + b * 2, 0, 0 ); want[Neck] = new( 6, 0, 0 ); want[Head] = new( -44, 0, 13 + 6 * s ); want[LegA] = new( -128, 0, -24 ); want[LegB] = new( -128, 0, 24 ); want[KneeA] = new( 138, 0, 0 ); want[KneeB] = new( 138, 0, 0 ); want[ArmA] = new( -62, 0, 10 ); want[ArmB] = new( -62, 0, -10 ); want[ElbowA] = new( -8, 0, 0 ); want[ElbowB] = new( -8, 0, 0 ); break;
			case Stance.Struggle: want[Chest] = new( 14, 12 * MathF.Sin( t * 7 ), 9 * MathF.Sin( t * 9 ) ); want[Head] = new( -18 + 12 * MathF.Sin( t * 11 ), 14 * MathF.Sin( t * 8 ), 0 ); want[ArmA] = new( -20, 0, -62 + 9 * MathF.Sin( t * 13 ) ); want[ArmB] = new( -20, 0, 62 + 9 * MathF.Sin( t * 12 ) ); want[ElbowA] = new( -20, 0, -20 ); want[ElbowB] = new( -20, 0, 20 ); Steps( t * 9, 16, false ); break;
		}
		if ( Watch is { } eye && Stance != Stance.Back )
		{
			var local = WorldTransform.PointToLocal( eye ) - new Vector3( 0, 0, 66 - drop ); var a = Rotation.LookAt( local ).Angles(); var yaw = MathX.Clamp( a.yaw, -62, 62 ); var pitch = MathX.Clamp( a.pitch, -35, 40 ) - want[Chest].pitch - want[Hip].pitch;
			want[Neck] = new( pitch * .4f, yaw * .45f, 0 ); want[Head] = new( pitch * .6f, yaw * .55f, want[Head].roll );
		}
		// zu still, und dann ein Ruck
		if ( twitch > twitchAt ) { twitch = 0; twitchAt = Game.Random.Float( 1.2f, 5 ) / MathF.Max( .2f, Nervous ); twitchBy = new( Game.Random.Float( -14, 10 ), Game.Random.Float( -18, 18 ), Game.Random.Float( -26, 26 ) ); }
		if ( twitch < .09f ) want[Head] += twitchBy * MathF.Min( 1.4f, Nervous );
		void Steps( float p, float reach, bool arms = true )
		{
			float q = MathF.Sin( p ), k = MathF.Cos( p ); want[LegA] = new( -q * reach, 0, 0 ); want[LegB] = new( q * reach, 0, 0 ); want[KneeA] = new( MathF.Max( 0, k ) * reach * 1.5f, 0, 0 ); want[KneeB] = new( MathF.Max( 0, -k ) * reach * 1.5f, 0, 0 ); wantDrop = MathF.Abs( q ) * reach * .07f;
			if ( arms ) { want[ArmA] = new( q * reach * .7f - 5, 0, 0 ); want[ArmB] = new( -q * reach * .7f - 5, 0, 0 ); }
		}
	}

	protected override void OnPreRender()
	{
		if ( body is null || !renderer.IsValid() ) return; renderer.Tint = Tint; Aim(); var k = fresh ? 1 : MathX.Clamp( Time.Delta * Ease, 0, 1 ); var snap = MathX.Clamp( Time.Delta * 30, 0, 1 ); fresh = false;
		for ( var i = 0; i < 16; i++ ) now[i] = Angles.Lerp( now[i], want[i], i == Head && twitch < .16f ? snap : k ); drop = MathX.Lerp( drop, wantDrop, k );
		var J = body.Joints; var bones = body.Model.Bones.AllBones; var rot = new Rotation[16]; var at = new Vector3[16]; var world = WorldTransform;
		for ( var i = 0; i < 16; i++ )
		{
			var p = body.Parents[i]; rot[i] = p < 0 ? now[i].ToRotation() : rot[p] * now[i].ToRotation(); at[i] = p < 0 ? J[i] - Vector3.Up * drop : at[p] + rot[p] * (J[i] - J[p]);
			var bone = bones[i]; var here = new Transform( at[i], rot[i] ); renderer.SetBoneTransform( in bone, inWorld ? world.ToWorld( here ) : here );
		}
		// Laut Beschreibung erwartet s&box hier Weltkoordinaten, tatsächlich sind es die der Figur. Ändert sich das mit einem Update, merkt sie es selbst.
		if ( !tested && WorldPosition.Length > 30 ) { var root = bones[0]; if ( settled++ > 3 && renderer.TryGetBoneTransform( in root, out var got ) ) { tested = true; if ( got.Position.Distance( world.PointToWorld( at[0] ) ) > 12 ) { inWorld = !inWorld; Log.Info( "Monster: Knochen jetzt " + (inWorld ? "in Weltkoordinaten" : "relativ zur Figur") ); } } }
	}
}
