/// <summary>Spielt WAVs aus Assets/sounds ohne Sound-Events.</summary>
public static class Sfx
{
	public static SoundHandle Play( string name, float volume = 1, float pitch = 1 )
	{
		var file = SoundFile.Load( $"sounds/{name}.wav" );
		if ( file is null ) return null;
		var h = Sound.PlayFile( file, volume, pitch );
		if ( h is not null ) { h.SpacialBlend = 0; h.ListenLocal = true; }
		return h;
	}
}
