/// <summary>
/// Larry, der Kollege. Zeigt am ersten Tag alles. Danach steht er jeden Morgen vor der Glastür,
/// und man muss entscheiden, ob er es noch ist. Was er am ersten Tag erzählt, ist der Schlüssel.
/// </summary>
public static class Colleague
{
	public const string Name = "Larry";
	public static readonly string[] Lesson =
	{
		"Moin! Du bist also der Neue. Ich bin Larry. Ich räum hier Regale ein, sitz rum und bin für die Stimmung zuständig.",
		"Also: Leute kommen rein, legen Zeug hin, du kassierst. Klingt leicht. Ist es auch. Meistens.",
		"Ich bin jeden Morgen um acht da. Mit Kakao, ich trink keinen Kaffee, davon krieg ich Ausschlag. Zu Hause wartet Gisela. Katze. Ohne Fell. Die geht nie raus, viel zu kalt. Wenn die mal irgendwo an der Tür kratzt, ist bei mir was passiert.",
		"Und das Shirt? Kapitän Krümel! Der einzige Held, der immer lacht. Ich hab sieben davon. Eins für jeden Tag.",
		"Ich wohn gleich hier in der Straße, Nummer 1. Siehst du von deinem Schlafzimmer aus. Deine Wohnung ist oben, Tür hinten rechts, Treppe rauf.",
		"So. Schließ die Glastür auf, dann geht's los. Ich setz mich da links hin und pass auf dich auf.",
	};
	/// <summary>Notizbuch.</summary>
	public static readonly string[] Facts = { "Nacktkatze heißt Gisela.", "Trägt immer Kapitän Krümel. Der lacht immer.", "Trinkt Kakao, nie Kaffee (Ausschlag).", "Kommt jeden Morgen um acht.", "Gisela geht nie raus. Kratzt sie irgendwo, ist Larry etwas passiert." };

	public static readonly string[] Knock = { "Moin! Machst du auf? Schweinekalt hier.", "Hey, ich bin's. Larry. Acht Uhr, wie immer.", "Klopf klopf. Dein Lieblingskollege friert." };
	public static readonly string[] KnockWalker = { "Guten Morgen. Ich bin Larry. Ich arbeite hier.", "Mach auf. Es ist acht. Es ist immer acht.", "Hallo. Lass mich rein. Du lässt mich doch immer rein." };
	public const string KnockAfterDream = "Moin. Hab beschissen geschlafen. Hab geträumt, du ... egal. Tut mir seitdem hier weh. *Er reibt sich die Brust.*";
	/// <summary>Larry merkt lange nichts. Bis Tag 6 hat alles eine nette Erklärung.</summary>
	public static readonly string[] KnockEarly = { "Moin! So ruhig draußen heute. Alle im Urlaub, schätze ich. Gönn ich denen.", "Moin! Vor Nummer vier stehen Schuhe auf der Straße. Barfuß heim, hab ich auch schon geschafft.", "Moin! Die vom Kirchberg winken neuerdings alle. Schön, oder? Die Leute werden wieder netter.", "Moin! Ich hab uns Kakao gemacht. Gisela hat auf den Deckel gesabbert, das bringt Glück." };
	/// <summary>Ab Tag 7 kommt es bei ihm an.</summary>
	public static readonly string[] KnockLate = { "Moin. Ich hab das Radio gehört. Das mit dem Urlaub ... die waren gar nicht im Urlaub, oder?", "Moin. Ich hab heute bei allen geklingelt. Nur um Hallo zu sagen. Hat keiner aufgemacht.", "Moin. Du wusstest das alles schon, oder? Warum hast du nichts gesagt? ... Nee. Schon gut. Ich hätt's auch nicht hören wollen." };
	// ---- am Morgen nach der Bitte um Geld für den Tierarzt
	public const string VetPaid = "Moin! Sie hat gefressen! Der Tierarzt sagt, so eine zähe Katze hat er noch nie gesehen. Ich soll dich von ihr anfauchen. Das ist Liebe.";
	public const string VetPaidWalker = "Guten Morgen. Der Tierarzt war sehr freundlich. Ich habe ihn behalten. Der Katze geht es wie mir.";
	public const string VetRefused = "Moin. ... Der Tierarzt hat gesagt, ohne Geld kann er nur zugucken. Ich bin dir nicht böse, ehrlich. Ist ja auch dein Geld. Sie schläft jetzt viel.";
	public const string VetRefusedWalker = "Guten Morgen. Du hast Nein gesagt. Das habe ich mir gemerkt. Die Katze braucht jetzt nichts mehr. Sie ist sparsam geworden.";
	public const string CatDied = "Moin. Gisela ist heute Nacht ... Ich dachte erst, sie schläft. Ich hab sie in Kapitän Krümel gewickelt. In den vom Sonntag. Kann ich trotzdem reinkommen? Ich weiß sonst nicht, wohin.";
	public const string CatDiedWalker = "Guten Morgen. Die Katze ist tot. Das ist traurig. Ich mache jetzt das Gesicht dafür.";
	public const string AfterStay = "Moin. Ich bin noch da. Hab ich dir ja versprochen. ... Darf ich heute einfach nur sitzen?";
	public const string AfterStayFact = "Sie haben ihn gebeten zu bleiben. Er ist geblieben.";
	public const string RefusedNight = "Unten vor dem Laden steht Larry im Regen. Er schaut zu Ihrem Fenster hoch und hebt den Daumen. Als wäre alles in Ordnung. Dann geht er los, und jemand geht hinter ihm her.";
	public const string KnockAfterRefusal = "Ernsthaft, gestern? Ich stand eine Stunde im Regen. Lass mich heute rein, ja?";

	/// <summary>Frage, menschliche Antworten, falsche Antworten.</summary>
	public static readonly (string Question, string[] Human, string[] Walker)[] Tests =
	{
		( "Wie geht's Gisela?", new[]{ "Hat mir aufs Kissen gekotzt. Also bestens.", "Friert. Ich hab ihr einen Pulli gestrickt. Kein Wort darüber." }, new[]{ "Gisela? Meiner Mutter geht es gut. Danke der Nachfrage.", "Sie ist jetzt innen. Da ist es wärmer.", "Sie hat gut geschmeckt. Geschlafen. Gut geschlafen." } ),
		( "Soll ich dir einen Kaffee machen?", new[]{ "Willst du mich umbringen? Kakao, Mann.", "Kaffee? Ich? Hast du mir überhaupt mal zugehört?" }, new[]{ "Ja. Schwarz. Heiß. Ich trinke ihn wie alle.", "Kaffee ist gut. Davon werden die Hände ruhig.", "Gern. Kakao. Kaffee. Was sage ich sonst?" } ),
		( "Was war gestern hier los?", new[]{ "Du hast geschwitzt, ich hab Dosen gestapelt. Ein Tag wie jeder andere, leider.", "Der eine mit dem Blick, weißt du noch? Hab ich nachts noch dran gedacht." }, new[]{ "Gestern war es hell und du hast hinter dem Tisch gestanden.", "Viele sind reingekommen. Nicht alle sind rausgekommen.", "Ich war gestern jemand anderes. Müde, meine ich." } ),
		( "War Gisela heute Nacht bei dir?", new[]{ "Klar. Liegt seit elf auf meinem Gesicht.", "Wo soll sie sonst sein? Die hat meine ganze Decke." }, new[]{ "Ja. Sie lag die ganze Nacht auf mir. Ganz still.", "Natürlich. Sie war zu Hause. Alle waren zu Hause." } ),
	};
	/// <summary>Index der Katzenfrage. Wer nachts am Fenster war, kennt die Antwort schon.</summary>
	public const int CatTest = 3;
	public const string CatRan = "Nee! Die ist mir abgehauen, durchs Klofenster! Hast du sie gesehen? Sag, dass du sie gesehen hast.";
	public const string CatSight = "Eine Katze ohne Fell. Sie kratzt mit beiden Pfoten an der Scheibe. Das ist Gisela. Gisela geht nie raus.";
	public const string CatGone = "Sie sieht über Ihre Schulter, die Straße hinauf, zu Larrys Haus. Dann faucht sie und rennt in die andere Richtung.";
	public const string CatIgnored = "Etwas kratzt noch eine Weile. Dann hört es auf. Sie werden nie erfahren, was es war.";

	public const string LetInHuman = "Danke, Mann. Ich hab dir Kakao mitgebracht. (+2 Energie)";
	public const string LetInWalker = "Danke. Es ist warm bei dir. Ich räume jetzt ein. Und aus.";
	public const string RefuseHuman = "Dein Ernst? ... Okay. Verstehe ich sogar. Dann bis morgen.";
	public const string RefuseWalker = "Er hört auf zu lächeln. Das Gesicht rutscht einen Fingerbreit nach unten. Dann geht er, rückwärts, ohne sich umzudrehen.";

	/// <summary>Flüstert einmal am Tag. Der echte warnt vor Skinwalkern, der falsche vor Menschen.</summary>
	public static readonly string[] Whisper = { "Du, hat der Fieber? Der sieht so ... geh mal nett auf den ein.", "Der stand eben minutenlang vor dem Kühlregal. Ohne zu blinzeln. Tolle Augen, muss man sagen.", "Der hat mich heute 'Kollege' genannt. Zu dem Regal. Süß, oder?", "Irgendwie riecht der nach Keller. Vielleicht Winzer." };

	/// <summary>Tipps am ersten Tag, der Reihe nach.</summary>
	public static readonly string[] Tips =
	{
		"Da kommt wer! Stell dich hinter die Kasse (E). Und schau dir die Leute an, nicht nur die Ware.",
		"Klick eine Ware an und frag nach. Kostet nichts, nur Geduld. Wer genervt ist, gibt kein Trinkgeld.",
		"Siehst du? Läuft. Bon stimmt, Leute zufrieden, 1 drücken, fertig. Ein ganz normaler Laden.",
		"Tab ist dein Notizbuch. Merk dir, was die Stammkunden kaufen. Die ändern sich nicht. Eigentlich.",
		"Wer war denn der Anzug? Steuer? Du bist ja ganz blass. ... Red ruhig mit den Leuten (3). Das hilft immer.",
		"Müde? Q, Koingstrong. Aber höchstens zwei am Tag, sonst kippst du um. Ich spreche aus Erfahrung.",
	};

	/// <summary>Nach einem bedienten Skinwalker, einmal in ein paar Tagen. Er fragt es ganz arglos.</summary>
	public const string AskHuman = "Du, sag mal, ich bin ja manchmal blöd, aber: Der eben, hatte der nicht irgendwie zu viele Zähne? Und du nimmst einfach das Geld und sagst schönen Abend. Hast du das nicht gesehen? Oder ist das normal, und nur ich hab's nicht gewusst?";
	public const string AskWalker = "Das war nett von dir, den zu bedienen. Er hatte solchen Hunger. Es gibt hier wenige, die so freundlich zu uns sind. Zu uns allen, meine ich. Allen Leuten.";
	public const string AnswerSeen = "'Ach so', sagt er. 'Na, wenn du das weißt, dann wird das schon seinen Grund haben. Du machst das ja schon länger.' Er lächelt. Er glaubt Ihnen wirklich.";
	public const string AnswerBlind = "'Dann hab ich mir das eingebildet', sagt er erleichtert. 'Ich schlaf auch zu wenig. Gut, dass du aufpasst.'";
	public const string AnswerWalkerAsk = "'Man sieht es ihnen an', sagt er. 'Wenn man weiß, wie sich das von innen anfühlt.' Dann räumt er weiter ein.";
	public const string AnswerWalkerNod = "Er nickt auch. Genau gleich lang wie Sie. Genau gleich tief.";

	/// <summary>Er kann nicht mehr. Gisela ist tot, die Nachbarn sind fort.</summary>
	public const string Plea = "Hast du kurz? ... Ich hab heute die ganze Straße abgeklappert. Da ist keiner mehr. Gisela ist weg. Ich hab das alles so lange nicht verstanden, und jetzt krieg ich es nicht mehr aus dem Kopf. Unter deiner Theke ist doch dieser Knopf. Kannst du die nicht für mich rufen? Ich krieg das allein nicht hin. Bitte. Du bist mein Freund.";
	public const string PleaCalled = "Sie drücken. Er setzt sich auf seinen Hocker und wartet, die Hände auf den Knien, wie beim Zahnarzt. Als die Männer kommen, steht er auf, damit sie es leichter haben. 'Danke', sagt er. 'Machst du morgen den Kakao? Einer muss ja.' Er ist kein Skinwalker. Das haben Sie gewusst.";
	public const string PleaStay = "'Nein', sagen Sie. Sie gehen um die Theke herum. Das haben Sie noch nie getan, während offen war. Sie setzen sich neben ihn auf den Boden. Lange sagt keiner etwas. Dann lehnt er den Kopf an Ihre Schulter. 'Okay', sagt er irgendwann. 'Morgen um acht?' Er schläft ab heute im Lager. Sie lassen das Licht an.";
	public static readonly string[] MercyDream =
	{
		"Hey. Nicht erschrecken, ich bin's nur.", "Es war gar nicht schlimm. Die waren nett. Einer hat nach Gisela gefragt.", "Ich wollte nur wissen, ob du klarkommst. Du guckst so.",
		"Du hast gemacht, worum ich dich gebeten hab. Warum weinst du dann?", "Du hättest auch Nein sagen können. Hab ich nicht gewusst. Hast du es gewusst?",
	};
	public const string MercyCaught = "Er setzt sich auf die Bettkante, wie jemand, der nicht stören will. Er bleibt, bis Sie aufwachen.";
	public const string MercyShot = "Er sieht an sich hinunter. 'Ach Mensch', sagt er. 'Zweimal?'";
	public const string WakeMercy = "Sie wachen auf. Auf dem Nachttisch steht eine Tasse Kakao. Kalt, mit Haut. Es ist Ihre Handschrift auf dem Zettel: Einer muss ja.";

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
