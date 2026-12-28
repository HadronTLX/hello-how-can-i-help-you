/// <summary>Geld, Getränke, Bestellungen und Preise.</summary>
public sealed partial class Run
{
	/// <summary>Miete. Steigt jede Nacht, die Stadt braucht Geld.</summary>
	public int Rent => 900 + 250 * Math.Clamp( Day - 1, 0, 6 );

	public static readonly Security[] Protection =
	{
		new( "Kein Schutz", "Licht aus und hoffen.", 0, 0 ),
		new( "Türriegel", "Ein Techniker prüft Schloss und Rollladen.", 1400, 26 ),
		new( "Wachmann", "Ein Mann mit Lampe vor der Tür.", 2900, 46 ),
		new( "Agentur-Team", "Vier Leute. Keine Fragen.", 5200, 74 ),
	};

	public int DrinksToday { get; private set; }
	public int DrinkPrice => 290 + DrinksToday * 150;
	readonly List<string> ordered = new(); readonly HashSet<string> owned = new();
	public IReadOnlyCollection<string> Ordered => ordered;
	public bool Owns( string id ) => owned.Contains( id );
	readonly Dictionary<string, int> boughtCount = new(), boughtDay = new();
	/// <summary>Wie oft geliefert und seit wann. Damit steht es sichtbar in der Wohnung.</summary>
	public int Count( string id ) => boughtCount.GetValueOrDefault( id );
	public int DaysOwned( string id ) => boughtDay.TryGetValue( id, out var d ) ? Day - d : 0;
	public int Soups { get; private set; } = 3;
	/// <summary>Beruhigungstropfen stehen nur einen Tag da.</summary>
	public bool DropsHere => boughtDay.TryGetValue( "tropfen", out var d ) && d == Day;
	Security reserved = Protection[0];
	/// <summary>Schutz festlegen. Das Geld dafür gibt der Laptop nicht mehr her.</summary>
	public void Reserve( Security s ) => reserved = s;
	public int Spendable => Money - Price( reserved );
	/// <summary>Seit Aylin weg ist, kostet jede Lieferung extra.</summary>
	public int OfferPrice( Offer o ) => o.Price + (Gone.Contains( "paketbotin" ) ? 300 : 0);
	public bool CanOrder( Offer o ) => Spendable >= OfferPrice( o ) && !ordered.Contains( o.Id ) && !(o.Once && Owns( o.Id ));
	public void Order( Offer o ) { if ( !CanOrder( o ) ) return; Money -= OfferPrice( o ); ordered.Add( o.Id ); }
	/// <summary>Was heute früh vor der Tür lag.</summary>
	public string Parcel { get; private set; } = "";

	void Deliver()
	{
		if ( Wounded && Day - woundDay >= 3 ) Wounded = false;   // drei Tage, dann ist es nur noch eine Narbe
		calmed = false; filmSeen = false; mirrorTurn = 0; Parcel = "";
		if ( ordered.Count > 0 )
		{
			Parcel = (Gone.Contains( "paketbotin" ) ? "Ein Fremder hat geliefert: " : IsReplaced( "paketbotin" ) ? "Aylin hat geliefert. Sie stand schon seit Stunden da: " : "Aylin hat geliefert: ") + string.Join( ", ", ordered.Select( x => Online.Get( x ).Name ) ) + ".";
			foreach ( var id in ordered ) { if ( Online.Get( id ).Once ) owned.Add( id ); boughtCount[id] = Count( id ) + 1; boughtDay[id] = Day; if ( id == "suppe" ) Soups += 3; if ( id == "futter" ) CatFood += Gisela.TinsPerOrder; Nerve( id switch { "tropfen" => 3, "puzzle" or "pflanze" => 2, _ => 0 } ); }
			ordered.Clear();
		}
		CatDay();
		if ( Day > 1 ) { if ( Day > 3 ) Nerve( -1 ); if ( Owns( "radio" ) ) Nerve( 1 ); }
	}

	public int Lost { get; private set; }
	bool agencyAngry;
	int Loss( float share, int min ) => Math.Min( Money, (int)(Math.Max( min, Money * share ) / 10) * 10 );
	static string Euro( int cents ) => $"{cents / 100},{cents % 100:00} €";
	void Pay( int c ) { c = Math.Min( c, Money ); Money -= c; Lost += c; }
	public bool CanDrink => DrinksToday < DrinksPerDay && Money >= DrinkPrice && Energy < MaxEnergy;
	public void Drink() { if ( !CanDrink ) return; Money -= DrinkPrice; DrinksToday++; Energy = Math.Min( MaxEnergy, Energy + DrinkEnergy ); }
	public int Price( Security s ) => (int)(s.BasePrice * (1 + .1f * Math.Clamp( Day - 1, 0, 5 )) * (agencyAngry ? 1.4f : 1) / 50) * 50;
	public void Soup() { if ( Soups <= 0 ) return; Soups--; Energy = Math.Min( MaxEnergy, Energy + 1 ); }
	public bool CanAfford( Security s ) => Money >= Price( s );
}
