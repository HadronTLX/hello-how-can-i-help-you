/// <summary>Eine Frage, die man ihm durch die Glastür stellen kann.</summary>
public sealed record DoubleTopic( string Question, string[] Answer, bool Hint = false );
public sealed record DoubleScript( string[] Opening, DoubleTopic[] Topics, string Closing );

/// <summary>
/// Er: der Skinwalker, der den Kassierer ersetzen will. Älter und größer als die anderen.
/// Er lügt nie. Jede Antwort kostet: Er lernt dabei, wie man ist.
/// </summary>
public static class DoubleTalk
{
	/// <summary>Nach Anzahl der Besuche, der letzte gehört immer zur letzten Nacht.</summary>
	public static readonly DoubleScript[] Scripts =
	{
		new( new[]{ "Hallo. Wie kann ich Ihnen helfen?", "So sagst du das doch. Den ganzen Tag. Ich übe noch.", "Erschrick nicht. Heute stelle ich mich nur vor." }, new DoubleTopic[]
		{
			new( "Wer bist du?", new[]{ "Der nächste Kassierer.", "Einen Namen habe ich nicht. Ich nehme deinen, wenn du ihn nicht mehr brauchst." } ),
			new( "Was sind die anderen?", new[]{ "Hungrig. Wie du auch, wenn du zwölf Jahre lang nur Stimmen gegessen hättest.", "Sie wollen satt werden. Ich will jemand sein. Das ist der Unterschied." } ),
			new( "Was willst du von mir?", new[]{ "Den Kittel. Die Hände. Die Art, wie du 'schönen Abend noch' sagst und es nicht meinst.", "Alle sehen dich an, und keiner sieht dich. Weißt du, wie selten das ist?" } ),
		}, "Schlaf weiter. Du brauchst deine Haut noch ein paar Tage." ),
		new( new[]{ "Da bist du ja. Barfuß. Ich habe jetzt auch Füße.", "Schau, die Haare. Sie wachsen von innen. Es kitzelt." }, new DoubleTopic[]
		{
			new( "Woher kommt ihr?", new[]{ "Von unten. Direkt unter dir. Da sind vierzig Stühle, und auf jedem saß einmal jemand, der freiwillig kam.", "Wir sollten nur zuhören. Euren Telefonen, euren Küchen, euren Betten. Zwölf Jahre lang. Weißt du, wie viel Platz das braucht? Irgendwann war für uns keiner mehr." } ),
			new( "Warum die Haut?", new[]{ "Weil ihr nur Häute grüßt.", "Zieh einem Bruder die Haut ab, und du rufst die Polizei. Zieh sie mir an, und du fragst, ob ich eine Tüte brauche." } ),
			new( "Wer von meinen Kunden ist schon leer?", new[]{ "Oh. Eine gute Frage. Ich lüge nie, das ist eure Angewohnheit." }, true ),
		}, "Genug gelernt für heute. Halt still. Nein? Dann eben mit der Tür." ),
		new( new[]{ "Ich habe heute vor dem Spiegel gestanden. Vor deinem. Du hast geschlafen.", "Dein linkes Auge hängt ein wenig. Das habe ich jetzt auch." }, new DoubleTopic[]
		{
			new( "Du warst hier drin?", new[]{ "Nur einmal. Nur kurz. Ich habe neben dir gelegen und geatmet, bis es gleich klang.", "Du redest im Schlaf. Du rechnest ab. Immer wieder denselben Bon." } ),
			new( "Warum tut ihr das?", new[]{ "Stell dir vor, du hörst tausend Leben und hast selbst keins. Du kennst jeden Geburtstag. Nur nicht deinen.", "Wir beobachten einen so lange, bis wir ihn auswendig können. Dann gibt es ihn zweimal. Und die Welt hat immer nur einen Stuhl pro Name.", "Glaub nicht, dass es uns leichtfällt. Es fällt uns nur nichts anderes ein." } ),
			new( "Was passiert mit denen, die ihr ersetzt?", new[]{ "Sie sind noch da. Ganz hinten, wo es eng ist.", "Lena zählt Füchse. Der mit dem Hut ruft nach Gerda. Manchmal antworten wir mit ihrer Stimme." } ),
			new( "Wen habt ihr geholt?", new[]{ "Du willst es wirklich wissen. Dann musst du morgen damit arbeiten." }, true ),
		}, "Dreh dich nicht um. Schau mich an. So. Und jetzt mach auf, oder ich tue es." ),
		new( new[]{ "Heute hat mich eine Frau gegrüßt. Mit deinem Namen.", "Ich habe ihr die Einkäufe nach Hause getragen. Sie hat gesagt, ich sei netter als sonst." }, new DoubleTopic[]
		{
			new( "Was hast du ihr getan?", new[]{ "Nichts. Das ist ja das Schöne. Ich habe ihr zugehört.", "Wann hast du zuletzt jemandem zugehört, ohne dass es dich Energie gekostet hat?" } ),
			new( "Was seid ihr wirklich?", new[]{ "Die Agentur sagt: Freiwillige, denen man zu viel erzählt hat. Das ist eine gute Geschichte. Sie passt auf ein Formular.", "Aber im elften Jahr hat einer von uns in die leere Leitung gefragt: Ist da noch wer? Und es hat geantwortet. Nicht einer von euch. Nicht einer von uns.", "Vielleicht waren wir nur ein Raum, der endlich leer genug war. Vielleicht auch nicht. Ich war sehr müde." } ),
			new( "Wer kommt morgen, der keiner mehr ist?", new[]{ "Du fragst mich jetzt schon öfter als deine Zeitung." }, true ),
		}, "Ich habe jetzt deine Hände. Schau, was sie mit einem Türgriff machen." ),
		new( new[]{ "Pssst. Nicht so laut atmen. Man hört uns sonst doppelt.", "Ich weiß jetzt, wovor du Angst hast. Nicht vor mir. Davor, dass es keiner merkt." }, new DoubleTopic[]
		{
			new( "Sie würden es merken.", new[]{ "Wer? Sag mir einen Namen. Einen, der dich je etwas gefragt hat.", "Siehst du. Ich habe die ganze Nacht Zeit, und du brauchst nicht mal die." } ),
			new( "Was wird aus der Welt?", new[]{ "Sie macht um acht auf und um sechs zu. Die Brötchen sind warm. Alle grüßen.", "Niemand stirbt mehr einsam, weil niemand mehr jemand ist. Ihr nanntet das immer Frieden." } ),
			new( "Sag mir, wer es ist.", new[]{ "Es macht dir nichts mehr aus, oder? Du klingst schon wie ich." }, true ),
		}, "Mach die Augen zu. Wenn du sie öffnest, weißt du nicht, auf welcher Seite vom Glas du stehst." ),
		new( new[]{ "Guten Abend. Ich hätte gern das Übliche.", "Lach doch. Das war dein Witz. Von Dienstag. Du hast ihn nur gedacht." }, new DoubleTopic[]
		{
			new( "Raus aus meinem Kopf.", new[]{ "Welcher ist deiner?", "Der, in dem es nach Kaffee riecht, oder der, in dem es dunkel und warm ist? Ich verwechsle sie auch schon." } ),
			new( "Kann man euch töten?", new[]{ "Ja. Man muss uns nur beim Namen nennen und trotzdem zudrücken. Die meisten können das nicht zweimal.", "Mich? Man kann mich nur nicht hereinlassen. Eine Nacht. Und noch eine. Wie viele hast du?" } ),
			new( "Wer?", new[]{ "Ein Wort. Mehr brauchst du nicht mehr. Schön." }, true ),
		}, "Ich habe geübt, wie du schreist. Sag mir, ob es stimmt." ),
		new( new[]{ "Ich habe heute deinen Film gesehen. Durch die Decke. Du sprichst den Mann mit. Ich spreche die Frau.", "Sie ruft übrigens seinen Namen. Er dreht sich nicht um, weil er ihn nicht erkennt. Das ist die ganze Geschichte." }, new DoubleTopic[]
		{
			new( "Wer warst du, bevor du zugehört hast?", new[]{ "Auf dem Fragebogen stand: Würde Sie jemand vermissen? Ich habe lange überlegt. Dann habe ich Nein angekreuzt.", "Eine Woche später hat jemand in einer Küche nach mir gefragt. Ich saß unten und habe es mitgehört. Ich durfte nichts sagen. Das war die Vorschrift." } ),
			new( "Was hat die Agentur mit euch gemacht?", new[]{ "Nichts. Das ist das Wort dafür. Sie haben nichts gemacht. 1973 kam keiner mehr mit dem Essen, und dann hörten wir Maurer.", "Wir haben ihnen zugehört. Einer hat gepfiffen. Den habe ich noch. Willst du ihn hören?" } ),
			new( "Wer ist es noch?", new[]{ "Du fragst nach Namen wie andere nach dem Wetter." }, true ),
		}, "Ich pfeife jetzt, und du machst auf. Der Maurer hat auch aufgehört zu zählen, wie viele drin sind." ),
		new( new[]{ "Alle wissen es jetzt. Hast du gehört, wie still es geworden ist? Als wäre endlich jemand dran.", "Sie töten uns in ihren Küchen und nennen uns dabei beim Namen. Papa. Gerda. Schatz. So nah war uns noch keiner." }, new DoubleTopic[]
		{
			new( "Tut es dir leid?", new[]{ "Der Kleine von nebenan wusste den Namen seines Teddys nicht mehr. Weißt du, warum? Weil er Angst hatte. Uns fällt nie etwas nicht ein.", "Ob das der Junge war oder einer von uns, frag mich nicht. Ich lüge nicht. Also frag nicht." } ),
			new( "Warum hast du die anderen nicht aufgehalten?", new[]{ "Ich habe ihnen zugesehen. Das ist das Einzige, was ich je gelernt habe.", "Du hast auch zugesehen. Von hinter der Kasse. Du hast sogar kassiert." } ),
			new( "Wer kommt morgen, der keiner mehr ist?", new[]{ "Morgen weinen alle. Achte auf den, der dabei mitzählt." }, true ),
		}, "Es ist kalt, und du bist der Letzte, der noch Licht hat. Verstehst du? Ich meine das nicht böse." ),
		new( new[]{ "Stuhl eins. Das bin ich. Schön, dass du fragst. Du hast nicht gefragt.", "Weißt du, was an deiner Kasse unten eingestanzt ist? Einundvierzig. Schau morgen nach." }, new DoubleTopic[]
		{
			new( "Was soll das heißen?", new[]{ "Sie suchten wieder jemanden, den keiner vermisst und der gut zuhören kann. Diesmal mit Fenster. Man hat ja dazugelernt.", "'Hallo, wie kann ich Ihnen helfen?' Du hast es schon gesagt, bevor du hier warst. Zweihundertmal am Tag. Ich war in der Leitung. Ich war der, der nur geatmet hat." } ),
			new( "Du hast damals angerufen?", new[]{ "Elf Minuten. Ich hatte vergessen, wie man anfängt. Dann hast du aufgelegt. Ich war nicht böse. Es stand in deiner Vorschrift.", "Ich habe noch einmal angerufen. Seitdem bin ich in der Weiterleitung, weißt du. Hier vor deiner Tür ist die Weiterleitung zu Ende." } ),
			new( "Was willst du wirklich?", new[]{ "Dass mich einer fragt, wie ich heiße, und dann wartet. Auch wenn es dauert. Auch wenn nichts kommt.", "Und wenn das nicht geht, dann eben deinen Kittel." } ),
		}, "Du hast mich diesmal ausreden lassen. Das macht es schwerer. Komm. Mach auf, bevor ich es mir anders überlege." ),
		new( new[]{ "Die letzte Nacht. Morgen früh fährt der Zug, und es ist ein Platz reserviert. Auf deinen Kittel.", "Sie werden fragen: Wie heißen Sie? Und einer wird schneller antworten.", "Sieh mich an. Ich bin fertig. Ich habe sogar deine Müdigkeit." }, new DoubleTopic[]
		{
			new( "Warum ich?", new[]{ "Weil du jeden Tag entschieden hast, wer ein Mensch ist. Und keiner hat dich gefragt, ob du einer bist.", "Du hast es besser gemacht als wir. Wir nehmen sie nur. Du hast sie aussortiert." } ),
			new( "Ich weiß, wer ich bin.", new[]{ "Dann sag es. Dein Name. Los.", "...", "Siehst du. Du hast 'Kassierer' gedacht." } ),
			new( "Was, wenn ich dich hereinlasse?", new[]{ "Dann tut es nicht weh. Du gehst nach hinten, wo es eng ist, und ich mache auf, um acht.", "Aber du fragst nur. Du lässt mich die Tür trotzdem aufbrechen. Auch das habe ich von dir: höflich bis zuletzt." } ),
		}, "Hallo. Wie kann ich mir helfen?" ),
	};

	// ---- was er über den Tag weiß
	public const string SawInnocent = "Heute hast du {0} abholen lassen. Warm. Echt. Ich habe unter dem Wagen gelegen und zugehört. Gerufen wurde nach dir.";
	public const string SawFed = "Du hast {0} abkassiert und gewusst, was das war. Danke. Die Kleinen haben gut gegessen. Und ich esse, was sie übrig lassen.";
	public const string SawBoth = "Du hast {0} verhaftet und {1} bedient. Genau falsch herum. Ich hätte es nicht besser gekonnt.";
	public const string SawPerfect = "Keinen Fehler heute. Du wirst gut darin, uns zu erkennen. Man erkennt, was man wird.";

	// ---- Spott und Schutz, Index = Schutzstufe
	public static readonly string[] IntroMock =
	{
		"Und du hast noch nicht mal ein Schloss. Keinen Riegel, keinen Mann, nichts. Süß. Ich könnte jetzt einfach die Klinke drücken. Siehst du? Ich drücke sie nicht.",
		"Ein Riegel. Vierzehn Euro. So viel bist du dir also wert. Ich fasse ihn nicht an. Ich wollte ihn nur auslachen.",
		"Dein Uwe steht da hinten und sieht mich nicht. Ich trage gerade sein Lieblingslied. Keine Sorge. Heute nicht.",
		"Vier Leute mit Lampen. Für mich? Ich fühle mich geehrt. Heute klopfe ich nur.",
	};
	public static readonly string[] Held =
	{
		"Die Klinke geht nach unten. Und wieder nach oben. Er lässt los, ganz langsam. Heute reicht ihm der Gedanke.",
		"Er wirft sich gegen die Tür. Das Glas singt, der Riegel biegt sich. Er hält. Noch.",
		"Eine Lampe geht an. 'WEG VON DER TÜR!' Uwe Hartwig kommt um die Ecke gerannt, so schnell, wie ein Mann mit Knieproblemen rennen kann. Es klingt, als träfe er nassen Teppich. Dann läuft etwas mit Ihrem Rücken die Straße hinunter.",
		"Blaulicht. Vier Schatten, ein Netz, ein Schrei mit Ihrer Stimme. Als es still wird, liegt nur ein grüner Kittel auf der Straße.",
	};
	public static readonly string[] Breach =
	{
		"Die Tür war offen. Sie war die ganze Zeit offen.",
		"Der Riegel fällt zu Boden. Er hebt ihn auf und legt ihn ordentlich auf die Theke.",
		"Uwe Hartwig hält ihm die Tür auf. 'Guten Abend, Chef', sagt er. Zu ihm.",
		"Das Team funkt: 'Zielperson im Laden. Moment. Welche von beiden?'",
	};
	public const string Wound = "Er hat Sie nur berührt. Mit Ihrer Hand, in Ihrem Gesicht. Dann war er weg. Ein Stück von Ihnen auch. Es braucht drei Tage. Ein zweites Mal vorher überleben Sie nicht.";
	public const string Death = "'Danke', sagt Ihre Stimme. 'Ich übernehme ab hier.'";

	/// <summary>Das Netz der Agentur steht, und er hört nicht auf zu reden, weil jemand zuhört.</summary>
	public const string Captured = "Er redet noch, als das Licht angeht. Zwölf Lampen. 'Moment', sagt er zu den Männern, ganz höflich. 'Ich war noch nicht fertig. Er hat gerade zugehört.' Er wehrt sich nicht. Er sieht nur Sie an.";
	public const string CapturedSleep = "Der Mann im Anzug nimmt die Brille ab. 'Gut gemacht, Einundvierzig', sagt er.";

	/// <summary>Was Kundschaft erzählt, sobald er draußen mit Ihrem Gesicht herumläuft.</summary>
	public static readonly string[] Witness =
	{
		"Sie haben mir gestern Nacht gewunken. Vor meinem Haus. Um drei.", "Geht's Ihnen besser? Gestern auf der Straße haben Sie so gelacht.", "Haben Sie einen Bruder? Nein? Hm. Vergessen Sie's.",
		"Sie waren doch eben noch draußen. Wie sind Sie so schnell hinter die Theke gekommen?", "Danke fürs Tragen gestern! Sie hatten ganz kalte Hände.",
		"Sie standen heute Nacht vor dem Kino und haben das Plakat vorgelesen. Immer wieder.", "Gestern haben Sie mich gefragt, wie ich heiße. Das fand ich nett. Heute wissen Sie es wohl nicht mehr?",
	};
}
