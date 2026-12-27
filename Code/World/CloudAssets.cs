/// <summary>
/// Cloud-Modelle, die die Szene benutzt. Cloud.Model trägt sie beim Kompilieren als Abhängigkeit ein,
/// damit s&amp;box sie auf jedem Rechner automatisch herunterlädt. Neue Cloud-Modelle hier ergänzen.
/// </summary>
public static class CloudAssets
{
	public static Model[] All() => new[]
	{
		Cloud.Model( "rust.supermarketshelvesa" ),
		Cloud.Model( "rust.supermarketcountera" ),
		Cloud.Model( "rust.supermarketmagazinestanda" ),
		Cloud.Model( "facepunch.street_lamp_short" ),
		Cloud.Model( "facepunch.terrace_houses_03" ),
		Cloud.Model( "facepunch.beer_bottle" ),
		Cloud.Model( "facepunch.vistatower01" ),
		Cloud.Model( "facepunch.vistatower01a" ),
		Cloud.Model( "facepunch.vistatower02" ),
		Cloud.Model( "facepunch.vistatower03" ),
		Cloud.Model( "facepunch.vistatower04" ),
		Cloud.Model( "facepunch.vistaflat01" ),
		Cloud.Model( "facepunch.vistaflat02" ),
		Cloud.Model( "facepunch.vistaflat03" ),
	};
}
