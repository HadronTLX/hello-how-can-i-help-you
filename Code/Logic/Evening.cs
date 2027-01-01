/// <summary>Etwas, das vom Vorgänger übrig ist. Bild: textures/home/vor_{Image}.png</summary>
public sealed record Leftover( string Image, string Place, string Name, string Text, int Nerve );

/// <summary>Der Abend in der Wohnung: was gut tut, und was Paul dagelassen hat, der vor einem hier wohnte.</summary>
public static class Evening
{
	/// <summary>Ein Abend reicht für drei Dinge.</summary>
	public const int Hours = 3;
	public static readonly string[] Clock = { "Es ist zu spät. Die Augen fallen zu.", "Zeit für eine Sache.", "Zeit für zwei Sachen.", "Zeit für drei Sachen." };
	public static readonly string[] Bath =
	{
		"Sie lassen heißes Wasser ein. Eine halbe Stunde lang will niemand etwas von Ihnen.", "Unter Wasser hört man das Haus nicht. Sie bleiben länger unten, als nötig ist.", "Der Spiegel ist beschlagen. Jemand hat mit dem Finger etwas hineingeschrieben: GUTE NACHT. Von innen.",
		"Das Wasser wird kalt. Sie merken es erst, als Ihre Zähne klappern. Sie haben an nichts gedacht. Das war schön.", "Im Abfluss stecken Haare. Es sind Ihre. Sie ziehen sie heraus und lassen neues Wasser ein.",
	};
	/// <summary>Briefe an die Mutter. Keiner wird abgeschickt.</summary>
	public static readonly string[] Letters =
	{
		"'Liebe Mama, ich habe Arbeit. Es gibt eine Wohnung dazu. Man muss nur freundlich sein.' Sie legen ihn in die Schublade. Da liegt schon Papier. Nicht Ihres.", "'Liebe Mama, heute hat sich jemand bei mir bedankt. Ich wusste nicht, wohin mit den Händen.'",
		"'Liebe Mama, ich glaube, ich habe etwas Schlimmes getan. Es war mein Beruf. Gilt das?' Sie streichen den letzten Satz. Dann schreiben Sie ihn wieder hin.", "'Liebe Mama, sag mir, wie ich als Kind war. Ich kriege es nicht mehr zusammen. Ich brauche etwas, das nur wir zwei wissen.'",
		"'Liebe Mama, ich weiß, dass Du tot bist. Ich schreibe trotzdem. Es hilft, wenn man Liebe davorschreibt.'", "'Liebe Mama.' Weiter kommen Sie heute nicht. Es reicht auch so.",
	};
	/// <summary>Der Reihe nach, höchstens eines am Abend.</summary>
	public static readonly Leftover[] Paul =
	{
		new( "kittel", "spind", "Ein Kittel im Spind", "Grün wie Ihrer. Auf dem Schild steht PAUL. In der Tasche steckt ein Bon: ein Kaffee, zwei Becher. Er hat hier mit jemandem Kaffee getrunken. Irgendwie tröstet das.", 1 ),
		new( "napf", "unterm_tisch", "Ein Napf unter dem Küchentisch", "GISELA steht darauf, in derselben Schrift wie PAUL. Sie war also schon hier, bevor es Larrys Katze war. Sie hat schon einmal jemanden gehabt, der hier wohnte.", 1 ),
		new( "striche", "bettwand", "Striche an der Wand", "Vierundfünfzig. Immer fünf und fünf. Der letzte ist nur halb. Sie legen die Hand darauf. Jemand hat das hier vierundfünfzig Nächte lang geschafft.", 1 ),
		new( "foto", "bild", "Ein Foto hinter dem Bilderrahmen", "Zwei Männer vor Ihrer Kasse, Arm in Arm. Einer ist Paul. Der andere trägt auch Pauls Gesicht, nur schlechter. Hinten steht: Wir beide. Er sieht darauf nicht ängstlich aus. Er sieht aus wie jemand, der Besuch hat.", 0 ),
		new( "kassette", "film", "Eine Kassette für Sie", "'Hallo. Wenn du das hörst, hast du meine Wohnung. Er lügt nie, das ist das Schlimme. Frag ihn ruhig. Aber pass auf, wenn du anfängst, dich auf drei Uhr siebzehn zu freuen. Und gib der Katze zu fressen. Sie weiß Bescheid.'", 1 ),
		new( "zettel", "nachttisch", "Ein Zettel unter der Lampe", "'Er hat heute gelacht. Ich habe das so vermisst, dass jemand lacht. Ich weiß, was er ist. Ich mache ihm heute Nacht auf. Nicht, weil ich muss.' Darunter, in einer sehr ähnlichen Schrift: 'Danke.'", -1 ),
	};
	public const string PaulGone = "Sie haben alles gefunden, was von Paul übrig ist. Es passt in eine Schublade.";
}

/// <summary>Preise. Man kann mehr verlangen. Die Leute merken es.</summary>
public static class Prices
{
	public static readonly string[] Names = { "Normale Preise", "Alles 20 % teurer", "Alles 50 % teurer" };
	public static readonly string[] About = { "Die Leute sind, wie sie sind.", "Weniger Geduld, weniger Trinkgeld.", "Manche können nicht mehr alles bezahlen. Man sieht es ihnen an." };
	public static readonly float[] Factor = { 1, 1.2f, 1.5f };
	public static readonly string[][] Complain =
	{
		new[]{ "Seit wann kostet das denn so viel?", "Gestern war das noch billiger. Ich sag's nur.", "Sie auch? Jetzt machen Sie das auch?" },
		new[]{ "Das ist doch nicht Ihr Ernst. Da draußen stirbt alles, und Sie kleben neue Schilder?", "Für das Geld hab ich früher drei Tage gegessen.", "Sie verdienen sich dumm an uns. Und lächeln auch noch dabei." },
	};
	public static readonly string[] Pleased = { "Alles kostet mehr. Gut. Dann ist es mehr wert.", "Ich habe viel Geld. Es gehört jemandem. Nehmen Sie ruhig." };
	public const string PutBack = "Legt etwas zurück ({0}) und sagt: 'Ach, das hab ich ja noch zu Hause.' Das stimmt nicht. Das wissen Sie beide.";
	public const string Deed = "Du erkennst, wie man Münzen zählt, wenn sie nicht reichen. Erst schnell, dann langsam. {0} hat langsam gezählt. Du hast gewartet und aus dem Fenster gesehen.";
}
