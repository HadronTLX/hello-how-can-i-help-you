/// <summary>Was ein Skinwalker auf der Theke liegen lässt. Bild: textures/relics/{Id}.png</summary>
public sealed record Relic( string Name, string Text );
/// <summary>Was jemand zu erzählen hat, wenn es alle wissen (ab Tag 7).</summary>
public sealed record Loss( string Greeting, string[] Story, string Fact );

/// <summary>
/// Die Wahrheit in Stücken. 1961 setzte man unter der Stadt vierzig Freiwillige auf vierzig Stühle, mit Kopfhörern,
/// ohne Namen, ohne Spiegel. Sie hörten jedes Telefongespräch der Stadt mit, um die Falschen zu finden.
/// Nach zwölf Jahren war in ihnen nichts Eigenes mehr. Man vergaß sie und mauerte die Tür zu.
/// Die Agentur ist die Behörde von damals. Der Kassierer sitzt auf Stuhl einundvierzig.
/// Niemand im Spiel sagt das alles auf einmal, und Er widerspricht der einfachen Fassung.
/// </summary>
public static class Lore
{
	/// <summary>Zu jeder Person genau ein Stück. Die Reihenfolge ist egal, jedes steht für sich.</summary>
	public static readonly Dictionary<string, Relic> Relics = new()
	{
		["krause"] = new( "Ein Dienstplan", "Dienstplan, Januar 1961. Vierzig Zeilen. Wo Namen stehen müssten, stehen Stuhlnummern. Schichtende: keines eingetragen." ),
		["lena"] = new( "Eine Zeichnung", "Ein Gesicht, hundertmal übereinander gezeichnet, bis nur noch ein schwarzer Fleck übrig ist. Darunter: 'Ich, glaube ich.'" ),
		["timo"] = new( "Ein Stück Mauer", "Ein Ziegel mit Mörtel. Auf der Innenseite sind Kratzer. Auf der Außenseite steht in Behördenschrift: 'Raum leer. 12.3.1973.'" ),
		["albers"] = new( "Ein Tonband", "Beschriftet: 'Albers, Wohnzimmer, 1961 bis 1973.' Jemand hat ihr zwölf Jahre lang zugehört. Jemand hat hinten drauf geschrieben: 'Sie singt so schön beim Abwasch.'" ),
		["sandner"] = new( "Ein Zahnabdruck", "Laborzettel: 'Gebiss passt zu elf verschiedenen Patienten. Eigenes Gebiss: nicht feststellbar.'" ),
		["jonas"] = new( "Ein Teddy ohne Augen", "In seinem Bauch steckt ein Zettel in Kinderschrift: 'Mein Papa arbeitet unter der Erde. Er hört zu. Mama sagt, er hat uns nicht vergessen.'" ),
		["demir"] = new( "Eine Quittung", "Taxiquittung, 1961. Vierzig Fahrgäste zum Rathaus, einfache Fahrt. Rückfahrt: durchgestrichen." ),
		["nadja"] = new( "Ein Blutbild", "'Probe enthält das Blut der letzten drei Kontaktpersonen. Eigene Signatur: keine. Wir haben viermal gemessen. Die Person, die uns die Probe gab, gibt es nicht.'" ),
		["wanda"] = new( "Ein Speiseplan", "Vierzig Portionen Kartoffeln, jeden Tag, durch eine Klappe. Letzter Eintrag: 'Niemand hat die Teller zurückgestellt. Niemand hat nachgesehen.'" ),
		["gustav"] = new( "Ein Ehering", "Innen graviert: 'Komm bald nach oben. M.' Er ist an keinem Finger je getragen worden. Er wurde nur festgehalten." ),
		["eli"] = new( "Ein Übungsheft", "Seite um Seite derselbe Satz: 'Guten Tag, ich bin ...' Die Stelle danach ist jedes Mal so oft ausradiert, dass das Papier ein Loch hat." ),
		["rosa"] = new( "Ein Etikett", "Von innen in die Haut genäht wie in einen Mantel. Darauf steht mit der Hand: 'Gehört:' Und dann nichts." ),
		["vertreter"] = new( "Ein Schlüssel", "Am Anhänger: 'Tür 0, von außen'. Er ist nie benutzt worden. Er glänzt." ),
		["studentin"] = new( "Ein Fragebogen", "'Freiwillige gesucht. Haben Sie Familie? Nein. Würde Sie jemand vermissen? Nein. Können Sie gut zuhören? Ja.' Angenommen." ),
		["tourist"] = new( "Eine Postkarte", "Nie abgeschickt. 'Liebe Mama, ich habe Arbeit bei der Regierung. Man darf nicht reden, nur zuhören. Ich vergesse ein bisschen, wie Deine Küche aussieht. Ist sie gelb?'" ),
		["paketbotin"] = new( "Ein Lieferschein", "'40 Stühle. 40 Kopfhörer. 0 Spiegel.' Neben der Null steht: 'Auf Wunsch des Arztes. Sie fingen an, sich zu grüßen.'" ),
		["wanderer"] = new( "Ein Steckbrief", "'Entlaufen, 1973. Alter: verschieden. Haarfarbe: verschieden. Besondere Merkmale: hört Ihnen zu.'" ),
		["musiker"] = new( "Ein Kopfhörer", "Uralt, die Polster durchgewetzt. Er ist nirgends angeschlossen. Wenn man ihn ans Ohr hält, hört man die eigene Wohnung." ),
		["braut"] = new( "Ein Liebesbrief", "Aus vierzig fremden Briefen zusammengeschnitten. Er ergibt keinen Sinn, nur der letzte Satz ist selbst geschrieben: 'Ich möchte auch einmal gemeint sein.'" ),
		["monteur"] = new( "Ein Schaltplan", "Alle Telefonleitungen der Stadt laufen in einem Punkt zusammen. Unter Ihrem Laden. Daneben, neuer, mit Kugelschreiber: 'Stuhl 41 steht oben. Hinter der Kasse.'" ),
	};

	/// <summary>Menschen haben jemanden gesehen, der ihnen ähnlich war.</summary>
	public static readonly Dictionary<string, string> Sightings = new()
	{
		["krause"] = "Auf dem Monitor drehte einer meine Runde. Mein Gang, meine Lampe. Ich saß davor und habe Kaffee getrunken. Er hat jede Tür geprüft. Gründlicher als ich.",
		["lena"] = "Im Bus saß eine, die hat gezeichnet. Mit links, wie ich. Sie hat mich gezeichnet. Als ich ausstieg, hat sie mir das Blatt gegeben, und es war besser als alles, was ich kann.",
		["timo"] = "Auf dem Gerüst gegenüber stand einer in meiner Jacke. Ich hab gewunken. Er hat erst gewunken, als ich schon fertig war.",
		["albers"] = "In der Apotheke stand eine alte Frau vor mir und hat meinen Namen gesagt. Sie war so freundlich, Schätzchen. Ich hätte sie gern gekannt.",
		["sandner"] = "Eine Patientin hatte meine Zähne. Meine Füllung, unten rechts. Ich habe die Rechnung an mich selbst geschickt.",
		["jonas"] = "Mia sagt, vor der Schule stand ich schon einmal, bevor ich kam. Ich hätte ganz lange zugesehen, wie sie spielt. Und geweint.",
		["demir"] = "Einer stieg ein, nannte meine Adresse und schwieg. Am Ziel ist er ausgestiegen, vor meinem Haus. Er hat nur das Fenster angesehen. Dann ist er gegangen. Wie einer, der sich nicht traut.",
		["nadja"] = "Im Aufzug war ich zu zweit. Kein Spiegel. Sie hat mir auf die Hände geschaut und ihre genauso gefaltet.",
		["wanda"] = "Gestern war mein Stand schon aufgebaut, als ich kam. Alles richtig. Sogar die Äpfel poliert. Und keiner da.",
		["gustav"] = "Drüben am andern Ufer saß einer mit meiner Mütze. Drei Stunden. Als ich gehustet hab, hat er gehustet.",
		["eli"] = "Der Prof sagt, ich hätte mich schon eingetragen. War meine Unterschrift. Sogar der Fehler war drin, den ich immer mache.",
		["rosa"] = "Eine Kundin hat Maß nehmen lassen. Es waren meine Maße. Auf den Millimeter. Sie sagte: 'Sie ahnen nicht, wie lange ich dafür geübt habe.'",
		["vertreter"] = "Der Portier sagt, ich sei gestern abgereist. Er hat mir nachgewunken. Meine Frau sagt am Telefon, ich sei gut angekommen.",
		["studentin"] = "In der Scheibe vom Auto saß ich hinten. Auf der Rückbank. Ich habe mich nicht umgedreht. Ich habe das Radio lauter gemacht.",
		["tourist"] = "Beim Campingplatz hängt ein Foto von mir, mit allen anderen, am Lagerfeuer. War ich nie! Schaue aber sehr glücklich aus.",
		["paketbotin"] = "Ich klingle, und ich mach auf. Also: eine wie ich. Sie hat unterschrieben. Mit meinem Namen, nicht mit Kreuz. Die lernen schnell.",
		["wanderer"] = "Im Schnee war eine zweite Spur neben meiner. Gleiche Stiefel, gleiche Schrittlänge. Sie hörte nicht auf. Meine schon.",
		["musiker"] = "Einer hat gestern mein Lied gespielt. Das eine, das ich nie jemandem gezeigt hab. Er hat es zu Ende geschrieben.",
		["braut"] = "Im Laden für Brautmoden hängt ein Bild von mir. Ich lache darauf. Ich war nie dort. Ich habe auch nie so gelacht.",
		["monteur"] = "Am Mast war das Kabel schon geflickt. Mit meinem Knoten. Den Knoten hab ich mir selber ausgedacht.",
	};

	/// <summary>Ab Tag 7 weiß es jeder. Es kommen die, die es hinter sich haben. Nur einmal noch einkaufen.</summary>
	public static readonly Dictionary<string, Loss> Losses = new()
	{
		["krause"] = new( "Kaffee. Zeitung. Tabak. Ich will nur einmal, dass etwas so ist wie immer.", new[]{ "Ich bin gestern zurück ins Haus. Zu dem, was wie Gerda aussieht.", "Sie hatte den Tisch gedeckt. Für mich. Jeden Abend, seit ich weg bin. Das Essen stand noch da, vierzig Teller.", "Ich habe mich hingesetzt und gegessen. Dann habe ich getan, was man tun muss. Sie hat meine Hand gehalten, bis es vorbei war.", "Ich weiß nicht, wen ich da zum zweiten Mal begraben habe. Aber jemand hat auf mich gewartet." }, "Hat das getötet, was Gerda war. Es hatte jeden Abend für ihn gedeckt." ),
		["lena"] = new( "Hi. Wie immer. Bitte sag nichts, gib es mir einfach wie immer.", new[]{ "Mein Nachbar, weißt du, der meinen Namen geübt hat. Er hat geklopft. Er war am Verhungern.", "Er wollte nicht rein. Er wollte, dass ich ihn zeichne. Damit irgendwo steht, dass es ihn gab.", "Ich hab die ganze Nacht gezeichnet. Er hat stillgehalten wie noch nie einer. Er hatte jede Stunde ein anderes Gesicht.", "Am Morgen saß da nur noch ein Mantel. Das Buch ist fertig. Der Fuchs hat jetzt keins. Kein Gesicht, meine ich." }, "Hat einen von ihnen eine Nacht lang gezeichnet, bis er starb." ),
		["timo"] = new( "Moin. Zwei Kaffee. ... Einen. Einen Kaffee.", new[]{ "Merle hat das Regal gesehen und gelacht. Genau richtig gelacht. Da hab ich's gemerkt.", "Sie lacht sonst immer erst, wenn ich lache.", "Ich hab sie zum Bus gebracht. Hab gesagt, warte hier. Und dann hab ich die Agentur angerufen, aus der Zelle gegenüber.", "Sie hat gewartet. Die ganze Zeit. Sie hat mir einen Platz freigehalten auf der Bank." }, "Hat Merle gemeldet. Sie hat an der Haltestelle auf ihn gewartet." ),
		["albers"] = new( "Guten Abend, Schätzchen. Heute eine Dose mehr. Ich habe Besuch gehabt.", new[]{ "Mein Junge stand wieder vor der Tür. Diesmal habe ich aufgemacht.", "Ich wusste, was er ist. Ich bin alt, nicht dumm. Ich habe ihm Tee gemacht. Er hat mir erzählt, wie ich früher beim Abwasch gesungen habe. Das konnte er nicht wissen.", "Er sagte, er habe mir zwölf Jahre lang zugehört, bevor es hier überhaupt dunkel wurde. Ich sei das Schönste gewesen, was es dort unten gab.", "Dann ist er eingeschlafen, auf dem Sofa, und nicht mehr aufgewacht. Ich habe ihn zugedeckt. Irgendjemand muss sie doch auch einmal zudecken." }, "Ein Skinwalker starb auf ihrem Sofa. Er hatte ihr früher zugehört." ),
		["sandner"] = new( "Abend. Heute Schokolade. Fragen Sie nicht nach dem Obst.", new[]{ "Der mit den losen Zähnen kam wieder. Er brachte die anderen mit. Elf Stück im Wartezimmer. Sie haben eine Nummer gezogen.", "Dann kam die Agentur. Ich habe die Tür aufgemacht. Ich habe es getan. Ich hatte Angst um mich.", "Keiner hat sich gewehrt. Sie haben mich nur angesehen. Und jeder hat sich beim Rausgehen bedankt.", "Ich habe zweiunddreißig Zähne, wissen Sie. Ich habe nachgezählt. Es hilft nicht." }, "Hat elf Patienten an die Agentur ausgeliefert. Alle bedankten sich." ),
		["jonas"] = new( "Hallo. Nudeln. Nur eine Packung. Ich ... eine Packung reicht jetzt.", new[]{ "Ben hat geklopft. Dreimal. Wie ausgemacht.", "Ich habe durch die Tür gefragt, wie der Teddy heißt. Er hat geweint und gesagt: Papa, ich weiß es nicht mehr. Ich weiß es nicht mehr, aber ich bin es doch.", "Ich habe die Regel gemacht. Ich habe sie selbst gemacht. Ich habe nicht aufgemacht, und am Morgen musste ich tun, was man mit ihnen tut. Mia hat mir die Schaufel gehalten.", "Und jetzt liege ich wach und denke: Er war vier. Mit vier vergisst man so was. Mit vier vergisst man einfach so was." }, "Ben wusste den Namen des Teddys nicht. Jonas hat nicht aufgemacht. Er wird nie wissen, ob es Ben war." ),
		["demir"] = new( "Mein Freund. Heute kein Witz. Geben Sie mir das Brot.", new[]{ "Meine Frau hat mich gebeten, sie zu fahren. Nachts. An den Fluss.", "Sie sagte: Ich spüre, dass ich weniger werde. Morgen bin ich vielleicht sie. Ich will ankommen, solange ich es noch bin.", "Dreißig Jahre fahre ich Leute, wohin sie wollen. Ich habe das Taxameter ausgemacht. Wir haben im Auto gesessen, bis es hell wurde.", "Der Rücksitz ist noch warm. Ich lasse da niemanden mehr sitzen." }, "Hat seine Frau an den Fluss gefahren, bevor sie ersetzt werden konnte." ),
		["nadja"] = new( "Hey. Sag was Normales. Irgendwas. Bitte.", new[]{ "Ich habe meine Schwester gepflegt. Die ohne Puls. Zwei Wochen, in meinem Bett.", "Sie hat gesagt, sie wüsste nicht mehr, wo meine Schwester aufhört und wo sie anfängt. Sie wollte es ihr zurückgeben. Sie wusste nur nicht, wie.", "Am Ende hatte sie einen Puls. Ganz kurz. Ich schwöre es dir. Vier Schläge.", "Und ich habe sie nicht gemeldet, und ich habe es keinem gesagt, und ich weiß nicht, um wen ich weine." }, "Pflegte den Skinwalker ihrer Schwester. Am Ende hatte er einen Puls." ),
		["wanda"] = new( "Na. Auch noch da. Brot und Käse, Schatz. Das Ende der Welt ist ein Mittwoch geworden.", new[]{ "Mein Fischmann vom Nachbarstand. Zwanzig Jahre. Er war's nicht mehr, seit Montag, und jeder wusste es.", "Aber er hat den Alten den Fisch umsonst gegeben. Das hat der echte nie gemacht.", "Als sie ihn holten, haben die Alten sich vor ihn gestellt. Mit Gehstöcken. Drei davon sind auch weg.", "Zwei Pfund Zwiebeln, hab ich gesagt. Weißt du noch? Heute wollte niemand Zwiebeln." }, "Die Alten stellten sich vor einen Skinwalker, der ihnen Fisch schenkte." ),
		["gustav"] = new( "Nix gebissen. Ich hab auch nichts mehr dran.", new[]{ "Mein Bruder ist vor vierzig Jahren im Fluss geblieben. Gestern kam er ans Boot geschwommen.", "Er wollte nur rein. Er hat gezittert. Ich hab ihm gesagt, wer du auch bist, da ist eine Decke.", "Er hat die ganze Nacht gerudert. Und geredet. Alles, was mein Bruder mir hätte erzählen können.", "Dann hat er gesagt, der Fluss sei jetzt still genug, und ist wieder reingestiegen. Ich hab die Leine nicht ausgeworfen. Ich hätte sollen." }, "Sein toter Bruder ruderte eine Nacht mit ihm und ging zurück ins Wasser." ),
		["eli"] = new( "Hey. Ich hab's passend. Ich hab extra gezählt.", new[]{ "Mein Mitbewohner konnte den Satz irgendwann. 'Guten Tag, ich bin Eli.' Besser als ich.", "Wir haben eine Münze geworfen, wer von uns zur Prüfung geht. Kein Witz. Er hat gewonnen.", "Er hat bestanden. Eins Komma null. Sie haben ihn danach auf dem Flur geholt, und er hat gerufen: 'Es ist alles in Ordnung, ich bin Eli, ich bin Eli.'", "Damit sie nicht nach mir suchen. Verstehst du? Der hat das für mich gemacht. Und ich hab nicht mal gewusst, wie er heißt." }, "Sein Doppelgänger ließ sich an seiner Stelle verhaften." ),
		["rosa"] = new( "Guten Abend. Ich backe heute nicht. Ich wollte nur die Eier in der Hand halten.", new[]{ "Mein Mann kam aus der Werkstatt und hat mir die Haare gekämmt. In dreißig Jahren hat er mir nie die Haare gekämmt.", "Ich habe ihn eine Woche behalten. Ich habe es gewusst und ihn behalten. Es war die schönste Woche meiner Ehe.", "Dann hat er die Nachbarin angesehen, so hungrig. Da habe ich die große Schere genommen. Er hat den Kragen selbst aufgeknöpft.", "Er hat gesagt: 'Du nähst mich doch wieder zu?' Und ich habe ihn zugenäht. Mit dem guten Faden." }, "Behielt den Skinwalker ihres Mannes eine Woche. Dann tötete sie ihn mit der Schere." ),
		["vertreter"] = new( "Guten Abend. Ein Schloss, bitte. Kleiner Scherz. Wasser.", new[]{ "Ich habe zu Hause angerufen, und ich bin rangegangen. Ich habe mit mir gesprochen.", "Er sagte: Die Kinder schlafen. Deine Frau lacht wieder. Ich habe zugehört, wissen Sie, und im Hintergrund hat sie wirklich gelacht.", "Er hat gefragt, ob ich zurückwill. Er würde gehen. Er meinte es ernst.", "Ich habe gesagt: Passen Sie gut auf sie auf. Klack." }, "Ein Skinwalker lebt bei seiner Familie. Er hat ihn dort gelassen." ),
		["studentin"] = new( "Hallo. Sie hat aufgemacht. Tante Ruth hat endlich aufgemacht.", new[]{ "Drinnen war es sauber. Es gab Kuchen. An jedem Platz saß Tante Ruth.", "Neun Stück. Sie haben alle gleichzeitig gesagt: Setz dich, Kind, du bist ja ganz kalt.", "Ich habe mich hingesetzt. Ich war so müde. Sie haben für mich gesungen, und ich habe geschlafen, zum ersten Mal seit Wochen.", "Heute früh habe ich von außen abgeschlossen und die Nummer gewählt, die im Fernsehen läuft. Neun Hände am Fenster. Sie haben mir gewinkt. Sie wussten es." }, "Neun Tante Ruths gaben ihr einen Schlafplatz. Sie hat sie alle gemeldet." ),
		["tourist"] = new( "Servus. Heute geht es zum See. Sicher. Heute ganz sicher.", new[]{ "Meine Frau ist wieder da. Ohne Koffer. Sie sagt, sie habe mich vermisst.", "Und ich, ich sehe immer nur das Gute, wissen Sie ja. Also habe ich das Gute gesehen. Drei Tage lang.", "Heute Morgen hat sie gefragt, wie sie eigentlich heißt. Ganz leise. Als dürfte ich es nicht merken.", "Ich habe ihr einen Namen gegeben. Einen neuen. Sie hat so geweint. Wir fahren jetzt zum See, und dann sehen wir weiter. Prost." }, "Hat dem Skinwalker seiner Frau einen eigenen Namen geschenkt." ),
		["paketbotin"] = new( "Hi. Ich hab heute Zeit. Ist das nicht furchtbar? Ich hab Zeit.", new[]{ "Vierzig Pakete, und keiner macht auf. Ich hab sie alle selbst aufgemacht, auf der Treppe.", "Es waren Spiegel. In jedem einzelnen. Bestellt von denen. Vierzig Leute, die sich einen Spiegel bestellen.", "In der letzten Wohnung saß einer davor und hat gefragt: 'Können Sie mir sagen, welcher Teil davon ich bin?'", "Ich hab auf seine Hände gezeigt. Mir ist nichts Besseres eingefallen. Er hat sie angeschaut, als hätte ich ihm was geliefert." }, "Alle Skinwalker hatten Spiegel bestellt." ),
		["wanderer"] = new( "Grüß dich. Ich gehe heute weiter. Oder morgen.", new[]{ "Die Stiefel vor meiner Hütte, die mit den Spitzen zum Haus: Ich habe neben ihnen geschlafen, draußen, damit er reinkann.", "Er hat nichts angefasst. Er hat nur das Feuer angesehen. Er sagte, da unten hatten sie nie ein Feuer.", "Dann kamen die mit den Hunden den Kirchberg hoch. Er hätte mein Gesicht nehmen können. Er hat gefragt, ob er darf.", "Ich habe Nein gesagt. Er hat genickt und ist zu ihnen hinuntergegangen. Tausend Kilometer, und das war der höflichste Mensch, den ich getroffen habe." }, "Einer bat ihn um sein Gesicht, nahm das Nein an und ließ sich holen." ),
		["musiker"] = new( "Abend. Gestern war ausverkauft. Heute ist es für immer aus.", new[]{ "Die vierzig im Keller. Ich hab für sie gespielt, bis mir die Finger bluteten. Sie wollten keine Zugabe. Sie wollten, dass ich rede.", "Also hab ich geredet. Von meinem Vater, vom Trinken, von allem. Und sie haben zugehört. So hat mir noch nie einer zugehört.", "Als die Agentur die Treppe runterkam, hat keiner aufgehört zuzuhören. Bis zum Schluss haben sie mich angesehen.", "Ich hab vierzigmal Applaus gewollt. Ich hab vierzigmal was Besseres gekriegt, und ich hab die Tür nicht abgeschlossen." }, "Vierzig von ihnen hörten ihm zu, bis die Agentur kam." ),
		["braut"] = new( "Ich habe das Tor aufgemacht. Schokolade, bitte. Es ist ja jetzt doch gefeiert worden.", new[]{ "Er stand da mit den Blumen, wie jeden Abend. Ich habe gesagt: Dann komm.", "Wir haben geheiratet. Nur wir zwei, im Garten. Er hat das Gelübde auswendig gekonnt, meins auch.", "Bei 'bis dass der Tod' hat er mich gebeten, es zu tun, bevor er Hunger bekommt. Er sagte, so gemeint gewesen sei er noch nie.", "Das auf dem Kleid ist kein Wein. Aber danke, dass Sie nicht gefragt haben." }, "Hat den falschen Bräutigam geheiratet und ihn auf seine Bitte getötet." ),
		["monteur"] = new( "Tach. Ich lass das Licht jetzt an. Überall. Bis nichts mehr kommt.", new[]{ "Ich war unten. Ganz unten, hinter der Mauer. Da stehen vierzig Stühle im Kreis. Mit Kopfhörern.", "Auf jedem war eine Kuhle. Wie vom Sitzen. Zwölf Jahre Sitzen.", "An der Wand haben sie Striche gemacht, für die Tage. Irgendwann werden aus den Strichen Gesichter. Irgendwann sind es unsere.", "Ich hab die Leitung wieder angeklemmt. Weiß auch nicht. Falls noch einer zuhört. Hab reingesagt: Tut mir leid." }, "Hinter der Mauer: vierzig Stühle, vierzig Kopfhörer, zwölf Jahre Striche." ),
	};

	/// <summary>Skinwalker ab Tag 7: Entweder trauern sie nicht, oder sie trauern um das Falsche.</summary>
	public static readonly string[] NoGrief =
	{
		"Guten Abend. Bei uns ist niemand gestorben. Bei uns sind alle noch da. In mir.", "Alle weinen heute. Ich habe es auch versucht. Schauen Sie. Ist das nass genug?", "Es tut mir leid für Ihren Verlust. Das sagt man. Welchen hatten Sie?",
		"Ich habe jemanden verloren. Ich weiß nur nicht mehr, ob ich es war.", "Ein schöner Tag. Endlich reden die Leute miteinander.",
	};
	public static readonly string[][] LateWalkerTalks =
	{
		new[]{ "Ich habe einen Mann gehabt. Oder eine Tochter. Es war jemand, der gelacht hat.", "Ich behalte immer nur das Lachen." }, new[]{ "Man fragt mich jetzt überall, wer ich bin.", "Vierzig Jahre hat keiner gefragt. Und jetzt ist die richtige Antwort plötzlich wichtig." },
		new[]{ "Ich war heute auf drei Beerdigungen. Auf einer lag ich.", "Es waren viele Leute da. Es war sehr schön." }, new[]{ "Wissen Sie, ich dachte, ich sei es. Bis gestern. Bis meine Hand abging.", "Und ich dachte: Schade. Ich mochte mich." },
	};
	/// <summary>Anzeichen "Fremde Erinnerung": gehört nachweislich jemand anderem (Id = wem).</summary>
	public static readonly (string Owner, string Line)[] Stolen =
	{
		("albers", "Ich muss mich beeilen. Konrad wartet auf sein Futter."), ("krause", "Den Hut hat mir Gerda geschenkt. Welchen Hut? Ach."), ("lena", "Freitag muss das Buch fertig sein. Das mit dem Fuchs."), ("timo", "Ich habe Höhenangst. Aber sagen Sie es nicht den Jungs vom Bau."),
		("jonas", "Ben schläft nur mit Licht. Ich schlafe jetzt auch nur mit Licht."), ("demir", "Meine Tochter studiert in Izmir. Medizin! Ich bin so stolz."), ("nadja", "Ich komme gerade von der Station. Mein Kittel ist noch nass."), ("sandner", "Nüsse vertrage ich nicht. Lesen Sie mir bitte das Etikett vor."),
	};

	/// <summary>Immer derselbe Film. Bild: textures/film/{0..5}.png</summary>
	public const string FilmTitle = "Der letzte Zug nach Norden";
	public static readonly string[] Film =
	{
		"'Der letzte Zug nach Norden', 1961. Das Bild rauscht an derselben Stelle wie immer.", "Ein Mann mit Aktenkoffer steht am Bahnsteig. Niemand bringt ihn zum Zug. Sie sprechen seinen ersten Satz mit.",
		"Eine Frau läuft neben dem Waggon her und ruft etwas. Man hört nie, was. Als Kind haben Sie sich jedes Mal etwas anderes ausgedacht.", "Er sitzt am Fenster. Die Stadt fährt an ihm vorbei. Er sieht nicht traurig aus. Das haben Sie nie verstanden.",
	};
	/// <summary>Das Ende des Films, je nachdem, wie oft man ihn schon gesehen hat.</summary>
	public static readonly string[] FilmEnd =
	{
		"ENDE. Ihre Mutter hat an dieser Stelle immer das Licht angemacht. Sie sitzen noch eine Weile im Dunkeln.", "ENDE. Es riecht für einen Moment nach ihrer Küche. Nach Bohnerwachs und Birnen.", "ENDE. Seit wann haben Sie keinen anderen Film mehr gesehen? Seit wann wollten Sie keinen?",
		"ENDE. Es ist das Einzige hier, das jeden Abend gleich ausgeht.", "ENDE. Im Abspann steht ein Kassierer. Der stand da doch sonst nicht.", "ENDE. Heute verstehen Sie sein Gesicht. Er ist nicht traurig, weil er endlich nicht mehr zuhören muss.",
		"ENDE. Sie haben alles mitgesprochen. Auch die Frau. Jetzt wissen Sie, was sie ruft. Es ist Ihr Name. Sie verstehen ihn nicht.", "ENDE. Der Fernseher ist aus. Der Film war schon seit einer Weile aus.", "ENDE. Sie wissen jetzt, dass es diesen Zug wirklich gibt.", "ENDE. Sie packen den Aktenkoffer. Er ist leer. Er war im Film auch leer.",
	};

	/// <summary>Auf der Treppe nach unten, nachts. Der Reihe nach, je Runde eine.</summary>
	public static readonly string[] Stairs =
	{
		"Vierzehn Stufen. So viele sind es.", "Achtundzwanzig. Sie haben sich verzählt.", "Unten müsste längst die Tür kommen.", "Die Bilder hängen anders als vorhin.", "Jemand geht mit Ihnen. Immer eine Stufe später.", "Hier waren Sie schon.",
	};
}
