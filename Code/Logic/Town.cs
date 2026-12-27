/// <param name="Words">Was die Person sagt, wenn sie unschuldig abgeholt wird.</param>
/// <param name="Left">Was auf der Theke liegen bleibt.</param>
/// <param name="House">Was man später vor dem dunklen Haus sieht.</param>
public sealed record Home( string Street, int No, string Since, string Words, string Left, string House )
{
	public string Address => $"{Street} {No}";
}
/// <summary>Lit = bewohnt, Cold = etwas wohnt darin, Dark = abgeholt.</summary>
public enum HomeState { Lit, Cold, Dark }

/// <summary>Jeder in dieser Stadt hat einen Namen und ein Haus. Vier Straßen zu je fünf Häusern, alle vom Fenster hinter der Kasse zu sehen.</summary>
public static class Town
{
	public static readonly string[] Streets = { "Lindenstraße", "Hafengasse", "Nordring", "Kirchberg" };
	public static readonly Dictionary<string, Home> Homes = new()
	{
		["krause"] = new( "Lindenstraße", 4, "seit einunddreißig Jahren", "Aber die Schicht. Wer macht denn heute die Schicht? Sagen Sie Gerda ... nein. Sagen Sie ihr nichts.", "Ein Hut. Innen steht mit Kugelschreiber: Für meinen Nachtmenschen. G.", "Im Flur brennt kein Licht mehr. Gerda hatte immer gesagt, er soll es anlassen." ),
		["albers"] = new( "Lindenstraße", 6, "seit dem Krieg", "Schätzchen, das ist ein Missverständnis. Konrad ist allein. Er kriegt die Dose nicht auf. Schätzchen?", "Eine Dose Katzenfutter. Der Deckel ist schon halb offen, damit es schneller geht.", "Hinter der Scheibe sitzt ein alter Kater. Er sieht jeden Abend zur Tür." ),
		["jonas"] = new( "Lindenstraße", 8, "seit Mia auf der Welt ist", "Die Kinder sitzen im Auto! Bitte! Der Motor läuft noch, sie sitzen im Auto!", "Ein Kassenbon mit einer Kinderzeichnung hinten drauf. Drei Leute. Einer hat sehr lange Arme.", "Die Schaukel bewegt sich. Mia und Ben sind bei der Agentur. Es heißt, sie klopfen dort an jede Tür. Dreimal." ),
		["monteur"] = new( "Lindenstraße", 10, "seit dem Frühjahr", "Wenn ich nicht zurück an den Mast gehe, wird es dunkel in der ganzen Straße. Hören Sie? In der ganzen Straße.", "Ein Schraubenzieher. Der Griff ist noch warm.", "Seit er weg ist, flackern hier die Laternen. Niemand weiß mehr, welches Kabel wohin führt." ),
		["sandner"] = new( "Lindenstraße", 12, "seit der Praxiseröffnung", "Zählen Sie nach. Zählen Sie meine Zähne! Es sind zweiunddreißig! Zählen Sie doch wenigstens nach!", "Ein Terminkärtchen mit Ihrem Namen. Dienstag, neun Uhr. Kostenlos.", "Am Klingelschild hängt ein Zettel: Praxis vorübergehend geschlossen. Jemand hat 'vorübergehend' durchgestrichen." ),
		["lena"] = new( "Hafengasse", 3, "seit zwei Jahren", "Frag mich nach dem Fuchs! Du weißt das doch! Frag mich nach dem Fuchs!", "Eine Zeichnung. Ein Fuchs und ein Dachs in einem Laden. Der Dachs trägt Ihren Kittel.", "Die Zeichnungen hängen noch im Fenster. Auf keiner hat der Fuchs ein Gesicht." ),
		["timo"] = new( "Hafengasse", 5, "seit das Gerüst steht", "Merle wartet unten am Bus. Sie denkt sonst, ich hab sie sitzen lassen. Bitte, jemand muss ihr das sagen.", "Sechs Schrauben in einer Butterbrottüte. Regal, steht darauf.", "Ein Mädchen steht vor der Tür. Sie kommt jeden Abend. Sie heißt Merle." ),
		["musiker"] = new( "Hafengasse", 7, "solange der Verstärker hält", "Heute wären Leute gekommen. Heute hätte ich wirklich ... egal. Egal.", "Ein Plektrum. Darauf steht: ZUGABE.", "Unten im Keller summt noch der Verstärker. Niemand hat den Stecker gezogen." ),
		["gustav"] = new( "Hafengasse", 9, "seit immer. Wie mein Vater.", "Ich hab doch nur Bier geholt. Ich hab doch nur Bier geholt.", "Ein Haken, sorgfältig in Kork gesteckt. Damit sich keiner sticht.", "Das Boot liegt voll Regen. Am Steg wartet eine Angel, und etwas zieht daran." ),
		["wanda"] = new( "Hafengasse", 11, "seit zwanzig Jahren", "Und die Kartoffeln? Wer gibt denn den Alten die Kartoffeln? Die zahlen doch nie, das wissen Sie doch gar nicht!", "Ein Schuldenheft. Siebzehn Namen. Alles durchgestrichen und mit Herzchen versehen.", "Das Obst liegt noch in den Kisten. Es ist über Nacht nicht verfault. Es ist über Nacht verschwunden." ),
		["demir"] = new( "Nordring", 21, "seit neunundneunzig", "Mein Freund! Ich bin es doch! Nordring! NORDRING! Sie wissen doch, was das heißt!", "Drei Pässe in einer Plastiktüte. In einem steckt ein leeres Foto. Es hätte Ihres sein sollen.", "Oben brennt eine Kerze. Seine Frau hat für drei gedeckt. Ein Teller war für Sie." ),
		["paketbotin"] = new( "Nordring", 23, "seit ich hier fahre", "Ich steh im Halteverbot, ich hab noch vierzig Pakete, ich hab keine Zeit für ... Moment. Moment, das ist ernst?", "Ein Paket. Es ist an Sie adressiert. Ein Paar Handschuhe. 'Weil Sie immer so kalte Hände haben. A.'", "Vor der Tür stapeln sich Pakete. In einem davon klingelt seit Stunden ein Telefon." ),
		["eli"] = new( "Nordring", 25, "seit dem ersten Semester", "Ich hab morgen Prüfung. Ich hab dafür gelernt. Ich hab diesmal wirklich gelernt.", "Elf Euro in Kleingeld, abgezählt in Türmchen. Er wollte nie anschreiben lassen.", "Aus dem Zimmer im vierten Stock übt jemand laut: 'Guten Tag, ich bin Eli.' Immer wieder." ),
		["studentin"] = new( "Nordring", 27, "seit Tante Ruth nicht mehr aufmacht", "Meine Tante wird fragen, wo ich bin. Oder das, was da drin ist. Bitte lassen Sie nicht zu, dass es fragt.", "Ein Schlüssel mit einem Anhänger: Für Pia, falls ich mal nicht aufmache.", "Die Tür steht einen Spalt offen. Eine alte Stimme ruft freundlich nach Pia. Pia ist nicht mehr da." ),
		["vertreter"] = new( "Nordring", 29, "seit acht Wochen, Zimmer 14", "Rufen Sie meine Frau an! Die Nummer ist ... sie ist ... ich weiß sie doch, ich weiß sie doch sonst immer!", "Ein Musterschloss. Es hat keinen Schlüssel. Das war der Witz daran.", "In Zimmer 14 klingelt um sieben das Telefon. Seine Frau. Der Portier nimmt nicht ab." ),
		["nadja"] = new( "Kirchberg", 2, "seit der Ausbildung", "Fühl meinen Puls! Du musst nur fühlen! Zwei Finger, hier, das dauert zehn Sekunden! Zehn Sekunden!", "Eine Vitamintablette auf einem Zettel: Nehmen. N.", "In der Ambulanz sitzen vierzig Leute und warten. Es kommt niemand, der ihren Puls zählt." ),
		["rosa"] = new( "Kirchberg", 4, "seit meiner Hochzeit", "Der Kuchen ist noch im Ofen. Bitte, jemand muss den Ofen ausmachen. Dreht doch bitte jemand den Ofen aus.", "Ein Stoffbeutel mit Ihrem Monogramm. Sie haben ihr nie gesagt, wie Sie heißen. Sie hat 'K' gestickt. Für Kassierer.", "Es riecht bis auf die Straße verbrannt. Die Nachbarin hat zum ersten Mal seit Wochen die Tür geöffnet. Sie lächelt." ),
		["braut"] = new( "Kirchberg", 6, "seit gestern allein", "Nicht im Kleid. Bitte. Ich will nicht in dem Kleid ... nicht in dem Kleid.", "Ein Ring. Innen Zahnabdrücke.", "Die weißen Blumen am Tor sind frisch. Jeden Morgen sind sie frisch. Er bringt sie immer noch." ),
		["wanderer"] = new( "Kirchberg", 8, "wenn ich nicht im Wald bin", "Ich bin tausend Kilometer gelaufen, um Menschen zu finden. Tausend Kilometer.", "Eine Wanderkarte. Ihr Laden ist eingekreist. Daneben steht: warm.", "Vor der Hütte steht ein Paar Stiefel, ordentlich nebeneinander. Die Spitzen zeigen zum Haus." ),
		["tourist"] = new( "Kirchberg", 10, "länger als geplant", "Ich bin doch bloß falsch abgebogen! Ich wollte doch bloß zum See!", "Eine Postkarte, noch ohne Marke. 'Liebe Mama, die Leute hier sind so nett.'", "Auf dem Balkon trocknet eine Badehose. Es hat seit Tagen geregnet." ),
	};
	public static Home Of( string id ) => Homes[id];
	public static IEnumerable<Person> InStreet( string street ) => People.All.Where( x => Homes[x.Id].Street == street );

	public const string LarryHouse = "Larrys Haus. Nummer 1. Im zweiten Stock sitzt eine Katze ohne Fell im Fenster und sieht Sie an.";
	public const string LarryEmpty = "Larrys Haus. Dunkel. Im zweiten Stock sitzt immer noch die Katze. Jemand müsste sie füttern.";
	public const string LarryNoCat = "Larrys Haus. Dunkel. Im zweiten Stock liegt ein T-Shirt auf der Fensterbank, sorgfältig zugedeckt. Er wohnt jetzt bei Ihnen im Lager.";
	public const string LarryCatDead = "Larrys Haus. Licht im zweiten Stock. Er sitzt allein am Fenster und winkt Ihnen zu. Er winkt viel zu lange.";
	public const string LarryWrong = "Larrys Haus. Er steht in jedem Fenster. Die Katze sitzt draußen auf dem Sims.";
	/// <summary>Anton an der Feuertonne, je nach Tag.</summary>
	public static readonly string[] Anton =
	{
		"Anton sitzt an seiner Feuertonne. Früher hat er hier Schuhe verkauft.", "Anton hebt die Hand. Er ist der Einzige, der hochschaut.", "Anton verbrennt Stühle. Es sind gute Stühle. Er fragt nicht mehr, wem sie gehören.",
		"Anton zählt die dunklen Fenster. Laut. Er hört nicht auf.", "Anton hat sich ein Schild umgehängt: ICH BIN NOCH ICH.", "Die Tonne brennt. Anton steht mit dem Gesicht zur Wand.", "Die Tonne brennt. Davor steht ein Schild: ICH BIN NOCH ICH.",
	};
}

public enum Part { Eyes, Teeth, Hair, Skin }

/// <summary>Texte zur Untersuchung aus nächster Nähe.</summary>
public static class Inspection
{
	public static readonly string[] Names = { "Augen", "Zähne", "Haare", "Haut" };
	public static readonly string[] Keys = { "eyes", "teeth", "hair", "skin" };
	public static readonly string[] Ask = { "Sehen Sie mich bitte einmal an.", "Machen Sie bitte den Mund auf.", "Beugen Sie sich bitte kurz vor.", "Kommen Sie bitte näher ans Licht." };
	public static readonly string[][] Fine =
	{
		new[]{ "Rote Äderchen. Zu wenig Schlaf. Die Pupille zieht sich zusammen, als die Lampe sie trifft.", "Sie sehen sich selbst darin. Klein und müde. Es ist nur ein Auge." },
		new[]{ "Eine Füllung hinten links. Kaffee. Ein Mensch.", "Warmer Atem. Etwas Zahnpasta. Alles sitzt, wo es soll." },
		new[]{ "Schuppen, ein Wirbel, ein graues Haar. Es ist fest angewachsen.", "Sie ziehen vorsichtig. 'Au', sagt jemand. Ein gutes Zeichen." },
		new[]{ "Poren. Ein paar Leberflecken. Die Haut wird rot, wo Ihr Finger war.", "Gänsehaut. Echte. Sie schämen sich ein wenig." },
	};
	public static readonly string[][] Wrong =
	{
		new[]{ "Die Pupille zieht sich nicht zusammen. Sie kommt näher. Darin sind noch andere.", "Es sind mehrere. In jedem Auge. Und sie blinzeln nacheinander." },
		new[]{ "Die zweite Reihe steht hinter der ersten. Die dritte bewegt sich.", "Er riecht nach Keller. Ganz hinten im Rachen sagt etwas leise: 'Aaah.'" },
		new[]{ "Eine Naht. Geklammert. Als Sie das Haar anheben, hebt sich mehr als das Haar.", "Ein Büschel bleibt an Ihren Fingern. Darunter ist es weich wie bei einem Neugeborenen." },
		new[]{ "Jemand hat das genäht. Von innen. Etwas Gelbes schaut durch den Spalt, dann schaut es weg.", "Die Haut lässt sich verschieben. Darunter ist noch jemand, und der hält ganz still." },
	};
	public static readonly string[] Angry =
	{
		"Sagen Sie mal, halten Sie mich für eins von denen?", "So. Schluss. Ich bin Kunde und kein Vieh.", "Das Trinkgeld können Sie vergessen.", "Früher hat man hier einfach eingekauft.", "Fassen Sie mich nicht noch mal an.",
	};
	public static readonly string[] Storm = { "Behalten Sie Ihren Kram. Ich gehe.", "Wissen Sie was? Ich kaufe woanders. Falls es woanders noch gibt.", "Sie sind ja schlimmer als die." };
	public static readonly string[] Calm = { "Fassen Sie ruhig noch einmal hin.", "Das macht mir nichts. Mir macht nichts etwas.", "Schauen Sie so lange Sie wollen. Ich schaue auch." };
}

/// <summary>Worüber man reden kann. Reden kostet keine Energie, aber Geduld.</summary>
public enum Topic { Self, Others, Home, World }
public static class TalkText
{
	public static readonly string[] Questions = { "Erzählen Sie mal von sich.", "Wer ist Ihnen heute begegnet?", "Wo wohnen Sie noch gleich?", "Was halten Sie von alldem?" };
	public static readonly string[] HomeHuman = { "{0} {1}, {2}. Warum?", "{0}, die Nummer {1}. Man sieht es von Ihrem Fenster aus.", "In der {0} {1}. {2}." };
	public static readonly string[] HomeWalker = { "Da, wo noch Licht brennt.", "Ich wohne überall ein bisschen.", "In dem Haus mit der Tür." };
	public static readonly string[] WorldHuman =
	{
		"Ich habe aufgehört, die Nachbarn zu grüßen. Und das Schlimme ist: Keiner hat gefragt, warum.", "Meine Mutter sagte immer, man erkennt den Menschen daran, wie er wartet. Heute wartet keiner mehr. Heute lauern alle.",
		"Man gewöhnt sich. Das macht mir am meisten Angst. Dass man sich gewöhnt.", "Gestern habe ich mich beim Zähneputzen gefragt, ob ich das noch bin. Dann musste ich zur Arbeit.",
		"Die Agentur hat bei uns gegenüber jemanden geholt. Wir haben das Licht ausgemacht und so getan, als schliefen wir.", "Früher hatte ich Angst vor Einbrechern. Jetzt habe ich Angst vor Leuten, die klingeln.",
		"Ich glaube, die Monster lernen von uns. Darum sind sie so höflich und so kalt.", "Die Miete steigt trotzdem. Es kann alles untergehen, die Miete steigt trotzdem.",
		"Ich bringe mein Kind nicht mehr ins Bett, ohne es etwas zu fragen, das nur mein Kind weiß.", "Alle sagen, es wird wieder. Niemand sagt, was.",
	};
	public static readonly string[] WorldWalker =
	{
		"Es wird besser. Jeden Tag sind wir mehr, die das finden.", "Ihr habt so viele Zimmer und seid so allein darin. Das muss nicht sein.", "Die Welt ist schön warm. Man muss nur tief genug hinein.",
		"Alle haben Angst. Ich habe es gerochen und dachte: Zuhause.", "Früher war alles draußen. Jetzt ist vieles drinnen.",
	};
	public static readonly string[] Alone = { "Niemand. Die Straße war leer. Sie ist jetzt immer leer.", "Nur Leute, die weggesehen haben. Ich auch." };
	public static readonly string[] Missing = { "{0} ist weg. Einfach abgeholt. Wer macht denn so was?", "Bei {1} ist alles dunkel. Ich bin schneller gegangen.", "Ich habe {1} heute im Geist noch gegrüßt. Man vergisst es ja." };
}
