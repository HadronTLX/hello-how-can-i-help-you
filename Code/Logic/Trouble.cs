/// <summary>Etwas kommt dazwischen. Zwei Möglichkeiten, meistens zwei schlechte.</summary>
public sealed record Trouble( string Id, string Who, string Image, string Text, string First, string Second, int Cost );

/// <summary>Dinge aus dem Internet, zu bestellen am Laptop in der Küche.</summary>
public sealed record Offer( string Id, string Name, string About, int Price, bool Once );

public static class Online
{
	public static readonly Offer[] Offers =
	{
		new( "suppe", "Dosensuppe, drei Stück", "Für die Küche. Eine Dose am Abend: Energie +1.", 490, false ),
		new( "futter", "Katzenfutter, vier Dosen", "Für Gisela. Sie frisst eine am Tag.", 590, false ),
		new( "tropfen", "Beruhigungstropfen", "Nerven +3. Schmecken nach Pfefferminz und Aufgeben.", 790, false ),
		new( "puzzle", "Puzzle, 1000 Teile Himmel", "Nerven +2. Ein Teil fehlt immer.", 590, false ),
		new( "pflanze", "Zimmerpflanze", "Nerven +2. Endlich etwas, das langsam stirbt.", 990, true ),
		new( "radio", "Kleines Radio", "Nerven +1 jede Nacht. Eine Stimme, die nicht klopft.", 1890, true ),
		new( "lampe", "Tageslichtlampe für die Theke", "Untersuchen kostet nur noch 1 Energie.", 2290, true ),
		new( "schild", "Schild: BITTE HABEN SIE GEDULD", "Kundschaft lässt sich mehr gefallen.", 1290, true ),
		new( "riegel", "Stahlriegel", "Schutz +10, jede Nacht, für immer.", 2690, true ),
		new( "kamera", "Kamera für die Straße", "Zeigt morgens manchmal, wer nachts stillstand.", 2490, true ),
	};
	public static Offer Get( string id ) => Offers.First( x => x.Id == id );
	/// <summary>Kundenbewertungen am unteren Rand. Je später, desto schlimmer.</summary>
	public static readonly string[] Reviews =
	{
		"★★★★★ 'Kam pünktlich, gerne wieder.'", "★★★★ 'Kam pünktlich. Der Bote hat lange gewunken.'", "★★★★★ 'Es hat uns alle satt gemacht.'", "★ 'Mein Mann bestellt seit seinem Tod sehr viel.'",
		"★★★★★ 'Hallo. Ich bin ein Kunde. Ich bin zufrieden.'", "★★★★★ 'Hallo. Ich bin ein Kunde. Ich bin zufrieden.'", "'Diese Bewertung wurde von Ihrem Konto geschrieben: Mach heute Nacht auf.'",
		"★ 'Hat noch jemand offen? Bitte. Irgendjemand?'", "★★★ 'Der Spiegel ist gut. Es ist nur niemand drin.'", "'Es sind keine weiteren Bewertungen vorhanden. Es sind keine weiteren Kunden vorhanden.'",
	};
}

/// <summary>
/// Was der Badezimmerspiegel mit einem macht. Zuerst die Taten des Tages, danach Erinnerungen an das Leben davor.
/// Das fremde Gesicht zeigt sich nur nach Tagen, an denen man etwas Schlimmes getan hat (Run.Guilt).
/// </summary>
public static class Mirror
{
	/// <summary>Der erste Blick, bevor man näher herangeht. Index = Schuld, 0 bis 5.</summary>
	public static readonly string[] Glance =
	{
		"Du erkennst dich. Braune Haare, grüner Kittel, müde Augen. Merk dir das.", "Du erkennst dich. Einen Augenblick zu spät.", "Du erkennst dich fast.", "Du erkennst jemanden. Du kommst nicht auf den Namen.", "Du erkennst ihn. Er erkennt dich zuerst.", "Du erkennst nichts mehr. Es lächelt trotzdem.",
	};
	public const string Hurt = "Du erkennst dich an dem Riss in der Wange. Gestern hättest du dich noch ohne ihn erkannt.";
	/// <summary>{0} = Name.</summary>
	public static readonly string[] Innocent =
	{
		"Du erkennst diesen Blick. {0} hat dich so angesehen, als es noch wie ein Scherz klang.", "Du erkennst den Mund, der '{0}' gemeldet hat. Er war so ruhig dabei.",
		"Du erkennst, was {0} zuletzt gesehen hat. Das hier. Genau dieses Gesicht, unter genau dieser Lampe.", "Du erkennst den Augenblick wieder. {0} stand ganz still, und du hättest nachsehen können. Er war lang genug.",
	};
	public static readonly string[] Knowing =
	{
		"Du erkennst jetzt jeden von ihnen. {0} war einer, und du wusstest es. Du hast das Wechselgeld gezählt.", "Du erkennst den Hunger wieder. {0} hatte ihn auch. Er steht dir gut. Der Schein in deiner Tasche ist noch feucht.",
	};
	public const string Confessed = "Du erkennst den, der 'Ich hab's gesehen' gesagt hat. Larry hat ihm geglaubt, dass es dafür einen Grund gibt. Such ihn. Er wartet.";
	public const string Lied = "Du erkennst eine Lüge, wenn du sie siehst. Sie hat deine Augen. 'Nicht gesehen', übt sie. 'Nicht gesehen.'";
	public const string Blind = "Du erkennst niemanden mehr sicher. Du gehst den Tag noch einmal durch, Gesicht für Gesicht. Bei deinem bleibst du hängen.";
	public const string ColdDoor = "Du erkennst das Zittern. Larry hat so gezittert, draußen, hinter der Scheibe. Du hattest es warm.";
	public const string NoVet = "Du erkennst, wie schnell du rechnest. Eine Katze, eine Nacht Schutz. Es hat keine zwei Sekunden gedauert.";
	public const string Called = "Du erkennst deine Hand. Sie hat den Knopf gedrückt. Er hat 'Danke' gesagt. Halt dich ruhig am Waschbecken fest. Es riecht nach Kakao.";
	public const string Stayed = "Du erkennst dich. Zum ersten Mal seit Langem sofort. Du hast heute Nein gesagt, und es war das Richtige.";
	public const string ToldHuman = "Du erkennst den, der es gesagt hat. Es hat nichts leichter gemacht, auch nicht für die, die wegen {0} gefragt haben. Aber du kannst hinsehen. Einen Augenblick lang.";
	public const string ToldWalker = "Du erkennst jemanden, der recht hatte. Wegen {0} hat trotzdem jemand geweint. Recht haben sieht genauso aus wie Unrecht haben. Dieselben Augenringe.";
	public const string LiedKin = "Du erkennst, wie ruhig dein Mund ist. 'Heute nicht gesehen.' {0} steht noch in der Kassenrolle, mit Uhrzeit.";
	public const string Asked = "Du erkennst den Druck noch auf deinem Handrücken. Eine fremde Hand hat mitgedrückt. Sie war nicht kalt.";
	public const string North = "Du erkennst jemanden, der heute niemanden verraten hat. Oder die ganze Stadt. Das sagt dir dann schon einer.";
	public const string SatDown = "Du erkennst Staub auf deiner Hose, von einer Stufe. Du hast neben einem gesessen und warst nicht allein. Das darfst du keinem erzählen. Erzähl es hier.";
	public const string CalledStreet = "Du erkennst, was die Katze gesehen hat. Sie hat es vor dir gewusst.";
	public const string LarryGone = "Du erkennst es jetzt erst. Vorgestern war er es noch. Er hat geklopft. Dann hat jemand anders geklopft, mit seinen Knöcheln.";
	public static readonly string[] Clean = { "Du erkennst einen müden Menschen mit Zahnpasta am Kinn. Mehr ist da heute nicht. Such nicht weiter.", "Du erkennst dich und wartest auf den Haken. Es kommt keiner. Heute hast du niemandem geschadet." };
	/// <summary>Das Leben davor, der Reihe nach.</summary>
	public static readonly string[] Memories =
	{
		"Du erkennst den Satz auf deinen Lippen. 'Hallo, wie kann ich Ihnen helfen?' Früher hattest du dabei ein Headset auf. Zweihundertmal am Tag.", "Du erkennst deine Mutter um die Augen herum. Sonntags sah sie immer denselben Film. Sie hat jedes Mal geweint, an derselben Stelle. Du hast nie gefragt, warum.",
		"Du erkennst eine Melodie. In der alten Wohnung hat abends jemand Klavier geübt, jahrelang. Als es aufhörte, hast du es erst nach Wochen bemerkt.", "Du erkennst den Mund, der gesagt hat: 'Wie kann ich dir helfen?' Sie hatte gerade gesagt: 'Du hörst allen zu, nur mir nicht.'",
		"Du erkennst dieses Atmen. Ein Anrufer hat einmal elf Minuten lang nur geatmet. Nach Vorschrift darf man nach zehn auflegen.", "Du erkennst die Nummer. Er rief noch einmal an, und du hast ihn weitergeleitet, dorthin, wo niemand abnimmt.",
		"Du erkennst den Aktenkoffer. Den bekam jeder zum Abschied, mit Logo. Zuhören können jetzt Maschinen.", "Du erkennst den Mann am Zugfenster. So bist du hier angekommen. Nur dass keiner neben dem Waggon herlief.",
		"Du erkennst den Zettel vom Bahnhof wieder. 'Kassierer gesucht. Wohnung vorhanden. Gut zuhören können.' Es hat niemand nach deinem Namen gefragt.", "Du erkennst dich an dem, was auf dem Kittel steht. Da steht: KASSE.",
	};
	public static readonly string[] Broken =
	{
		"Du erkennst, dass er besser aussieht als du. Ausgeschlafen. Als hätte er schon gewonnen.", "Du erkennst deine Stimme. 'Du musst das nicht mehr machen', sagt sie. Du hast nichts gesagt.", "Du erkennst die Hand an der Scheibe. Sie ist warm. Von der anderen Seite.",
	};
}
