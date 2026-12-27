/// <summary>
/// Der Mann im schwarzen Anzug. Kommt am ersten Tag wie ein Kunde herein, legt nichts auf die Theke
/// und nimmt einem das normale Leben weg. Erst danach gibt es den Meldeknopf.
/// </summary>
public static class Agent
{
	public const int AfterCustomer = 3, Bullets = 2;
	public static readonly string[] Lines =
	{
		"Guten Tag. Kassieren Sie ruhig weiter. Lächeln Sie. Der Junge mit dem T-Shirt soll nichts merken.",
		"Etwas ersetzt die Bewohner dieser Stadt. Wir nennen es Skinwalker. Es trägt ihre Gesichter, und es geht hier einkaufen. Bei Ihnen.",
		"Einer nach dem anderen. Wen Sie heute satt machen, der holt heute Nacht den Nachbarn. Wir kommen nicht hinterher. Darum stehe ich hier.",
		"Sehen Sie genau hin. Augen, Zähne, Haare, Haut. Gehen Sie nah heran. Näher, als höflich ist.",
		"Unter Ihrer Theke ist jetzt ein Knopf. Wen Sie melden, den holen wir. Wir prüfen vorher nicht. Sie prüfen vorher.",
		"Er schiebt Ihnen einen gefalteten Zettel hin. Darunter liegt etwas Schweres, in ein Taschentuch gewickelt.",
		"Zwei Patronen. Nicht für die Kunden. Für den, der nachts kommt und so aussieht wie Sie.",
		"Sieben Tage, dann übernimmt die Armee. Ihr Vorgänger hatte dieselbe Pistole. Sie war noch geladen.",
	};
	/// <summary>Dieser Satz ist Erzählung, keine Rede.</summary>
	public const int NoteLine = 5;
	public const string Goodbye = "Ach, und: Schönen Abend noch.";
	public const string Unlocked = "Neu: Melden (2) und Untersuchen (4). Der Zettel steckt in Ihrem Notizbuch (Tab).";
	/// <summary>Tag 7: Er kommt noch einmal. Was er am ersten Tag versprochen hat, stimmt nicht.</summary>
	public const int SecondDay = 7, NetDay = 9;
	public static readonly string[] Second =
	{
		"Guten Tag. Sie leben noch. Ich habe im Büro dagegen gewettet. Nehmen Sie es nicht persönlich.",
		"Die Armee kommt nicht. Es gab eine, als ich Ihnen das gesagt habe. Jetzt gibt es viele Uniformen, und in manchen ist jemand.",
		"Seit heute Morgen läuft es im Radio. Alle wissen es. Es werden Leute hereinkommen, die etwas getan haben, das man nicht erzählen kann. Sie werden es Ihnen erzählen. Kassieren Sie weiter.",
		"In drei Nächten geben wir die Stadt auf. Am Morgen danach fährt ein Zug. Es ist nur einer, aber so wie es aussieht, werden Sie einen Platz bekommen.",
		"Und der, der aussieht wie Sie: Wir wollen ihn haben. Lebend. Er war der Erste. Er saß auf Stuhl eins.",
		"Er legt zwei Patronen auf die Theke. Und eine Karte, auf der nur steht: AB DER NEUNTEN NACHT.",
		"Dann steht unser Netz. Nehmen Sie das Agentur-Team. Stellen Sie ihm Fragen, mindestens zwei. Er kann nicht gehen, solange ihm jemand zuhört. Und Sie hören doch so gut zu.",
	};
	public const string SecondGoodbye = "Fragen Sie sich nie, warum wir gerade Sie eingestellt haben?";
	public const string SecondUnlocked = "Drei Nächte mehr. Ab Nacht 9: Agentur-Team und mindestens zwei Fragen, dann greifen sie zu.";
	public const string TrapNote = "Ab Nacht 9: Agentur-Team kaufen, ihm mindestens zwei Fragen stellen. Er kann nicht gehen, solange ihm jemand zuhört.";
	public static readonly string[] Note = { "Augen, Zähne, Haare, Haut. Mindestens eines stimmt bei ihnen nicht.", "Sie kennen das Gesicht, nicht die Adresse.", "Wen Sie satt machen, der holt den Nachbarn.", "Wen Sie melden, der kommt nicht zurück. Auch nicht, wenn Sie sich irren." };
}
