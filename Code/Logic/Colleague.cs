/// <summary>
/// Larry, der Kollege. Zeigt am ersten Tag alles. Danach steht er jeden Morgen vor der Glastür,
/// und man muss entscheiden, ob er es noch ist. Was er am ersten Tag erzählt, ist der Schlüssel.
/// </summary>
public static class Colleague
{
	public const string Name = "Larry";
	public static readonly string[] Lesson =
	{
		"Moin! Du bist also der Neue. Ich bin Larry. Ich weiß nichts von irgendeinem Auftrag, ich räum hier nur Regale ein.",
		"Also: Leute kommen rein, legen Zeug hin, du kassierst. Klingt leicht. Ist es auch. Meistens.",
		"Ich bin jeden Morgen um acht da. Mit Kakao, ich trink keinen Kaffee, davon krieg ich Ausschlag. Zu Hause wartet Gisela. Katze. Ohne Fell. Sie kann nichts dafür.",
		"Und das Shirt? Kapitän Krümel! Der einzige Held, der immer lacht. Ich hab sieben davon. Eins für jeden Tag.",
		"Wenn ich mal klopfe und du nicht sicher bist: Frag mich was. Bei dem, was gerade los ist, bin ich nicht beleidigt.",
		"So. Schließ die Glastür auf, dann geht's los. Ich bleib hier und pass auf dich auf.",
	};
	/// <summary>Notizbuch.</summary>
	public static readonly string[] Facts = { "Nacktkatze heißt Gisela.", "Trägt immer Kapitän Krümel. Der lacht immer.", "Trinkt Kakao, nie Kaffee (Ausschlag).", "Kommt jeden Morgen um acht." };

	public static readonly string[] Knock = { "Moin! Machst du auf? Schweinekalt hier.", "Hey, ich bin's. Larry. Acht Uhr, wie immer.", "Klopf klopf. Dein Lieblingskollege friert." };
	public static readonly string[] KnockWalker = { "Guten Morgen. Ich bin Larry. Ich arbeite hier.", "Mach auf. Es ist acht. Es ist immer acht.", "Hallo. Lass mich rein. Du lässt mich doch immer rein." };
	public const string KnockAfterDream = "Moin. Hab beschissen geschlafen. Hab geträumt, du ... egal. Tut mir seitdem hier weh. *Er reibt sich die Brust.*";
	public const string KnockAfterRefusal = "Ernsthaft, gestern? Ich stand eine Stunde im Regen. Lass mich heute rein, ja?";

	/// <summary>Frage, menschliche Antworten, falsche Antworten.</summary>
	public static readonly (string Question, string[] Human, string[] Walker)[] Tests =
	{
		( "Wie geht's Gisela?", new[]{ "Hat mir aufs Kissen gekotzt. Also bestens.", "Friert. Ich hab ihr einen Pulli gestrickt. Kein Wort darüber." }, new[]{ "Gisela? Meiner Mutter geht es gut. Danke der Nachfrage.", "Sie ist jetzt innen. Da ist es wärmer.", "Sie hat gut geschmeckt. Geschlafen. Gut geschlafen." } ),
		( "Soll ich dir einen Kaffee machen?", new[]{ "Willst du mich umbringen? Kakao, Mann.", "Kaffee? Ich? Hast du mir überhaupt mal zugehört?" }, new[]{ "Ja. Schwarz. Heiß. Ich trinke ihn wie alle.", "Kaffee ist gut. Davon werden die Hände ruhig.", "Gern. Kakao. Kaffee. Was sage ich sonst?" } ),
		( "Was war gestern hier los?", new[]{ "Du hast geschwitzt, ich hab Dosen gestapelt. Ein Tag wie jeder andere, leider.", "Der eine mit dem Blick, weißt du noch? Hab ich nachts noch dran gedacht." }, new[]{ "Gestern war es hell und du hast hinter dem Tisch gestanden.", "Viele sind reingekommen. Nicht alle sind rausgekommen.", "Ich war gestern jemand anderes. Müde, meine ich." } ),
	};

	public const string LetInHuman = "Danke, Mann. Ich hab dir Kakao mitgebracht. (+2 Energie)";
	public const string LetInWalker = "Danke. Es ist warm bei dir. Ich räume jetzt ein. Und aus.";
	public const string RefuseHuman = "Dein Ernst? ... Okay. Verstehe ich sogar. Dann bis morgen.";
	public const string RefuseWalker = "Er hört auf zu lächeln. Das Gesicht rutscht einen Fingerbreit nach unten. Dann geht er, rückwärts, ohne sich umzudrehen.";

	/// <summary>Flüstert einmal am Tag. Der echte warnt vor Skinwalkern, der falsche vor Menschen.</summary>
	public static readonly string[] Whisper = { "Psst. Bei dem würde ich nachfragen.", "Der stand eben minutenlang vor dem Kühlregal. Ohne zu blinzeln.", "Irgendwas stimmt da nicht. Bauchgefühl.", "Guck mal auf die Hände. Oder ins Gesicht. Guck einfach hin." };

	/// <summary>Tipps am ersten Tag, der Reihe nach.</summary>
	public static readonly string[] Tips =
	{
		"Da kommt wer! Stell dich hinter die Kasse (E). Und schau dir die Leute an, nicht nur die Ware.",
		"Klick eine Ware an und frag nach. Kostet dich 1 Energie, aber manche verplappern sich.",
		"Kommt dir normal vor? Abkassieren. Kommt dir falsch vor? Melden. Aber wen du meldest, den siehst du nie wieder.",
		"Tab ist dein Notizbuch. Merk dir, was die Stammkunden kaufen. Die ändern sich nicht. Eigentlich.",
		"Mit 'Reden' kommst du richtig ins Gespräch. Je öfter du mit jemandem redest, desto mehr erzählt er dir.",
		"Müde? Q, Koingstrong. Aber höchstens zwei am Tag, sonst kippst du um. Ich spreche aus Erfahrung.",
	};

	/// <summary>Der Albtraum. Je näher er kommt, desto weniger ist er Larry.</summary>
	public static readonly string[] Dream =
	{
		"Psst. Nicht erschrecken. Du schläfst doch.", "Du hast mir den Schlüssel gegeben. Weißt du das nicht mehr?", "Gisela wollte mitkommen. Sie mag dich. Sie sagt, du riechst schon fast richtig.",
		"Schau weg. Bitte. Ich kann das nicht, wenn du schaust.", "Du hast mich doch reingelassen. Du lässt mich doch immer rein.",
	};
	public const string DreamShot = "Er fällt nicht wie ein Monster. Er fällt wie Larry. 'Aber ich bin's doch', sagt er.";
	public const string DreamCaught = "Seine Hand liegt auf Ihrem Mund. Sie riecht nach Kakao.";
	public const string WakeShot = "Sie wachen auf. Kein Blut. Keine Pistole. Unter Ihrem Kissen liegt nur Ihre Hand, zur Faust geballt. Der Zeigefinger zuckt noch.";
	public const string WakeCaught = "Sie wachen auf. Sie sind allein. Auf dem Nachttisch steht eine Tasse. Leer. Noch warm.";
}
