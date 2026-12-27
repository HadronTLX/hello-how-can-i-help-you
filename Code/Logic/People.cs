public enum PersonKind { Regular, Sporadic }

/// <summary>Bilder: textures/people/{Id}_{look}.png</summary>
public sealed class Person
{
	public string Id, Name, About;
	/// <summary>Name nach "bei" oder als Objekt: Herrn Krause.</summary>
	public string NameObj => Name.Replace( "Herr ", "Herrn " );
	public string Street => Town.Of( Id ).Street;
	public PersonKind Kind = PersonKind.Regular;
	/// <summary>Üblicher Einkauf.</summary>
	public string[] Habit;
	public string[] Lines;
	/// <summary>Antwort auf Nachfragen zu üblichen Waren.</summary>
	public string[] Answers;
	/// <summary>Auffälliger, aber menschlicher Einzelfall.</summary>
	public string[] OddBasket; public string OddLine, OddAnswer;
	/// <summary>Harmloser Grund für eine verdächtige Ware: Produkt, Aussehen, Erklärung.</summary>
	public (string Product, string Look, string Answer) Alibi;
	/// <summary>Ausführliche Gespräche, der Reihe nach. Fact landet im Notizbuch.</summary>
	public (string[] Lines, string Fact)[] Talks = System.Array.Empty<(string[], string)>();
	/// <summary>So redet der Skinwalker: widerspricht dem, was man über die Person weiß.</summary>
	public string[][] WalkerTalks = System.Array.Empty<string[]>();
	/// <summary>0 = fast immer in Eile, 1 = redet immer gern.</summary>
	public float Chatty = .5f;
	public bool Bald;
	public string Image( string look ) => $"textures/people/{Id}_{look}.png";
}

public static class People
{
	public static readonly Person[] All =
	{
		new() { Id="krause", Chatty=0.5f,
			Talks=new[]{ (new[]{ "Seit meine Frau weg ist, arbeite ich nur noch nachts.", "Tagsüber ist das Haus zu laut. Komisch, oder? So leer und so laut." }, "Lebt allein, seit seine Frau weg ist."), (new[]{ "Der Hut war ein Geschenk von ihr. Gerda.", "Ich nehme ihn nur zum Schlafen ab." }, "Hut ist ein Geschenk von seiner Frau Gerda."), (new[]{ "Gestern auf Schicht stand einer am Zaun. Stundenlang.", "Er hatte meinen Mantel an. Meinen." }, "Sah nachts jemanden in seinem Mantel.") },
			WalkerTalks=new[]{ new[]{ "Meine Frau kocht heute. Sie kocht immer.", "Sie wartet zu Hause. Alle warten zu Hause." }, new[]{ "Der Hut? Der war schon auf dem Kopf.", "Als ich ihn bekam. Den Kopf." } },
			Name="Herr Krause", About="61, Nachtwächter. Immer mit Hut.",
			Habit=new[]{ "kaffee","zeitung","tabak" }, Lines=new[]{ "'n Abend. Die Schicht fängt gleich an.", "Kaffee, Zeitung, Tabak. Mehr braucht ein Mann nicht." }, Answers=new[]{ "Die Nacht ist lang, junger Mensch.", "Kauf ich seit dreißig Jahren." },
			OddBasket=new[]{ "aepfel","schokolade","milch" }, OddLine="Meine Enkelin kommt. Fragen Sie nicht, ich bin nervös.", OddAnswer="Für die Kleine. Die trinkt doch keinen Dosenkaffee.",
			Alibi=("batterien","base","Taschenlampe. Berufskrankheit.") },
		new() { Id="lena", Chatty=0.65f,
			Talks=new[]{ (new[]{ "Ich zeichne gerade ein Kinderbuch. Über einen Fuchs.", "Abgabe ist Freitag, darum das ganze Sushi." }, "Zeichnet ein Kinderbuch über einen Fuchs."), (new[]{ "Mein Ex wollte mich zum Kochen überreden. Darum Ex.", "Der Fuchs im Buch heißt jetzt wie er. Er wird gefressen." }, "Der Fuchs heißt wie ihr Ex."), (new[]{ "Mein Nachbar grüßt neuerdings. Zwei Jahre lang nie.", "Er sagt meinen Namen, als würde er ihn üben." }, "Ihr Nachbar in der Hafengasse benimmt sich neu.") },
			WalkerTalks=new[]{ new[]{ "Ich zeichne Häuser. Von innen.", "Nach dem Gedächtnis. Nach ihrem Gedächtnis." }, new[]{ "Ein Fuchs? Ja. Ich habe einen Fuchs gegessen.", "Nein. Gezeichnet. Das andere Wort." } },
			Name="Lena Vogt", About="29, Grafikerin. Kauft ihr Abendessen hier.",
			Habit=new[]{ "sushi","dietcola" }, Lines=new[]{ "Hi! So wie immer.", "Hey. Langer Tag. So wie immer, bitte." }, Answers=new[]{ "Mein Abendessen. Seit zwei Jahren, peinlich, oder?", "Kochen kann ich nicht." },
			OddBasket=new[]{ "suppe","tee" }, OddLine="Heute kein Sushi. Ich bin total erkältet.", OddAnswer="Hals wie Schmirgelpapier. Morgen wieder Sushi.",
			Alibi=("sonnenbrille","shades","Migräne. Das Neonlicht hier bringt mich um, sorry.") },
		new() { Id="timo", Chatty=0.6f,
			Talks=new[]{ (new[]{ "Wir bauen das Hochhaus am Güterbahnhof. Vierzehnter Stock.", "Höhenangst hab ich auch. Sag ich aber keinem." }, "Hat Höhenangst, baut am Hochhaus."), (new[]{ "Meine Mutter sagt, blonde Haare sind Familienerbe.", "Gefärbt wird bei uns nicht. Ehrensache." }, "Würde sich nie die Haare färben."), (new[]{ "Zwei Kollegen sind nicht gekommen. Heute waren sie wieder da.", "Die sind ohne Leiter runter." }, "Zwei Kollegen verhalten sich falsch.") },
			WalkerTalks=new[]{ new[]{ "Ich bin gern oben. Man sieht, wo Licht brennt.", "Und wer allein wohnt." }, new[]{ "Haare wachsen nach. Das hat man mir versprochen.", "Meine Mutter hatte auch welche." } },
			Name="Timo Brandt", About="20, Bauarbeiter. Blond und stolz darauf.",
			Habit=new[]{ "broetchen","kaese","kaffee" }, Lines=new[]{ "Moin! Einmal Frühstück für nachher.", "Moin. Beton wartet nicht." }, Answers=new[]{ "Pause um neun. Ohne Käsebrötchen läuft da nix.", "Schmeckt halt." },
			OddBasket=new[]{ "schokolade","kerzen","osaft" }, OddLine="Erstes Date. Sagen Sie nichts.", OddAnswer="Sie mag Kerzen. Glaub ich. Hoffe ich.",
			Alibi=("muetze","hat","Auf dem Gerüst zieht's wie Hechtsuppe.") },
		new() { Id="albers", Chatty=0.9f,
			Talks=new[]{ (new[]{ "Konrad ist vierzehn und auf einem Auge blind.", "Der hört aber alles. Der hört auch, wenn einer nur so tut." }, "Kater Konrad ist alt und halb blind."), (new[]{ "Mein Mann war Tischler. Der Schaukelstuhl ist noch von ihm.", "Manchmal schaukelt der von allein. Das ist nur der Boden." }, "Ihr Mann war Tischler."), (new[]{ "Konrad faucht seit gestern den Briefträger an.", "Vierzehn Jahre lang hat er ihn geliebt." }, "Konrad faucht den Briefträger an.") },
			WalkerTalks=new[]{ new[]{ "Der Kater ist ruhig jetzt. Ganz ruhig.", "Er macht keine Umstände mehr." }, new[]{ "Der Hund? Konrad ist ein guter Hund.", "Er passt in die Tasche." } },
			Name="Frau Albers", About="78, Rentnerin. Kater heißt Konrad.",
			Habit=new[]{ "katzenfutter","milch","tee" }, Lines=new[]{ "Guten Abend, Schätzchen. Konrad wartet schon.", "Ach, Sie sehen blass aus. Essen Sie auch genug?" }, Answers=new[]{ "Konrad frisst nur das mit der Katze drauf.", "Der Tee ist für die Knie." },
			OddBasket=new[]{ "leber","milch" }, OddLine="Der Tierarzt sagt, Konrad braucht Leber.", OddAnswer="Für den Kater, Schätzchen. Ich bin doch kein Unmensch.",
			Alibi=("haarfarbe","base","Für meine Schwester. Ich steh zu meinem Weiß.") },
		new() { Id="sandner", Chatty=0.35f,
			Talks=new[]{ (new[]{ "Heute hatte ich einen Patienten mit sechsunddreißig Zähnen.", "Ich habe zweimal gezählt. Dann hat er meine gezählt." }, "Hatte einen Patienten mit 36 Zähnen."), (new[]{ "Ich bin allergisch gegen Nüsse. Darum lese ich jedes Etikett.", "Berufskrankheit Nummer zwei." }, "Ist allergisch gegen Nüsse."), (new[]{ "Ich habe einen Abdruck ans Labor geschickt.", "Sie fragten, von welchem Tier er stammt." }, "Labor hielt einen Zahnabdruck für ein Tier.") },
			WalkerTalks=new[]{ new[]{ "Zähne sind einfach. Man steckt sie rein.", "Manche halten nicht. Dann nimmt man andere." }, new[]{ "Nüsse esse ich gern. Mit der Schale.", "Der Hals wird dann eng. Das ist gemütlich." } },
			Name="Dr. Sandner", About="45, Zahnärztin. Predigt Obst.",
			Habit=new[]{ "aepfel","wasser","brot" }, Lines=new[]{ "Guten Abend. Zucker hab ich keinen dabei, versprochen.", "Abend. Putzen Sie zweimal täglich?" }, Answers=new[]{ "Kauen hält die Zähne fest.", "Vorbildfunktion." },
			OddBasket=new[]{ "schokolade","schokolade","bier" }, OddLine="Kein Wort zu meinen Patienten.", OddAnswer="Eine Ärztin darf auch mal einen schlechten Tag haben.",
			Alibi=("zahnpasta","base","Für die Praxis. Der Großhandel liefert nicht mehr.") },
		new() { Id="jonas", Chatty=0.3f,
			Talks=new[]{ (new[]{ "Mia ist sechs, Ben ist vier. Ben schläft nur mit Licht.", "Seit letzter Woche will Mia auch Licht." }, "Kinder: Mia (6) und Ben (4)."), (new[]{ "Ihre Mutter lebt in Kanada. Wir telefonieren sonntags.", "Die Kinder glauben, dort ist immer Winter." }, "Mutter der Kinder lebt in Kanada."), (new[]{ "Ben sagt, nachts steht Papa im Garten.", "Ich war die ganze Nacht im Bett." }, "Ben sah nachts einen zweiten Papa.") },
			WalkerTalks=new[]{ new[]{ "Die drei Kinder sind sehr still geworden.", "Sie essen jetzt alles. Wirklich alles." }, new[]{ "Ben und Mia. Mia und Ben. Eins davon ist noch da.", "Das Auto? Es sitzt keiner im Auto." } },
			Name="Jonas Pohl", About="34, alleinerziehend, zwei Kinder.",
			Habit=new[]{ "nudeln","tomatensosse","schokolade" }, Lines=new[]{ "Hallo. Schnell, die Kinder sitzen im Auto.", "Nudeln. Wieder. Fragen Sie die Kinder." }, Answers=new[]{ "Die essen nichts anderes. Gar nichts.", "Bestechung. Sonst schläft keiner." },
			OddBasket=new[]{ "klebeband","batterien","eier" }, OddLine="Schulprojekt. Bis morgen früh. Natürlich.", OddAnswer="Wir bauen eine Eiermaschine. Ich weiß auch nicht.",
			Alibi=("pflaster","base","Knie. Es sind immer die Knie. Zwei Kinder, vier Knie.") },
		new() { Id="demir", Chatty=0.85f,
			Talks=new[]{ (new[]{ "Dreißig Jahre Taxi. Ich merke mir jede Adresse.", "Gesichter nie. Gesichter lügen." }, "Merkt sich Adressen, nie Gesichter."), (new[]{ "Meine Tochter studiert in Izmir. Medizin!", "Dafür fahre ich jede Nacht. Jede." }, "Tochter studiert Medizin in Izmir."), (new[]{ "Gestern ein Fahrgast, hinten, ganz still.", "Am Ziel war der Sitz leer. Und nass." }, "Ein Fahrgast verschwand aus dem Taxi.") },
			WalkerTalks=new[]{ new[]{ "Ich fahre nicht mehr. Ich laufe jetzt.", "Laufen ist leiser." }, new[]{ "Meine Tochter? Sie wohnt im Kofferraum.", "In Izmir. Ich meinte Izmir." } },
			Name="Herr Demir", About="52, Taxifahrer. Kennt jede Straße.",
			Habit=new[]{ "brot","eier","tee" }, Lines=new[]{ "Mein Freund! Wie laufen die Geschäfte?", "Nachts fahren nur noch Verrückte. Und ich." }, Answers=new[]{ "Meine Frau macht daraus Zauberei.", "Tee hält wach. Kaffee macht nervös." },
			OddBasket=new[]{ "deo","deo","wasser" }, OddLine="Der letzte Fahrgast... reden wir nicht drüber.", OddAnswer="Fürs Auto! Riechen Sie mal rein, ich flehe Sie an.",
			Alibi=("sonnenbrille","shades","Tiefstehende Sonne auf dem Ring. Berufsbrille.") },
		new() { Id="nadja", Chatty=0.45f,
			Talks=new[]{ (new[]{ "In der Notaufnahme sitzen Leute ohne Puls und warten.", "Sie ziehen eine Nummer. Ganz ordentlich." }, "Sah Patienten ohne Puls im Wartezimmer."), (new[]{ "Ich vertrage keinen Alkohol, nicht mal Hustensaft.", "Auf Station bin ich deshalb immer die Fahrerin." }, "Trinkt niemals Alkohol."), (new[]{ "Uns fehlen Blutkonserven. Kein Einbruch.", "Jemand mit Ausweis hat sie einfach abgeholt." }, "Jemand mit Ausweis holt Blutkonserven.") },
			WalkerTalks=new[]{ new[]{ "Die Station ist leer. Alle sind entlassen.", "Ich habe sie selbst rausgetragen." }, new[]{ "Nach der Schicht trinken wir. Alle zusammen.", "Es ist warm und es hört nicht auf." } },
			Name="Nadja Kern", About="38, Krankenschwester in der Nachtschicht.",
			Habit=new[]{ "suppe","osaft","kaffee" }, Lines=new[]{ "Abend. Drei Schichten am Stück, ich spür meine Füße nicht.", "Hallo. Heute wieder volle Station." }, Answers=new[]{ "Was Warmes in der Pause. Falls es eine gibt.", "Vitamine und Koffein. Medizinisch erprobt." },
			OddBasket=new[]{ "osaft","zahnpasta" }, OddLine="Mittagessen. Ja. Um diese Uhrzeit.", OddAnswer="Saft jetzt, Zähne danach. In der Klinik ist alles leer.",
			Alibi=("lotion","base","Ich desinfiziere mir hundertmal am Tag die Hände. Sehen Sie sich die an.") },

		// ---- kommen ab und zu
		new() { Id="wanda", Chatty=0.8f,
			Talks=new[]{ (new[]{ "Am Stand neben mir verkauft einer Fisch. Seit Montag ohne Eis.", "Der Fisch wird nicht schlecht. Er wird nur größer." }, "Marktnachbar verkauft seltsamen Fisch.") },
			Name="Wanda Kruse", About="Marktfrau. Obststand vor dem Haus.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "brot","kaese","bepsi" }, Lines=new[]{ "Na, auch noch wach?", "Der Markt war tot heute. Also, leer." }, Answers=new[]{ "Abendbrot. Mit Betonung auf Brot.", "Man gönnt sich ja sonst nichts." },
			OddBasket=new[]{ "salz","salz","salz" }, OddLine="Drei Packungen. Ich pökle.", OddAnswer="Gurken! Was dachten Sie denn?", Alibi=("mett","base","Mettigel. Meine Schwester wird fünfzig.") },
		new() { Id="gustav", Chatty=0.7f,
			Talks=new[]{ (new[]{ "Ich hab was am Haken gehabt. Schwer.", "Es hatte einen Ehering an. Ich hab die Leine gekappt." }, "Hatte etwas mit Ehering am Haken.") },
			Name="Gustav Petersen", About="Angler. Kommt, wenn nichts beißt.", Kind=PersonKind.Sporadic, Bald=true,
			Habit=new[]{ "bier","broetchen","tabak" }, Lines=new[]{ "Nix gebissen heute.", "Der Fluss ist so still. Gefällt mir nicht." }, Answers=new[]{ "Anglerfrühstück.", "Fische haben Geduld. Ich hab Bier." },
			OddBasket=new[]{ "leber","klebeband" }, OddLine="Für die Aale.", OddAnswer="Köder. Aale lieben Leber. Können Sie jeden Angler fragen.", Alibi=("muetze","hat","Glatze, Wind, Wasser. Denken Sie mal nach.") },
		new() { Id="eli", Chatty=0.55f,
			Talks=new[]{ (new[]{ "Mein Mitbewohner lernt nachts. Laut. Immer denselben Satz.", "'Guten Tag, ich bin Student.' Immer wieder." }, "Mitbewohner übt nachts Sätze.") },
			Name="Eli Sommer", About="Student, zahlt oft mit Kleingeld.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "nudeln","volta" }, Lines=new[]{ "Hey. Prüfungsphase.", "Ist 'Tag' oder 'Nacht'? Egal." }, Answers=new[]{ "Kostet wenig, hält wach.", "Ernährungspyramide, unterste Etage." },
			OddBasket=new[]{ "kerzen","salz","milch" }, OddLine="Ist für ein Theaterstück.", OddAnswer="Hexenszene. Dritter Akt. Kommen Sie gern.", Alibi=("haarfarbe","base","Rolle im Theater. Der Regisseur will braun.") },
		new() { Id="rosa", Chatty=0.75f,
			Talks=new[]{ (new[]{ "Eine Kundin wollte ein Kleid enger. Sie war hinten offen.", "Nicht das Kleid." }, "Eine Kundin war 'hinten offen'.") },
			Name="Rosa Lindner", About="Näherin, kauft für die Nachbarin mit ein.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "milch","eier","aepfel" }, Lines=new[]{ "Guten Abend. Ich backe wieder.", "Meine Nachbarin öffnet nicht mehr. Ich stell's ihr hin." }, Answers=new[]{ "Apfelkuchen.", "Für zwei Haushalte." },
			OddBasket=new[]{ "kleber","klebeband","brot" }, OddLine="Die Nähmaschine fällt auseinander.", OddAnswer="Eine Reparatur kostet das Zehnfache.", Alibi=("pflaster","base","Nadelstiche. Jeden Tag.") },

		// ---- neu in der Gegend
		new() { Id="vertreter", Chatty=0.4f,
			Talks=new[]{ (new[]{ "Ich verkaufe Türschlösser. Das Geschäft läuft fantastisch.", "Alle wollen welche. Manche wollen sie außen." }, "Verkauft Türschlösser.") },
			Name="Holger Stamm", About="Verkauft Türschlösser, wohnt im Hotel Krone.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "wasser","zeitung","schokolade" }, Lines=new[]{ "Guten Abend. Nur noch bis morgen, dann fahre ich heim. Sage ich seit acht Wochen.", "Guten Abend. Haben Sie ein gutes Schloss? Ich frage beruflich." }, Answers=new[]{ "Das Hotel verlangt das Dreifache." },
			OddBasket=new[]{ "zahnpasta","deo","wasser" }, OddLine="Mein Koffer ist in Lissabon. Ich nicht.", OddAnswer="Die Airline hat ihn verloren. Alles.", Alibi=("haarfarbe","base","Morgen ist ein Vorstellungsgespräch. Bitte.") },
		new() { Id="studentin", Chatty=0.7f,
			Talks=new[]{ (new[]{ "Meine Tante hat durch die Tür gesprochen.", "Sie sagte, ich soll reinkommen. Sie sagte nicht meinen Namen." }, "Tante spricht durch die Tür.") },
			Name="Pia Lorenz", About="Schläft im Auto vor dem Haus ihrer Tante Ruth.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "aepfel","tee","schokolade" }, Lines=new[]{ "Hallo. Ich besuche meine Tante, aber sie macht nicht auf.", "Hallo. Sie macht immer noch nicht auf. Aber sie singt." }, Answers=new[]{ "Als Mitbringsel. Falls sie doch noch aufmacht." },
			OddBasket=new[]{ "kerzen","batterien","schokolade" }, OddLine="Ich übernachte wohl im Auto.", OddAnswer="Damit es nicht ganz dunkel ist.", Alibi=("lotion","base","Neurodermitis. Danke der Nachfrage.") },
		new() { Id="tourist", Chatty=0.9f,
			Talks=new[]{ (new[]{ "Schön habt ihr's hier! Alle lächeln so lange.", "Der Campingwart winkt sogar im Dunkeln!" }, "Campingwart winkt im Dunkeln.") },
			Name="Sepp Huber", About="Falsch abgebogen und in der Pension hängen geblieben.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "bepsi","brot","kaese" }, Lines=new[]{ "Servus! Wo geht's hier zum See?", "Servus! Der See war gestern noch woanders, sag ich Ihnen!" }, Answers=new[]{ "Brotzeit am Wasser!" },
			OddBasket=new[]{ "mett","broetchen","bier" }, OddLine="Mett! Das gibt's bei uns gar nicht!", OddAnswer="Das isst man hier doch roh, oder? Hat der Campingwart gesagt.", Alibi=("lotion","base","Sonnenbrand. Sehen Sie doch.") },
		new() { Id="paketbotin", Chatty=0.15f,
			Talks=new[]{ (new[]{ "Die Leute unterschreiben alle gleich. Seit Tagen.", "Ein Kreuz. Immer ein Kreuz." }, "Alle unterschreiben mit Kreuz.") },
			Name="Aylin Kaya", About="Paketbotin. Bringt auch Ihre Bestellungen.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "koingstrong","broetchen" }, Lines=new[]{ "Hi, schnell bitte, ich steh im Halteverbot." }, Answers=new[]{ "Esse ich beim Fahren. Nicht weitersagen." },
			OddBasket=new[]{ "klebeband","klebeband","wasser" }, OddLine="Die Hälfte der Pakete ist aufgerissen. Von innen, witzig.", OddAnswer="Zum Zukleben. Was sonst?", Alibi=("sonnenbrille","shades","Meine ist mir vorhin vom Dach geflogen.") },
		new() { Id="wanderer", Chatty=0.6f,
			Talks=new[]{ (new[]{ "Im Wald hängt Wäsche in den Bäumen. Dachte ich.", "Wäsche hat keine Finger." }, "Fand Häute im Wald.") },
			Name="Jakob Reiter", About="Wanderer. Hat die alte Hütte am Kirchberg.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "brot","wasser","aepfel" }, Lines=new[]{ "Grüß dich. Der Wald ist still geworden." }, Answers=new[]{ "Proviant bis zur nächsten Stadt." },
			OddBasket=new[]{ "pflaster","salz","suppe" }, OddLine="Meine Füße sind durch.", OddAnswer="Blasen. Salzwasser hilft. Alter Trick.", Alibi=("muetze","hat","Oben am Kamm liegt schon Schnee.") },
		new() { Id="musiker", Chatty=0.5f,
			Talks=new[]{ (new[]{ "Gestern saßen vierzig Leute im Keller. Keiner hat geklatscht.", "Sie haben mitgeatmet. Im Takt." }, "Publikum atmet im Takt.") },
			Name="Vincent Rau", About="Musiker. Spielt im Keller 7.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "bier","tabak","schokolade" }, Lines=new[]{ "Abend. Gleich Auftritt. Kommt keiner, wette ich." }, Answers=new[]{ "Künstlerverpflegung." },
			OddBasket=new[]{ "eier","tee" }, OddLine="Rohe Eier. Für die Stimme.", OddAnswer="Machen alle Sänger. Ekelhaft, ich weiß.", Alibi=("haarfarbe","shades","Bühnenlook. Alles Show.") },
		new() { Id="braut", Chatty=0.8f,
			Talks=new[]{ (new[]{ "Er stand doch vor der Kirche. Er sah aus wie er.", "Aber er hat den Ring in den Mund gesteckt." }, "Der Bräutigam war nicht mehr er selbst.") },
			Name="Clara Winter", About="Trägt seit der Hochzeit das Brautkleid.", Kind=PersonKind.Sporadic,
			Habit=new[]{ "wasser","schokolade" }, Lines=new[]{ "Er ist nicht gekommen. Einfach nicht gekommen.", "Er steht abends am Tor. Mit Blumen. Ich mache nicht auf." }, Answers=new[]{ "Ich hab seit gestern nichts gegessen." },
			OddBasket=new[]{ "osaft","zahnpasta","bier" }, OddLine="Fragen Sie bitte nicht.", OddAnswer="Ich wohne ab heute im Auto. Zufrieden?", Alibi=("augentropfen","base","Ich weine seit sechs Stunden.") },
		new() { Id="monteur", Chatty=0.4f,
			Talks=new[]{ (new[]{ "Im Schacht waren Schlafplätze. Dutzende. Ohne Decken.", "Und alle Klingelschilder aus der Lindenstraße." }, "Fand Schlafplätze im Schacht.") },
			Name="Dirk Basler", About="Monteur. Hält das Stromnetz zusammen.", Kind=PersonKind.Sporadic, Bald=true,
			Habit=new[]{ "kaffee","broetchen","wasser" }, Lines=new[]{ "Tach. Irgendwas frisst da draußen die Kabel an." }, Answers=new[]{ "Wird eine lange Nacht am Mast." },
			OddBasket=new[]{ "klebeband","batterien","deo" }, OddLine="Notdienst. Fragen Sie nicht nach dem Schacht.", OddAnswer="Werkzeug und Würde. In der Reihenfolge.", Alibi=("mett","base","Zwei Kollegen, ein Pfund Mett. Handwerk.") },
	};
	public static Person Get( string id ) => All.First( x => x.Id == id );
	public static IEnumerable<Person> Regulars => All.Where( x => x.Kind == PersonKind.Regular );

	// ---- so reden sie
	public static readonly string[] WalkerLines =
	{
		"Guten Abend. Ich bin hier, um einzukaufen.", "Schönes Wetter habe ich heute.", "Hallo, Kassierer. Ich habe Geld und Hunger.",
		"Es ist kalt draußen. Ich habe es an der Haut gemerkt.", "Sie haben einen schönen Hals. Laden. Einen schönen Laden.", "Ich kaufe jetzt Dinge. Wie alle.",
		"Sind Sie nachts allein?", "Guten Morgen. Abend. Es ist Abend.",
	};
	public static readonly string[] WalkerHabitLines = { "So wie immer.", "Das Übliche, bitte. Sie kennen mich ja.", "Wie jeden Tag. Jeden Tag dasselbe." };
	public static readonly string[] WalkerAnswers =
	{
		"Das brauchen Menschen.", "Ist das falsch? Was nehmen die anderen?", "Für später. Für unten.", "Ich habe es in einem Haus gesehen.",
		"Warum fragen Sie. Warum fragen Sie das.", "Man reibt sich damit ein. Oder?", "Es ist für mein Gesicht.", "Der Vorige mochte das auch.",
	};
	public static readonly string[] AdAnswers = { "Kam in der Werbung. Wollte ich mal probieren.", "Der Spot läuft ja dauernd. Jetzt bin ich neugierig.", "Aus dem Fernsehen. Taugt das was?" };
	public static readonly string[] PanicAnswers = { "Haben die in den Nachrichten gesagt.", "Man soll das im Haus haben, hieß es gestern.", "Sicher ist sicher. Sie haben die News doch auch gesehen." };
	public static readonly string[] HumanNotes = { "Sucht umständlich nach dem Portemonnaie.", "Schaut kurz zum Fernseher hoch.", "Gähnt.", "Tippt nebenbei auf dem Handy.", "Reibt sich die kalten Hände." };
	public static readonly string[] WalkerNotes = { "Blinzelt nicht.", "Der Atem beschlägt die Scheibe nicht.", "Schaut Ihnen auf den Mund, während Sie reden.", "Die Türglocke hat nicht geläutet.", "Steht einen Schritt zu nah." };
	/// <summary>Gespräche von Skinwalkern, die niemand kennt.</summary>
	public static readonly string[][] StrangerWalkerTalks =
	{
		new[]{ "Ich komme von hier. Von genau hier.", "Von unter dem Boden. Unter dem Laden." }, new[]{ "Erzählen Sie von sich. Wo schlafen Sie?", "Schläft jemand daneben?" },
		new[]{ "Mein Beruf ist Mensch. Seit Dienstag.", "Es gefällt mir. Es ist warm darin." }, new[]{ "Ich habe Familie. Sie ist in der Nähe.", "Sie steht hinter Ihnen. Nein. Noch nicht." },
	};
	public static readonly string[] RumorWalker = { "Übrigens: {0} hat mich vorhin nicht erkannt. Und viel zu lange gelächelt.", "Passen Sie bei {1} auf. Die Stimme stimmt nicht mehr.", "Ich hab {1} gesehen. Stand im Dunkeln an der Wand. Einfach so." };
	public static readonly string[] RumorHuman = { "{1} hab ich eben getroffen. Ganz normal, wir haben gelacht.", "{0} kommt wohl noch. Alles gut bei denen, hab extra nachgefragt." };
	public static readonly string[] Refuse = { "Keine Zeit. Kassieren Sie bitte.", "Heute nicht, ja?", "Ich muss wirklich los." };
	/// <summary>Durch das Glas beobachtet, solange sie sich unbeobachtet fühlen.</summary>
	public static readonly string[] DoorNotes = { "Schaut auf die Uhr.", "Tritt von einem Fuß auf den anderen.", "Liest den Aushang.", "Der Atem beschlägt das Glas.", "Zieht den Kragen hoch.", "Winkt kurz." };
	public static readonly string[] WalkerDoorNotes = { "Das Glas beschlägt nicht.", "Übt ein Lächeln. Noch einmal. Noch einmal.", "Die Laterne wirft keinen Schatten.", "Steht reglos. Seit Minuten.", "Tastet das eigene Gesicht ab, als säße es schief." };
	public const string SmellNote = "Ein süßlicher Geruch zieht über die Theke.";
}
