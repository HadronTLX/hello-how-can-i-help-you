/// <summary>Etwas kommt dazwischen. Zwei Möglichkeiten, meistens zwei schlechte.</summary>
public sealed record Trouble( string Id, string Who, string Image, string Text, string First, string Second, int Cost );

/// <summary>Dinge aus dem Internet, zu bestellen am Laptop in der Küche.</summary>
public sealed record Offer( string Id, string Name, string About, int Price, bool Once );

public static class Online
{
	public static readonly Offer[] Offers =
	{
		new( "suppe", "Dosensuppe, drei Stück", "Für die Küche. Eine Dose am Abend: Energie +1.", 490, false ),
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
	/// <summary>{0} = Name.</summary>
	public static readonly string[] Innocent =
	{
		"{0} hat Ihren Laden heute zu Fuß betreten. Sie waschen sich die Hände. Sie waschen sich noch einmal die Hände.", "'{0}', sagen Sie in den Spiegel. Der Mund im Spiegel sagt: 'Welcher davon war das?'",
		"{0} hat Ihnen in die Augen gesehen, als der Knopf klickte. Jetzt sehen Sie selbst hinein. Man hält es nicht lange aus.", "Sie hätten bei {0} nachsehen können. Sie haben einen Augenblick lang gedacht: Lieber sicher als richtig.",
	};
	public static readonly string[] Knowing =
	{
		"Sie wussten, was {0} war. Sie haben das Wechselgeld gezählt. Es war sehr viel Wechselgeld.", "{0} hat sich zweimal bedankt. Irgendwo in der Stadt macht heute Nacht jemand die Tür auf. Der Schein in Ihrer Tasche ist noch feucht.",
	};
	public const string Confessed = "'Ich hab's gesehen', haben Sie zu Larry gesagt. Er hat genickt, als hätten Sie einen Witz gemacht. Er hat Ihnen sogar den Kakao umgerührt.";
	public const string Lied = "'Nicht gesehen', haben Sie zu Larry gesagt. Sie üben den Satz noch einmal. Er kommt ganz leicht. Er klingt schon fast wie von jemand anderem.";
	public const string Blind = "Larry hat gefragt, und Sie wussten es wirklich nicht. Sie gehen den Tag noch einmal durch. Jedes Gesicht. Bei keinem sind Sie sicher.";
	public const string ColdDoor = "Larry stand heute vor der Tür und hat gefroren. Es war Larry. Sie haben ihn durch die Scheibe frieren sehen.";
	public const string NoVet = "Eine Katze kostet so viel wie eine Nacht Schutz. Sie haben gerechnet. Sie rechnen sehr schnell.";
	public const string Called = "Er hat 'Danke' gesagt. Nicht 'Hilfe', nicht 'Warte'. Sie halten sich am Waschbecken fest. Es riecht nach Kakao.";
	public const string Stayed = "Sie haben heute einmal Nein gesagt, und es war das Richtige. Das Gesicht im Spiegel ist müde. Es ist Ihres.";
	public const string LarryGone = "Er war es noch, vorgestern. Er hat geklopft. Dann hat jemand anders geklopft, mit seinen Knöcheln.";
	public static readonly string[] Clean = { "Heute haben Sie niemandem geschadet. Sie suchen im Spiegel nach dem Haken. Da ist nur ein Gesicht.", "Ein müder Mensch, Zahnpasta am Kinn. Mehr zeigt der Spiegel heute nicht." };
	/// <summary>Das Leben davor, der Reihe nach.</summary>
	public static readonly string[] Memories =
	{
		"Früher hatten Sie statt der Kasse ein Headset. 'Hallo, wie kann ich Ihnen helfen?' Zweihundertmal am Tag. Sie sagen es heute noch im Schlaf.", "Ihre Mutter hat sonntags immer denselben Film gesehen. Sie hat jedes Mal geweint, an derselben Stelle. Sie haben nie gefragt, warum.",
		"In Ihrer alten Wohnung hörte man abends jemanden Klavier üben. Jahrelang. Als es aufhörte, haben Sie es erst nach Wochen bemerkt.", "Jemand hat Sie einmal geliebt. 'Du hörst allen zu, nur mir nicht', hat sie gesagt. Sie haben geantwortet: 'Wie kann ich dir helfen?'",
		"Ein Anrufer hat einmal elf Minuten lang nur geatmet. Nach Vorschrift darf man nach zehn auflegen.", "Er rief noch einmal an. Sie haben die Nummer erkannt. Sie haben ihn weitergeleitet, dorthin, wo niemand abnimmt.",
		"Dann wurde die Abteilung geschlossen. Zuhören können jetzt Maschinen. Zum Abschied bekam jeder einen Aktenkoffer mit Logo.", "Sie sind in den erstbesten Zug gestiegen. So wie der Mann im Film. Nur dass keiner neben dem Waggon herlief.",
		"Am Bahnhof hing ein Zettel: 'Kassierer gesucht. Wohnung vorhanden. Gut zuhören können.' Es war kein Name dabei. Es hat auch keiner nach Ihrem gefragt.", "Sie versuchen, sich an Ihren Namen zu erinnern. Auf dem Kittel steht: KASSE.",
	};
	public static readonly string[] Broken =
	{
		"Der im Spiegel sieht besser aus als Sie. Ausgeschlafen. Als hätte er schon gewonnen.", "'Du musst das nicht mehr machen', sagt Ihr Mund. Sie haben nichts gesagt.", "Er legt die Hand an die Scheibe. Sie ist warm. Von der anderen Seite.",
	};
}
