/// <summary>Ein Produkt. Preis in Cent, Bild: textures/products/{Id}.png</summary>
public sealed record Product( string Id, string Name, int Price )
{
	public string Image => $"textures/products/{Id}.png";
}

public enum Sign { Fleisch, Haare, Zaehne, Haut, Augen, Geruch, Echo }

/// <summary>Ein Anzeichen, das nachts in den News bekannt wird.</summary>
public sealed record SignInfo( Sign Sign, string Title, string News, string Note, string[] Products, string[] Looks );

/// <summary>Was in der Nacht VOR diesem Tag im Fernsehen läuft.</summary>
public sealed record DayPlan( Sign NewSign, string AdProduct, string AdText, string PanicProduct, string PanicText, int Customers, int Walkers );

public static class Catalog
{
	static readonly Product[] list =
	{
		new( "sushi", "Sushi-Box", 790 ), new( "dietcola", "Diet Cola", 180 ), new( "broetchen", "Brötchen", 150 ), new( "mett", "Mett", 450 ),
		new( "osaft", "Orangensaft", 280 ), new( "zahnpasta", "Zahnpasta Weissblitz", 240 ), new( "kaffee", "Dosenkaffee", 220 ), new( "tabak", "Tabak", 690 ),
		new( "bier", "Bier", 160 ), new( "katzenfutter", "Katzenfutter", 320 ), new( "milch", "Milch", 140 ), new( "brot", "Brot", 290 ), new( "kaese", "Käse", 350 ),
		new( "eier", "Eier", 310 ), new( "aepfel", "Äpfel", 260 ), new( "nudeln", "Nudeln", 170 ), new( "tomatensosse", "Tomatensoße", 250 ),
		new( "schokolade", "Schokolade", 190 ), new( "zeitung", "Tagblatt", 220 ), new( "wasser", "Wasser", 110 ), new( "haarfarbe", "Haarfarbe Braun", 650 ),
		new( "muetze", "Wollmütze", 900 ), new( "kleber", "Sekundenkleber", 390 ), new( "lotion", "Hautmilch", 480 ), new( "pflaster", "Pflaster", 340 ),
		new( "sonnenbrille", "Sonnenbrille", 990 ), new( "augentropfen", "Augentropfen", 560 ), new( "deo", "Deo Arktis", 310 ), new( "salz", "Salz", 90 ),
		new( "kerzen", "Kerzen", 380 ), new( "batterien", "Batterien", 520 ), new( "leber", "Rohe Leber", 420 ), new( "volta", "VOLTA Energy", 240 ), new( "koingstrong", "Koingstrong", 290 ), new( "bepsi", "Bepsi", 170 ),
		new( "suppe", "Dosensuppe", 230 ), new( "tee", "Kräutertee", 270 ), new( "klebeband", "Klebeband", 290 ),
	};
	static readonly Dictionary<string, Product> byId = list.ToDictionary( x => x.Id );
	public static Product Get( string id ) => byId[id];
	public static IEnumerable<Product> All => list;

	public static readonly SignInfo[] Signs =
	{
		new( Sign.Fleisch, "Rohes Fleisch", "Sie brauchen Eiweiß. Sie essen es roh, noch auf dem Parkplatz.", "Kaufen rohes Fleisch: Mett, Leber.", new[]{ "mett", "leber" }, Array.Empty<string>() ),
		new( Sign.Haare, "Haarausfall", "Die Haare halten nicht. Sie fallen büschelweise aus. Betroffene färben nach oder tragen plötzlich Mützen.", "Haare fallen aus. Kaufen unauffällige Haarfarbe, tragen plötzlich Mützen.", new[]{ "haarfarbe", "muetze" }, new[]{ "hat", "patchy" } ),
		new( Sign.Zaehne, "Falsche Zähne", "Achten Sie auf das Lächeln. Es sind zu viele Zähne, und sie sitzen nicht fest.", "Zu viele Zähne, sitzen locker. Kaufen Kleber und Zahnpasta.", new[]{ "kleber", "zahnpasta" }, new[]{ "teeth" } ),
		new( Sign.Haut, "Lose Haut", "Die Haut trocknet aus und reißt. Sie wird eingecremt, geklebt, geflickt.", "Haut reißt. Kaufen Hautmilch, Pflaster, Klebeband.", new[]{ "lotion", "pflaster", "klebeband" }, new[]{ "peel" } ),
		new( Sign.Augen, "Schwarze Pupillen", "Ihre Pupillen schließen sich nicht mehr. Licht bereitet ihnen Schmerzen.", "Riesige Pupillen, vertragen kein Licht. Sonnenbrille, Augentropfen.", new[]{ "sonnenbrille", "augentropfen" }, new[]{ "eyes", "shades" } ),
		new( Sign.Geruch, "Süßlicher Geruch", "Was sie tragen, verdirbt. Sie überdecken den Geruch.", "Riechen süßlich. Kaufen Deo, Kerzen.", new[]{ "deo", "kerzen" }, Array.Empty<string>() ),
		new( Sign.Echo, "Echo", "Sie haben sprechen gelernt, indem sie zuhörten. Manche wiederholen sich. Manche wiederholen sich.", "Wiederholen ihre Sätze.", Array.Empty<string>(), Array.Empty<string>() ),
	};
	/// <summary>Läuft jeden Tag zwischendurch: der Drink, den man selbst trinkt.</summary>
	public const string DrinkSpot = "Koingstrong! Koing! Strong! Wer viel redet, braucht viel Energie.";
	public static SignInfo Info( Sign s ) => Signs[(int)s];

	/// <summary>Index 0 = Tag 1.</summary>
	public static readonly DayPlan[] Days =
	{
		new( Sign.Fleisch, "volta", "VOLTA Energy. Wach. Immer. Jetzt auch in Ihrem Laden!", "wasser", "Das Wasserwerk meldet Trübungen. Bitte halten Sie Trinkwasser im Haus.", 6, 1 ),
		new( Sign.Haare, "mett", "Metzgermeister Mett. So frisch, es zuckt noch! Diese Woche in aller Munde.", "batterien", "Für morgen sind Stromausfälle angekündigt. Halten Sie Batterien bereit.", 7, 2 ),
		new( Sign.Zaehne, "haarfarbe", "GLORIA Haarfarbe. Sei wieder du. Natürliches Braun für jedes Alter.", "salz", "Hausmittel des Tages: Salz auf der Türschwelle. Die Behörde kommentiert das nicht.", 7, 2 ),
		new( Sign.Haut, "zahnpasta", "Weissblitz. Lächeln! Alle sollen es sehen. ALLE.", "suppe", "Lieferengpässe erwartet. Die Behörde empfiehlt Konserven für drei Tage.", 8, 3 ),
		new( Sign.Augen, "lotion", "Hautmilch. Wie neue Haut. Fühlen Sie sich wohl in Ihrer.", "kerzen", "Das Stromnetz bleibt instabil. Stellen Sie Kerzen bereit.", 8, 3 ),
		new( Sign.Geruch, "sonnenbrille", "Sehen ist alles. Die neue Sonnenbrille. Auch bei Nacht.", "klebeband", "Dichten Sie Fenster und Türspalten ab. Klebeband genügt.", 9, 4 ),
		new( Sign.Echo, "deo", "Deo Arktis. Riech nach Mensch.", "batterien", "Halten Sie Taschenlampen bereit. Morgen Nacht bleibt es länger dunkel.", 9, 4 ),
	};
}
