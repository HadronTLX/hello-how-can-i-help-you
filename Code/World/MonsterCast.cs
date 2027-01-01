/// <summary>Verleiht 3D-Figuren an alle, die eine brauchen. Hier stehen Meshes und Häute an einer Stelle.</summary>
[Title( "Monster Cast" ), Category( "Laden" ), Icon( "groups" )]
public sealed class MonsterCast : Component
{
	[Property] public List<MonsterMesh> Meshes { get; set; } = new();
	[Property] public List<Material> Skins { get; set; } = new();
	static MonsterCast current; static MonsterCast Current => current.IsValid() ? current : current = Game.ActiveScene?.GetAllComponents<MonsterCast>().FirstOrDefault();
	/// <summary>Neue Figur, noch unsichtbar.</summary>
	public static Monster Make( string name, int stage )
	{
		if ( Current is not { } c ) return null; var go = new GameObject( true, name ); go.Flags |= GameObjectFlags.NotSaved; var m = go.Components.Create<Monster>( false ); m.Meshes = c.Meshes; m.Skins = c.Skins; m.Use( stage ); return m;
	}
}
