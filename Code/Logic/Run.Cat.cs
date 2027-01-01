/// <summary>Gisela.</summary>
public sealed partial class Run
{
	int vetDay = -9; bool vetPaid, vetGreeted, catDiedTonight;
	public bool CatDead { get; private set; }
	/// <summary>Wohnt Gisela bei einem?</summary>
	public bool CatHere { get; private set; }
	/// <summary>Ohne Tierarzt: Sie liegt nur noch da.</summary>
	public bool CatSick { get; private set; }
	public int CatFood { get; private set; }
	public bool CatHungry { get; private set; }
	/// <summary>Ist sie bei einem gestorben? Dann steht der Karton unter dem Fenster.</summary>
	public bool CatBuried { get; private set; }
	bool catNew, petted, sawHerOff, tellLarry; string catNight = ""; int waited;
	/// <summary>Erster Satz des Tages, wenn es um sie geht.</summary>
	public string CatMorning { get; private set; } = "";
	void CatMovesIn( bool sick = false ) { if ( CatDead ) return; if ( !CatHere ) CatFood = Gisela.StartFood; CatHere = true; CatSick = sick; }
	/// <summary>Nachts die Tür aufgemacht.</summary>
	public void LetCatIn() { CatMovesIn(); catNew = true; Nerve( 1 ); }
	public bool CanPet => CatHere && !petted && !CatHungry && !CatTurnedAway;

	/// <summary>Abends bei ihr sitzen. Wenn sie stirbt, ist das alles, was man tun kann.</summary>
	public string PetCat()
	{
		if ( petted ) return ""; petted = true; if ( CatSick ) { sawHerOff = true; deeds.Add( Gisela.MirrorStay ); return Gisela.Stay; }
		Nerve( 1 ); return Pick( Gisela.Pet );
	}

	/// <summary>Neuer Tag: fressen, warten, oder nicht mehr aufwachen.</summary>
	void CatDay()
	{
		petted = false; CatMorning = catNight; catNight = ""; if ( !CatHere ) return;
		CatHungry = CatFood <= 0; if ( CatFood > 0 ) CatFood--;
		if ( !ColleagueHere && CatMorning.Length == 0 && waited < Gisela.Waiting.Length ) CatMorning = Gisela.Waiting[waited++];
	}

	void CatDies( string text ) { CatDead = CatBuried = true; CatHere = CatSick = false; catNight = text; tellLarry = !colleagueWalker && ColleagueHere; }
	/// <summary>Was Gisela von jemandem an der Kasse hält: 1 faucht, -1 mag, 0 schläft. Sie irrt sich selten, aber sie irrt sich.</summary>
	int CatThinks( bool walker ) => !CatHere || CatSick || CatHungry ? 0 : Chance( walker ? .36 : .05 ) ? 1 : !walker && Chance( .22 ) ? -1 : 0;
	/// <summary>Kratzt heute Nacht Gisela an der Tür?</summary>
	public bool CatTonight { get; private set; }
	bool catCame; public void CatDone() => CatTonight = false;
	public void SawCat() => Rumors.Add( (Day + 1, "Nachts gesehen", "Gisela hat um 4:41 Uhr an der Glastür gekratzt.") );
	bool toldCat;
	/// <summary>Was Gisela morgens an der Glastür sieht. Ganz sicher ist sie sich nicht immer.</summary>
	public string CatAtDoor { get; private set; } = ""; public bool CatHissesAtLarry => CatAtDoor == Gisela.AtDoorWalker;
}
