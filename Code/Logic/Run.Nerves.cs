/// <summary>Nerven, Schuld, Spiegel und der Film am Abend.</summary>
public sealed partial class Run
{
	/// <summary>0 bis 10. Wer keine Nerven mehr hat, sieht Dinge und schließt schlecht ab.</summary>
	public int Nerves { get; private set; } = 9;
	void Nerve( int d ) => Nerves = Math.Clamp( Nerves + d, 0, MaxNerves );
	public string NervesText => Nerves switch { >= 8 => "ruhig", >= 6 => "angespannt", >= 4 => "zittrig", >= 2 => "am Ende", _ => "nicht mehr da" };
	/// <summary>Sieht man schon Dinge, die nicht da sind?</summary>
	public bool Seeing => Nerves <= 4;
	int guiltToday, memory, mirrorTurn; readonly List<string> deeds = new();
	void Deed( string text, int guilt ) { deeds.Add( text ); guiltToday += guilt; }
	/// <summary>0 = heute nichts Schlimmes getan. Nur dann bleibt das Spiegelbild das eigene.</summary>
	public int Guilt => guiltToday <= 0 ? 0 : Math.Min( 5, guiltToday + Innocents / 3 );

	/// <summary>Jeder Blick zeigt das Nächste: erst die Taten des Tages, dann das Leben davor.</summary>
	public string LookInMirror()
	{
		if ( mirrorTurn == 0 && deeds.Count == 0 && Day > 1 && Chance( .15 ) ) { mirrorTurn++; return Pick( Mirror.Clean ); }
		if ( mirrorTurn < deeds.Count ) return deeds[mirrorTurn++];
		mirrorTurn++; if ( Guilt > 0 && Nerves <= 3 && Chance( .5 ) ) return Pick( Mirror.Broken );
		return Mirror.Memories[memory++ % Mirror.Memories.Length];
	}

	/// <summary>Stücke der Wahrheit, die Skinwalker zurückgelassen haben.</summary>
	public List<string> Relics { get; } = new();
	bool filmSeen; public int FilmNights { get; private set; } public bool FilmSeen => filmSeen;
	/// <summary>Immer derselbe Film. Etwas Vertrautes. Gibt den Text zum Ende.</summary>
	public string WatchFilm() { if ( !filmSeen && Spend() ) { filmSeen = true; FilmNights++; Nerve( 1 ); } return Lore.FilmEnd[Math.Clamp( FilmNights - 1, 0, Lore.FilmEnd.Length - 1 )]; }
	public void Breathe() { if ( Spend() ) Nerve( 1 ); }
}
