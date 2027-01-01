/// <summary>Der Weg hinter Gisela her, und was man am Ende der Straße tut.</summary>
public sealed partial class Run
{
	bool followed; int catAngry = -9;
	/// <summary>Will Gisela heute Abend, dass man mitkommt?</summary>
	public bool CatLeads => !followed && Day >= Street.FirstDay && !CatDead && !CatSick && !CatHungry;
	/// <summary>Hat man sich dazugesetzt? Dann steht er einmal zwischen einem und der Tür.</summary>
	public bool Friend { get; private set; }
	public bool FriendStood { get; private set; }
	/// <summary>Gisela spricht gerade nicht mit einem.</summary>
	public bool CatTurnedAway => Day - catAngry < 3;
	/// <summary>0 dazusetzen, 1 melden, 2 gehen.</summary>
	public string MeetFriend( int choice )
	{
		if ( followed ) return ""; followed = true; Rumors.Add( (Day, "Auf den Stufen", "Paul hatte den Laden vor mir. Jemand hat ihm so gut zugehört, bis er ihm ähnlich sah.") ); if ( !CatHere && !CatDead ) { CatMovesIn(); catNew = true; }
		switch ( choice )
		{
			case 0: Friend = true; Nerve( 2 ); deeds.Add( Mirror.SatDown ); return Street.SatDown;
			case 1: Caught++; Threat = Math.Max( 0, Threat - 8 ); Nerve( -2 ); catAngry = Day; Deed( Mirror.CalledStreet, 2 ); return Street.Pressed;
			default: return Street.Went;
		}
	}
}
