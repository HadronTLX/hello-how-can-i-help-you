/// <summary>
/// Der Abend, an dem man Gisela folgt. Sie führt einen durch die Sackgasse zu jemandem, der kein Gesicht trägt.
/// Er hat Paul gekannt, der vorher hinter der Kasse stand. Hier wird klar, was die Skinwalker wollen und warum sie es kaputt machen.
/// </summary>
public static class Street
{
	public const int FirstDay = 4;
	public const string CatWaits = "Gisela sitzt an der Glastür und sieht über die Schulter zu Ihnen. Sie will nicht hinaus. Sie will, dass Sie mitkommen.", CatOutside = "Vor der Glastür sitzt Gisela. Sie kratzt nicht. Sie sieht Sie an und dann die Straße hinunter.";
	public const string Start = "Sie gehen hinterher, ohne Jacke. Gisela bleibt immer genau so weit vorn, dass Sie sie gerade noch sehen.";
	/// <summary>Was man unterwegs sieht, der Reihe nach.</summary>
	public static readonly string[] Way =
	{
		"Die Schule. Hinter einem Fenster brennt Licht, und jemand schreibt an die Tafel. Immer denselben Namen. Es ist keiner der Namen, die Sie kennen.", "Die Bäckerei. Hier hängen Zettel an der Scheibe, dicht an dicht. WER HAT GESEHEN? Sie lesen die Namen nicht. Sie kennen die Namen.",
		"Antons Tonne glüht noch. Auf dem Stuhl daneben liegt seine Mütze. Gisela macht einen Bogen darum.", "Larrys Haus. Oben geht kurz das Licht an, als hätte jemand Sie gehört. Dann geht es wieder aus, als hätte jemand sich geschämt.",
	};
	public const string Meet = "Vor dem alten Kino sitzt etwas auf den Stufen. Gisela faucht nicht. Sie legt den Kopf auf sein Knie, und eine sehr lange Hand streichelt sie, als wäre sie aus Papier.";
	public const string Name = "Der auf den Stufen";
	public static readonly string[] Talk =
	{
		"Bleib ruhig stehen. Ich trage heute niemanden. Ich wollte, dass du weißt, wie das aussieht.", "Sie heißt bei mir nicht Gisela. Bei mir heißt sie: Komm her. Sie ist die Einzige, die mich nicht verwechselt.",
		"Ihr glaubt, wir hassen euch. Ich habe sechs Jahre lang einer Frau beim Frühstück zugesehen. Sie hat das Ei immer von der falschen Seite geköpft. Ich habe gelernt, was Glück ist, und es war dieses Ei.",
		"Und dann war es nicht mehr genug, dass sie es hatte. Dann musste es mir gehören. Und wenn es mir gehört, darf es kein anderer haben. Auch sie nicht. Das ist kein Hunger. Ich wünschte, es wäre Hunger.",
		"Am nächsten Morgen saß ich da, und da war das Ei. Ich wusste genau, wie man es macht. Und es war niemand mehr da, dem man dabei zusehen konnte.", "Der vor dir hat mich auch gefunden. Paul. Die Katze hat ihn hergebracht. Er hat sich dazugesetzt. Jeden Abend. Er war so einsam, er hätte sich auch zu einem Briefkasten gesetzt.",
		"Er fand das schön, dass ihm einer zuhört. Und der eine, der ihm am besten zuhörte, hat angefangen, ihm ähnlich zu sehen.", "Jetzt hört er dir zu.",
	};
	public const string Sit = "Sich dazusetzen", Press = "Die Nummer der Agentur wählen", Go = "Gisela rufen und gehen";
	public const string SatDown = "Sie setzen sich. Die Stufe ist kalt. Eine Weile sagt keiner etwas, und es ist nicht schlimm. 'Wenn er an deiner Tür ist', sagt er, 'dann komme ich einmal. Einmal kann ich das. Frag mich nicht, was danach von mir übrig ist.'";
	public const string Pressed = "Sie wählen. Er hört das Tuten und nickt, als hätte er mit Ihnen gewettet und gewonnen. 'Halt ihr die Ohren zu', sagt er. 'Sie mag die Sirene nicht.' Gisela sieht Sie an. Sie sieht Sie danach lange nicht mehr an.";
	public const string Went = "Gisela kommt nicht. Erst als Sie schon an der Ecke sind, hören Sie ihre Pfoten. 'Gute Nacht', ruft er hinter Ihnen her. Er hat es geübt. Es klingt fast richtig.";
	public const string Window = "Sie drehen sich um. In Ihrem Schlafzimmer brennt Licht. Sie haben es ausgemacht. Im Fenster steht jemand im grünen Kittel und sieht zu Ihnen herunter. Er winkt Sie nach Hause.";
	public const string Home = "Sie gehen zurück. Etwas anderes haben Sie nicht. Oben ist niemand. Das Bett ist gemacht. Sie hatten es nicht gemacht.";
	/// <summary>Er hält sein Wort.</summary>
	public const string Stands = "Die Klinke geht nach unten, und dann geht sie langsam wieder hoch. Zwischen ihm und der Tür steht jemand ohne Gesicht, sehr dünn, mit ausgebreiteten Armen. 'Nicht diesen', hören Sie. Es ist kein Kampf. Es klingt wie zwei, die sich umarmen, und dann nur noch wie einer.";
	public const string StandsSleep = "Auf den Stufen vor dem Kino sitzt morgens niemand mehr. Gisela geht trotzdem hin.";
}
