/// <summary>Jemand, der am nächsten Tag vor der Theke steht und fragt. Bild: textures/people/kin_{Id}_base.png</summary>
/// <param name="Ask">Womit er hereinkommt.</param>
/// <param name="Human">Was passiert, wenn man die Wahrheit sagt und sich geirrt hatte.</param>
/// <param name="Walker">Was passiert, wenn man die Wahrheit sagt und recht hatte. Es hilft nicht.</param>
/// <param name="Lie">Was passiert, wenn man nichts gesehen haben will.</param>
/// <param name="Sight">Was man abends durch das Fernglas davon sieht.</param>
public sealed record Kin( string Name, string Ask, string Human, string Walker, string Lie, string Sight );

/// <param name="Plea">Was die Person sagt, sobald der Finger auf dem Knopf liegt. Mensch und Skinwalker sagen dasselbe, denn er hat auch ihre Angst gelernt.</param>
/// <param name="Love">Was der Skinwalker erst sagt, wenn der Knopf gedrückt ist.</param>
public sealed record Heart( string[] Plea, string[] Love, Kin Kin );

/// <summary>
/// Warum es wehtun muss. Skinwalker sind nicht einfach böse: Sie haben jemandem so lange zugesehen, bis sie sein Leben geliebt haben.
/// Dann durfte es niemand anderes mehr haben, auch er selbst nicht. Manche bereuen es jede Nacht.
/// </summary>
public static class Hearts
{
	public static readonly Dictionary<string, Heart> All = new()
	{
		["krause"] = new(
			new[]{ "Was macht Ihre Hand da unten?", "Nehmen Sie die da weg. Bitte. Ich hab mein Leben lang auf andere aufgepasst. Auf mich musste nie einer aufpassen.", "Ich hab heute in den Hut gesprochen. Als wäre Gerda da drin. Macht so was einer von denen? Sagen Sie es mir. Macht so einer das?" },
			new[]{ "Ich habe ihm elf Nächte zugesehen. Er hat jedes Mal den Hut abgenommen, bevor er ins Schlafzimmer ging. Für ein leeres Bett.", "So wollte ich auch einmal geliebt werden. Nur einmal. Ich habe ihn gebeten, mir den Hut zu leihen, und er hat Nein gesagt.", "Ich habe ihn festgehalten, bis er still war. Seitdem nehme ich den Hut ab, jeden Abend. Und es kommt nichts. Es kommt einfach nichts." },
			new( "Jule, seine Enkelin", "Entschuldigung. Ich bin Jule. Mein Opa kauft hier ein. Kaffee, Zeitung, Tabak. Er ruft immer an, bevor die Schicht anfängt. Gestern hat er nicht angerufen. War er hier?",
				"'Von Ihnen', sagt sie. Sie sieht das Regal mit dem Tabak an. 'Er hat gesagt, Sie sind der Einzige, der nachts noch Guten Abend sagt.'",
				"'Seit wann?', fragt sie. Sie rechnet, und man sieht, bei welchem Anruf sie ankommt. 'Er hat gesagt, dass er stolz auf mich ist. Das hat er vorher nie gesagt.'",
				"'Dann kommt er bestimmt noch.' Sie kauft eine Packung Tabak. Damit er welchen hat.", "Vor der Nummer 4 sitzt ein Mädchen mit einer Packung Tabak auf den Knien. Sie hat ihm das Licht im Flur angemacht." ) ),
		["lena"] = new(
			new[]{ "Warum guckst du so? Warum guckst du auf einmal so?", "Nein. Nein, nein, nein. Ich hab zwei Jahre lang jeden Abend hier gestanden. Du weißt, was ich esse. Keiner weiß, was ich esse.", "Guck mich an. Ich heul, okay? Da, das ist echt, das brennt. Bitte nimm die Hand da weg." },
			new[]{ "Sie hat beim Zeichnen die Zunge zwischen den Zähnen gehabt. Ich stand ein halbes Jahr am Fenster, nur deswegen.", "Ich konnte alles nachmachen. Die Zunge, den Strich, das Lachen. Ich dachte, dann bin ich gemeint, wenn jemand Lena sagt.", "Sie hat mir die Tür aufgemacht, weil ich so traurig aussah. Das war das Netteste, was je einer für mich getan hat. Und dann hatte ich solchen Hunger." },
			new( "Mara, ihre Schwester", "Hallo. Meine Schwester geht nicht ans Telefon. Lena. Sushi, Cola light, redet zu viel. Sie hat gesagt, hier an der Kasse kennt man sie besser als ich. Stimmt das?",
				"'Gemeldet', wiederholt sie. Dann zieht sie ein Blatt aus der Tasche. 'Das sollte ich Ihnen geben, wenn das Buch fertig ist.' Auf dem Blatt ist ein Dachs. Er trägt Ihren Kittel. Er passt auf.",
				"'Sie hat mich vorgestern angerufen', sagt sie. 'Einfach so. Wir haben zwei Stunden geredet. Wir haben uns vertragen.' Sie hält sich an der Theke fest. 'Mit wem habe ich mich da vertragen?'",
				"'Sie ist bestimmt sauer auf mich', sagt sie. 'Das ist sie immer.' Sie klingt erleichtert. Das ist kaum auszuhalten.", "In der Hafengasse klebt eine Frau Zettel an die Laternen. Auf jedem ist ein Fuchs. Darunter steht: Ruf an, du hattest recht." ) ),
		["timo"] = new(
			new[]{ "Ey. Was ist das für ein Knopf?", "Nee. Nee, Mann. Ich bin zwanzig. Ich hab noch nie ... ich war noch nicht mal am Meer. Bitte.", "Ich hab Angst. Da, ich hab's gesagt. Ich hab immer Angst, da oben, jeden Tag. Sagen Sie's keinem. Aber drücken Sie nicht." },
			new[]{ "Er hatte solche Angst da oben und ist trotzdem jeden Morgen hochgestiegen. Ich lag unter dem Gerüst und habe ihn angesehen wie andere die Sonne.", "Ich wollte wissen, wie das ist: etwas zu haben, das man verlieren kann.", "Er ist nicht gefallen. Das steht in der Zeitung, aber er ist nicht gefallen. Er hat meine Hand genommen. Er dachte, ich ziehe ihn hoch." },
			new( "Merle, mit dem Bus gekommen", "Hi. Ist Timo hier? Wir waren verabredet, unten an der Haltestelle. Er hat Kerzen gekauft, hat er mir geschrieben. Und dass ich nicht lachen soll.",
				"Sie lacht. Kurz, aus Versehen. Dann begreift sie es. 'Ich hab gedacht, er hat mich sitzen lassen', sagt sie. 'Ich war die ganze Nacht so wütend auf ihn.'",
				"'Aber er hat mir geschrieben', sagt sie. 'Gestern noch. Er hat geschrieben: Ich übe für dich.' Sie zeigt Ihnen das Telefon. Sie will, dass Sie sagen, dass das süß ist.",
				"'Okay. Dann warte ich halt noch.' Sie setzt sich draußen auf den Bordstein und richtet sich die Haare.", "An der Haltestelle sitzt Merle. Der letzte Bus ist seit Tagen gefahren. Neben ihr brennen zwei Kerzen." ) ),
		["albers"] = new(
			new[]{ "Schätzchen? Ist Ihnen nicht gut? Sie sind ja ganz weiß.", "Ach so. Ach, Kind. Doch nicht ich. Ich bin achtundsiebzig, was soll denn an mir noch einer haben wollen?", "Ich habe keine Angst. Ich bin nur so erschrocken, dass Sie es sind. Wer gibt denn dann dem Konrad zu fressen?" },
			new[]{ "Sie hat beim Abwasch gesungen. Ich kannte jedes Lied. Ich kannte sie länger als ihr Mann.", "Ich habe an ihrer Tür gekratzt wie eine Katze, und sie hat aufgemacht und gesagt: Na, du armes Ding.", "Ich wollte das armes Ding bleiben. Ich wollte es so sehr. Danach habe ich abgewaschen und gesungen, und der Kater hat geschrien. Er schreit seitdem." },
			new( "Finn, der Nachbarsjunge", "Ich bin Finn, von nebenan. Konrad war die ganze Nacht an meiner Tür. Er hat noch nie an meiner Tür gekratzt. Er geht doch nie weg von Frau Albers. Wissen Sie, wo sie ist?",
				"Er nickt ganz lange. 'Sie hat mir Lesen beigebracht', sagt er. Dann liest er Ihnen laut vor, was auf dem Knopf steht. Er liest es ohne einen Fehler.",
				"'Darum hat Konrad sie angefaucht', sagt er. 'Ich hab mit ihm geschimpft.' Er fängt an zu weinen. Nicht wegen ihr. Wegen des Katers.",
				"'Dann nehme ich ihn so lange', sagt er. Er zählt Münzen auf die Theke. Es reicht für eine halbe Dose. Sie geben ihm eine ganze.", "Im Fenster der Nummer 6 sitzt der alte Kater. Davor steht ein Junge mit einer offenen Dose und redet auf ihn ein." ) ),
		["sandner"] = new(
			new[]{ "Sie haben gerade unter die Theke gegriffen. Ich kenne das. Meine Patienten greifen auch so, kurz bevor es wehtut.", "Hören Sie zu. Ich habe eine Praxis voller Abdrücke, und keiner passt mehr zu irgendwem. Ich bin die Einzige, die das noch beweisen kann.", "Ich bitte nie. Ich habe das nie gelernt. Bitte. So sagt man das doch? Bitte." },
			new[]{ "Sie hat jedem gesagt, dass es gleich vorbei ist. Und dann hat sie dabei die Hand auf die Schulter gelegt. Ganz kurz. Es stand in keinem Lehrbuch.", "Ich war elfmal ihr Patient. Immer ein anderer. Ich hatte nie Schmerzen. Ich wollte nur die Hand.", "Beim zwölften Mal hat sie nachgezählt. Ich habe ihr gesagt, dass es gleich vorbei ist. Ich habe die Hand auf ihre Schulter gelegt. Ich habe es gut gemacht." },
			new( "Arne, ihr Mann", "Guten Abend. Ich suche meine Frau. Sie hat mir heute früh einen Apfel hingelegt, wie immer. Der liegt noch da. Ich habe mich nicht getraut, ihn zu essen, bevor ich weiß, wo sie ist.",
				"'Zweiunddreißig', sagt er. 'Sie hatte zweiunddreißig Zähne. Sie hätten nur nachzählen müssen.' Er sagt es nicht laut. Er sagt es wie jemand, der es noch sehr oft sagen wird.",
				"Er holt den Apfel aus der Tasche und legt ihn auf die Theke. 'Den hat sie mir hingelegt', sagt er. 'Heute früh. Mit dem Stiel nach oben, so wie ich es mag.' Er sieht ihn an. 'Woher wusste es das?'",
				"'Sie arbeitet zu viel', sagt er. 'Ich esse ihn heute Abend, mit ihr zusammen.'", "Vor der Praxis steht ein Mann und poliert das Schild. Er hat einen Apfel in der Tasche. Man sieht, wie er sie ausbeult." ) ),
		["jonas"] = new(
			new[]{ "Nicht. Nicht jetzt. Was auch immer das ist, nicht jetzt, die Kinder sind im Auto.", "Ich hab nicht geschlafen, okay? Ich seh scheiße aus, ich weiß das. Ich bin allein mit zwei Kindern und nachts steht einer im Garten, der aussieht wie ich.", "Fragen Sie mich was. Fragen Sie mich, was Ben im Arm hat, wenn er schläft! Bitte! Ich weiß das! Ein Vater weiß das!" },
			new[]{ "Ben hat im Schlaf Papa gesagt. Das Fenster war offen. Er hat es zu mir gesagt. Ich weiß, dass er es nicht zu mir gesagt hat.", "Ich bin jede Nacht wiedergekommen. Ich habe nur im Garten gestanden. Ich hätte ewig da stehen können, wenn er mich nicht gesehen hätte.", "Den Kindern habe ich nie etwas getan. Nie. Ich habe ihnen Nudeln gemacht. Schreiben Sie das auf. Ich habe ihnen jeden Abend Nudeln gemacht, und einmal hat Mia gelacht." },
			new( "Mia, sechs Jahre", "Hallo. Ich darf eigentlich nicht allein raus. Papa hat gesagt, zwei Minuten. Wir haben ganz lange gezählt. Ben kann nur bis zwanzig. Haben Sie meinen Papa?",
				"Sie hört Ihnen zu, wie Kinder zuhören, die alles verstehen. 'Aber er hat doch nur Nudeln gekauft', sagt sie. Dann fragt sie, ob Sie jetzt den Motor ausmachen können. Ben hat Angst vor dem Geräusch.",
				"'Ich weiß', sagt sie. 'Der neue Papa hat nie geschimpft.' Sie malt mit dem Finger auf die Theke. 'Ich hab nichts gesagt. Ich wollte nicht, dass Ben noch einen verliert.'",
				"'Okay', sagt sie. 'Dann fangen wir noch mal bei eins an.'", "Auf der Schaukel hinter der Nummer 8 sitzt ein Mädchen. Sie schaukelt nicht. Sie zählt." ) ),
		["demir"] = new(
			new[]{ "Mein Freund. Warum ist es so still? Warum sagen Sie nichts?", "Dreißig Jahre fahre ich die Leute nach Hause. Betrunkene, Verliebte, Halbtote. Ich habe jeden nach Hause gebracht. Jeden.", "Ich habe eine Tochter. Sie ruft sonntags an. Morgen ist Sonntag. Lassen Sie mich noch einmal rangehen. Nur noch ein einziges Mal rangehen." },
			new[]{ "Ich saß immer hinten rechts. Er hat mit mir geredet, obwohl ich nie geantwortet habe. Von Izmir, vom Regen, von der Prüfung in Anatomie.", "Ich habe mitgelernt. Ich kann Ihnen jeden Knochen der Hand aufsagen. Ich war so stolz auf sie. Ich hatte noch nie jemanden, auf den ich stolz war.", "Am Sonntag bin ich rangegangen. Sie hat gesagt: Papa, du klingst so glücklich. Da lag er noch im Kofferraum." },
			new( "Frau Demir", "Mein Mann ist nicht nach Hause gekommen. Ich habe für drei gedeckt. Er sagt immer, eines Tages bringt er den von der Kasse mit, der isst doch nichts Richtiges. Haben Sie ihn gesehen?",
				"Sie setzt sich auf den Boden, mitten in den Laden. 'Morgen ruft sie an', sagt sie. 'Sie hat die Prüfung bestanden. Ich wollte, dass er es zuerst hört.'",
				"'Er hat den Tee getrunken', sagt sie. 'Gestern. Mit drei Stück Zucker, wie immer. Ich habe ihm die Füße massiert.' Sie sieht ihre Hände an, als müsste man sie jetzt abgeben.",
				"Sie stellt eine Schüssel auf die Theke, in ein Handtuch gewickelt. 'Dann essen Sie wenigstens', sagt sie. 'Solange es warm ist.'", "Am Nordring brennt eine Kerze. Die Frau am Fenster hebt alle paar Minuten ein Telefon ab, das nicht klingelt." ) ),
		["nadja"] = new(
			new[]{ "Du hast den Finger drauf, oder? Ich seh das an deinem Handgelenk.", "Ich hab gerade sechzehn Stunden Leute festgehalten, die sterben. Ich kann jetzt nicht auch noch selbst dran sein. Ich kann das heute einfach nicht.", "Ich wein gar nicht, das läuft nur so. Das läuft seit Tagen so. Bitte. Lass mich schlafen. Ich will doch nur schlafen." },
			new[]{ "Nachts hat sie denen die Hand gehalten, die keinen hatten. Ich habe mich dazugelegt. In das leere Bett am Fenster.", "Sie hat meine Hand gehalten. Vier Stunden. Sie hat keinen Puls gefunden und ist trotzdem geblieben.", "Man kann so jemanden nicht mehr gehen lassen. Verstehen Sie das? Ich habe sie so fest gehalten. Ich habe nicht gemerkt, wann es zu fest war." },
			new( "Samir, von der Station", "Ich bin Samir, ich arbeite mit Nadja. Sie war heute nicht da. Nadja war noch nie nicht da. Ich hab ihre Zimmer mitgemacht. Alle fragen nach ihr. Was soll ich denen sagen?",
				"'Zehn Sekunden', sagt er. 'Zwei Finger, zehn Sekunden. Das hätten Sie gekonnt.' Er legt Ihre Finger an seinen Hals, damit Sie wissen, wie es sich anfühlt. Dann geht er.",
				"'Sie hat gestern einem Mann die Augen zugemacht', sagt er. 'Ganz vorsichtig. Ich dachte noch: So gut wie Nadja macht das keiner.' Er lacht, und es hört sich an, als täte es ihm weh.",
				"'Sie schläft bestimmt', sagt er. 'Endlich. Ich weck sie nicht.'", "Vor der Ambulanz stehen Leute an. Ein Mann geht die Schlange entlang und hält jedem kurz das Handgelenk." ) ),
		["wanda"] = new(
			new[]{ "Na, was wird das denn? Schatz. Was wird das?", "Ich hab Kartoffeln im Wagen. Für den Tiedemann und die Lotte und die vom vierten Stock. Die haben seit gestern nichts.", "Jetzt heul ich auch noch, guck mal. Auf dem Markt heulst du nicht, da friert's dir fest. Bitte, Schatz. Ich bin bloß die Wanda." },
			new[]{ "Sie hat jedem eine Kartoffel zu viel eingepackt und so getan, als hätte sie sich verzählt. Siebzehnmal am Tag verzählt.", "Mir hat sie auch eine gegeben. Ich wusste nicht, was man damit macht. Ich habe sie gehalten, bis sie gekeimt hat.", "Ich wollte nur ihr Lachen. Nur das. Aber es war angewachsen." },
			new( "Herr Tiedemann", "Tiedemann mein Name. Ich will nicht stören. Die Wanda bringt mir donnerstags Kartoffeln. Sie verzählt sich immer zu meinen Gunsten. Ich wollte ihr nur sagen, dass ich das gemerkt habe.",
				"'Ach', sagt er. Er steht noch eine Weile da, mit dem Hut in der Hand. 'Jetzt habe ich es ihr nie gesagt.' Den Beutel für die Kartoffeln faltet er zusammen, sehr klein.",
				"'Am Donnerstag war es genau richtig', sagt er. 'Auf das Gramm. Ich hab mich gewundert.' Er nickt. 'Sie hat sich nie richtig verzählt. Daran hätte ich es merken können.'",
				"'Dann warte ich auf Donnerstag', sagt er. Es ist Freitag.", "Am leeren Obststand sitzt ein alter Mann. Er hat einen Beutel dabei. Er hält ihn auf." ) ),
		["gustav"] = new(
			new[]{ "Ganz ruhig. Ganz ruhig, Junge. Nimm die Hand da hoch, wo ich sie sehe.", "Ich hab ein Boot und einen Bruder, mit dem ich seit neun Jahren nicht rede. Mehr bin ich nicht. Das lohnt doch nicht.", "Ich wollt ihn morgen anrufen. Ich sag das jeden Tag. Aber morgen hätt ich's gemacht. Glaub mir das. Morgen." },
			new[]{ "Er konnte stundenlang dasitzen, und keiner hat ihn gefragt, wer er ist. Ich lag unten im Wasser und habe seine Schnur angesehen.", "Da unten haben wir nie geschwiegen. Vierzig Stimmen, den ganzen Tag. Er hatte so eine schöne Stille.", "Ich bin zu ihm ins Boot gestiegen. Er hat zur Seite gerückt. Er hat wirklich zur Seite gerückt. Es hat nur nicht gereicht für zwei." },
			new( "Henning, sein Bruder", "Petersen. Henning. Ich such meinen Bruder. Wir haben uns gestritten, um ein Boot, neun Jahre her. Er hat mir gestern auf Band gesprochen. Da war nur Wasser drauf und dann: Komm doch mal vorbei.",
				"Er nimmt eine Flasche Bier aus dem Regal und stellt sie vor sich hin. Und dann eine zweite, daneben. 'Neun Jahre', sagt er. 'Und einen Tag.'",
				"'Dann war er das gar nicht auf dem Band', sagt er. Er denkt nach. 'Aber einer hat angerufen. Irgendeiner hat gewollt, dass wir uns vertragen.' Er zahlt das Bier. Zwei Flaschen.",
				"'Dann ist er auf dem Wasser', sagt er. 'Ich setz mich an den Steg. Diesmal wart ich.'", "Am Steg sitzt ein Mann mit zwei Flaschen Bier. Eine hat er aufgemacht und neben sich gestellt. Er redet mit dem Wasser." ) ),
		["eli"] = new(
			new[]{ "Oh. Oh Gott. Hab ich zu wenig gezahlt? Ich kann's holen. Ich kann alles holen.", "Ich bin niemand Besonderes. Wirklich. Ich bin der, den keiner in der Gruppe haben will. Wer sollte denn mich nachmachen?", "Meine Mutter hat mir Geld überwiesen. 'Kauf dir was Warmes', stand da. Ich hab's noch nicht gelesen, als es noch ging. Bitte." },
			new[]{ "Wir waren zusammen in einem Zimmer. Er hat gelernt, und ich habe gelernt. Er für die Prüfung, ich für ihn.", "Er hat gesagt: Du kannst ruhig lauter üben, ich hör eh Musik. Keiner hat mich je so wenig schlimm gefunden.", "Ich habe ihn erst gegessen, als er schon schlief. Ich habe die Prüfung geschrieben. Ich habe bestanden. Ich wollte es ihm sagen und bin in das Zimmer gerannt." },
			new( "Frau Sommer, seine Mutter", "Guten Abend. Ich bin mit dem letzten Zug gekommen. Mein Sohn wohnt hier, Eli. Er ist schüchtern, er würde nie anrufen, wenn etwas ist. Er schreibt dann: Alles gut. Er hat geschrieben: Alles gut.",
				"Sie sagt nichts. Sie holt einen Schal aus der Tasche, selbst gestrickt, noch mit der Nadel darin. Sie fragt Sie, ob Ihnen kalt ist. Sie will ihn nicht wieder mitnehmen.",
				"'Er hat bestanden', sagt sie. 'Er hat mich angerufen und geschrien vor Glück. So habe ich ihn nie gehört.' Sie sieht Sie an. 'Darf ich das trotzdem behalten? Den Anruf?'",
				"'Alles gut also', sagt sie. Sie kauft Nudeln. Sie will für ihn kochen, wenn er kommt.", "Im Wohnheim brennt Licht in der Küche. Eine Frau rührt in einem Topf. Sie deckt jeden Abend neu." ) ),
		["rosa"] = new(
			new[]{ "Was haben Sie denn? Sie schauen, als wäre ich aus der Naht gegangen.", "Nein. Bitte nicht. Ich habe nebenan einen Teller hingestellt, ich muss schauen, ob sie gegessen hat. Sie hat doch nur mich.", "Nehmen Sie meine Hände. Da. Lauter Stiche. So etwas kann man doch nicht nachmachen, so viele kleine Stiche." },
			new[]{ "Sie hat Kleider genäht für Leute, die sie nie eingeladen haben. Und in jeden Saum hat sie etwas hineingestickt, ganz klein: Alles Gute.", "Ich habe jeden Saum aufgetrennt und gelesen. Alles Gute. Alles Gute. Es hat nie jemand gemerkt außer mir.", "Ich bat sie um ein Kleid, das passt. Sie hat Maß genommen und geweint, weil an mir nichts blieb. Sie hat gesagt: Dann nehmen Sie doch mich. Das sagt man so. Ich weiß jetzt, dass man das nur so sagt." },
			new( "Frau Bach, die Nachbarin", "Ich bin die von nebenan. Ich war seit März nicht draußen. Rosa stellt mir immer etwas vor die Tür. Heute stand nichts da. Da habe ich die Schuhe gesucht und bin gegangen. Wo ist sie?",
				"'Ich habe nie aufgemacht', sagt sie. 'Ich habe immer gewartet, bis sie weg ist. Ich dachte, dafür ist noch Zeit.' Ihre Schuhe passen nicht zusammen. Sie hat nur die zwei gefunden.",
				"'Der Kuchen gestern war noch warm', sagt sie. 'Es war ein Zettel dran: Alles Gute.' Sie legt ihn auf die Theke. Die Handschrift ist vollkommen. 'Den hat das geschrieben? Warum hat es das geschrieben?'",
				"'Gut', sagt sie. 'Dann backe ich heute ihr etwas.' Sie weiß nicht mehr, wie man das Ofenlicht anmacht. Sie erklären es ihr.", "Am Kirchberg steht eine Frau in zwei verschiedenen Schuhen vor Rosas Tür. Sie stellt einen Teller hin. Daneben stehen schon drei." ) ),
		["vertreter"] = new(
			new[]{ "Ich verkaufe Schlösser. Ich erkenne, wenn jemand etwas zusperrt. Sie sperren gerade etwas zu.", "Ich bin acht Wochen hier, weil ich mich nicht nach Hause traue. Ich bin gefeuert. Meine Frau weiß es nicht. So. Das weiß jetzt nur ein einziger Mensch.", "Lassen Sie mich das wenigstens selbst sagen. Ein Anruf. Dann können Sie drücken. Nur vorher der Anruf." },
			new[]{ "Jeden Abend um sieben hat er mit seiner Frau telefoniert. Ich war im Zimmer daneben, mit dem Ohr an der Wand.", "Sie hat gesagt: Komm heim, mir ist egal, was passiert ist. Und er hat gesagt: Bald. Bald! Sie hat ihm die Tür aufgehalten, und er stand da und hat Bald gesagt.", "Ich habe an seiner Stelle zugehört. Ich hätte an seiner Stelle auch nach Hause gehen können. Aber er wollte mir die Adresse nicht geben." },
			new( "Katrin Stamm, seine Frau", "Guten Tag. Mein Mann wohnt im Hotel Krone, Zimmer 14. Er geht seit gestern nicht ans Telefon. Er glaubt, ich weiß nicht, dass er entlassen wurde. Ich weiß das seit acht Wochen. Ich wollte ihn einfach abholen.",
				"'Ich hätte früher fahren sollen', sagt sie. 'Ich wollte ihm Zeit lassen, es selbst zu sagen.' Im Auto vor der Tür liegen seine Hausschuhe auf dem Beifahrersitz.",
				"'Er hat es mir gestern gesagt', flüstert sie. 'Alles. Er hat geweint und gesagt, er will nach Hause.' Sie schüttelt den Kopf. 'Das war der beste Anruf seit Jahren.'",
				"'Dann warte ich im Hotel', sagt sie. 'Er hat sicher nur das Ladegerät vergessen.'", "Vor dem Hotel Krone parkt ein Auto. Innen brennt Licht. Auf dem Beifahrersitz liegen Hausschuhe." ) ),
		["studentin"] = new(
			new[]{ "Warum machen Sie den Laden nicht leiser? Da summt etwas. Was summt da?", "Ich schlafe im Auto. Ich habe seit Tagen mit keinem Menschen geredet außer mit Ihnen. Wenn Sie jetzt auch noch denken, dass ich ... dann ist da ja gar keiner mehr.", "Bitte. Ich hab doch niemandem was getan. Ich hab nur an einer Tür geklopft." },
			new[]{ "Sie hat neun Nächte vor der Tür gesungen, damit die Tante weiß, dass sie da ist. Wir saßen drinnen. Wir haben alle zugehört.", "Keiner von uns durfte aufmachen. Es war abgemacht. Ich habe trotzdem aufgemacht, hinten, ganz leise. Ich wollte sie warnen.", "Sie hat mich umarmt. Sie hat gedacht, ich bin Tante Ruth. Mich hatte noch nie jemand umarmt. Ich wusste nicht, wie man damit wieder aufhört." },
			new( "Tante Ruth", "Guten Abend, mein Kind. Ich bin die Ruth. Ich suche meine Nichte. Pia. Sie hat so schön gesungen vor der Tür. Jetzt ist es so still. Haben Sie sie? Ich würde sie gern hereinlassen.",
				"'Ach', sagt sie freundlich. 'Weggeholt. Und war doch noch ganz sie selbst?' Sie lächelt Sie an, länger, als man lächeln kann. 'Dann ist ja bei uns ein Stuhl frei.'",
				"'Dann war es eine von uns', sagt sie. Zum ersten Mal hört sie auf zu lächeln. 'Die Kleinste. Sie hat so gern gesungen. Sie haben sie einfach abholen lassen wie Müll.'",
				"'Sie lügen ja', sagt sie. 'Das ist schön. Das tut man nur für jemanden, den man mag.' Sie kauft nichts. Sie lässt die Tür offen.", "Bei Tante Ruth stehen sie heute an keinem Fenster. Sie stehen alle neun vor dem Haus und singen." ) ),
		["tourist"] = new(
			new[]{ "Ah geh. Das ist jetzt ein Spaß, gell? Das macht man hier so?", "Gell? Sagen S' bitte, dass das ein Spaß ist. Sie waren doch immer so nett. Alle waren immer so nett.", "Ich hab's schon gemerkt, wissen S'. Dass die nicht nett sind. Ich hab nur so getan. Ich wollt halt nicht allein sein in der Pension. Bittschön." },
			new[]{ "Er hat jedem gewunken. Auch mir. Ich stand im Dunkeln hinter dem Campingplatz, und er hat gewunken und gerufen: Kommen S' her, da ist noch Platz!", "Mir hat noch nie jemand Platz gemacht. Ich habe mich ans Feuer gesetzt. Er hat mir eine Wurst gegeben. Ich habe so getan, als würde ich sie essen.", "Ich wollte, dass er nie heimfährt. Er hat gesagt, er muss zur Mama. Und da war ich so allein, und er war so nah." },
			new( "Frau Huber, seine Mutter", "Grüß Gott. Ich bin die Mama vom Sepp. Er schreibt mir jede Woche eine Karte, dass hier alle so lieb sind. Ich dachte, ich schau mir das einmal an. Wo ist er denn, der Bub?",
				"'Aber er tut doch keinem was', sagt sie. Immer wieder. 'Er tut doch keinem was.' Sie hat eine Dose Plätzchen dabei. Im Juni hatte er sich welche gewünscht.",
				"'Die letzte Karte war so schön', sagt sie. 'Er hat geschrieben: Mama, hier mag mich jeder.' Sie dreht sie um und gibt sie Ihnen. Die Tinte ist noch nicht trocken.",
				"'Ja, der See', sagt sie. 'Da ist er immer am liebsten.' Sie geht ihn suchen. In Halbschuhen, mit einer Dose Plätzchen.", "Auf dem Balkon der Pension sitzt eine alte Frau neben einer Badehose. Sie winkt jedem, der vorbeigeht. Sie hat das von ihm." ) ),
		["paketbotin"] = new(
			new[]{ "Nein. Nee. Ich hab gesehen, was du da machst. Ich seh den ganzen Tag Leute, die an der Tür stehen und was verstecken.", "Ich bin müde, Mann. Ich bin so müde, dass ich gestern im Stehen geweint hab, an einem Briefkasten. Ich hab kein Gesicht mehr für so was.", "Mein Bruder wartet mit dem Essen. Er wartet immer mit dem Essen. Auch wenn's zwei Uhr wird." },
			new[]{ "Sie hat bei mir geklingelt. An einer Tür, hinter der seit Jahren keiner wohnt. Sie hat gesagt: Hallo? Ich stell's Ihnen hin, ja?", "Jeden Tag kam jetzt jemand und hat Hallo gesagt. Ich habe angefangen, Dinge zu bestellen. Irgendwas. Ich wusste nicht einmal, was ein Toaster ist.", "An dem Tag hatte sie nichts für mich. Sie ist vorbeigegangen. Sie ist einfach vorbeigegangen, und ich habe die Tür aufgemacht." },
			new( "Emre, ihr Bruder", "Ist Aylin durch? Meine Schwester, die mit den Paketen. Das Essen steht seit gestern Nacht im Ofen. Ich hab's dreimal warm gemacht. Sie schreibt sonst immer: fünf Minuten.",
				"Er holt sein Telefon heraus und zeigt Ihnen die letzte Nachricht. 'Fünf Minuten.' Er hat sie nicht gelöscht. 'Die sind noch nicht um', sagt er. 'Oder? Die sind noch nicht um.'",
				"'Sie war pünktlich', sagt er. 'Vorgestern. Aylin war nie pünktlich. Sie hat sich hingesetzt und zugesehen, wie ich esse, und gesagt: Das ist schön bei dir.' Er muss sich festhalten.",
				"'Typisch', sagt er. 'Dann mach ich's halt noch mal warm.'", "Am Nordring riecht man es bis hierher, oder man bildet es sich ein. Jemand macht zum fünften Mal dasselbe Essen warm." ) ),
		["wanderer"] = new(
			new[]{ "Du hast Angst. Das ist gut. Wer Angst hat, denkt noch.", "Ich geh seit sechs Jahren, damit ich nirgends ankomme. Hier bin ich stehen geblieben. Weißt du, warum? Du hast Grüß dich zurückgesagt.", "Ich hab eine Tochter. Ich hab ihr nie geschrieben, wo ich bin. Wenn du drückst, dann weiß das keiner mehr. Dann bin ich einfach nur weg." },
			new[]{ "Er ging, und ich ging hinter ihm her. Achthundert Kilometer. Wenn er stehen blieb, blieb ich stehen.", "Einmal hat er zwei Becher Tee gekocht. Einen hat er auf einen Stein gestellt, hinter sich, und ist weitergegangen. Er hat sich nicht umgedreht.", "Er wusste es also. Er wusste, dass da einer ist. Ich habe den Becher noch. Ich habe ihn noch, und ihn habe ich nicht mehr." },
			new( "Hanna, seine Tochter", "Hallo. Ich gehe seit drei Jahren einem Mann hinterher. Jakob Reiter. In jedem Dorf sagen sie: Der war gerade noch da. Ich bin seine Tochter. War er gerade noch da?",
				"'Gestern', sagt sie. 'Gestern.' Sie setzt den Rucksack ab. Er ist sehr schwer. Man sieht ihr an, dass sie ihn jetzt zum ersten Mal spürt.",
				"'Wie lange schon?', fragt sie. Dann zeigt sie Ihnen einen Brief. Den ersten nach sechs Jahren. Er ist drei Tage alt. 'Es tut mir leid, dass ich gegangen bin', steht darin. 'Das hat also das geschrieben', sagt sie. 'Nicht er.'",
				"'Gerade noch da', sagt sie und lacht. 'Ich bin dicht dran.' Sie zieht die Riemen fest und geht weiter, in die falsche Richtung.", "Oben am Kirchberg ist ein Licht. Es wandert. Alle paar Meter bleibt es stehen und ruft." ) ),
		["musiker"] = new(
			new[]{ "Na toll. Das ist also mein Publikum.", "Hör zu. Ich hab dreißig Jahre gespielt, für keinen. Ich dachte immer, irgendwann kommt noch was. Da kommt doch noch was? Das kann doch nicht alles gewesen sein.", "Ich sing dir was. Ich sing dir jetzt was, und dann hörst du's. So was kriegen die nicht hin. Bitte hör zu. Bitte hör mir einmal zu." },
			new[]{ "Er hat vor leeren Stühlen gespielt. Ich saß auf einem. Er hat mich nicht gesehen und trotzdem bis zum Schluss gespielt.", "Ein Lied war für niemanden. Er hat es immer abgebrochen, an derselben Stelle. Ich habe es ihm zu Ende geschrieben und auf den Verstärker gelegt.", "Er hat es gelesen und gesagt: Das ist besser als meins. Und er sah so leer aus. Ich wollte ihn füllen. Ich habe es falsch herum gemacht." },
			new( "Ein Mädchen in Schwarz", "Hi. Spielt Vincent heute? Ich war letzte Woche da. Ich war die Einzige. Ich hab mich nicht getraut zu klatschen, weil man das dann so hört. Ich wollte heute klatschen.",
				"Sie nickt. Dann klatscht sie, mitten im Laden, sehr langsam und sehr lange. Es ist das Lauteste, was Sie hier je gehört haben.",
				"'Aber gestern war es so gut', sagt sie. 'Gestern hat er das eine Lied zu Ende gespielt.' Sie summt es. Sie summen mit, bevor Sie es merken.",
				"'Cool', sagt sie. 'Dann setz ich mich schon mal hin.'", "Vor Keller 7 sitzt ein Mädchen auf den Stufen. Unten spielt niemand. Sie klatscht trotzdem, alle paar Minuten, ganz leise." ) ),
		["braut"] = new(
			new[]{ "Nein. Nein, nicht noch einer. Nicht noch einer, der mich so ansieht.", "Ich habe Ja gesagt, und dann war da niemand mehr. Ich stehe seit Tagen in diesem Kleid und warte, dass einer sagt, es war ein Irrtum.", "Sagen Sie es doch. Sagen Sie, es war ein Irrtum. Und nehmen Sie die Hand da weg. Bitte, bitte, bitte." },
			new[]{ "Ich war der Gast in der letzten Reihe. Keiner kennt den in der letzten Reihe. Jeder glaubt, er gehört zur anderen Seite.", "Als sie hereinkam, haben alle geweint. Ich auch. Zum ersten Mal kam etwas aus mir heraus und nicht nur hinein.", "Ich wollte nicht ihn. Ich wollte wissen, wie es ist, so einen Gang entlangzugehen, auf jemanden zu. Ich bin jeden Abend den Flur entlanggegangen. Am Ende steht ein Schrank." },
			new( "Ein Mann mit weißen Blumen", "Guten Abend. Ich bin zu spät. Ich bin viel zu spät. Man hat mich festgehalten, da unten. Ich wollte Clara heiraten. Man sagt, sie kauft hier Wasser. Ist sie noch ... trägt sie das Kleid noch?",
				"Er legt die Blumen auf die Theke. Sie sind echt, und er blutet an den Fingern, wo die Dornen waren. 'Sie dachte also', sagt er. 'Sie dachte bis zuletzt, ich wäre nicht gekommen.'",
				"'Dann sind wir beide ersetzt worden', sagt er. Er denkt lange darüber nach. 'Ob die zwei sich gemocht haben?' Er hofft es. Man sieht, dass er es wirklich hofft.",
				"'Dann gehe ich zum Tor', sagt er. 'Diesmal bin ich vor ihr da.'", "Am Tor der Nummer 6 steht ein Mann mit weißen Blumen. Er sieht immer wieder auf die Uhr. Er übt einen Satz." ) ),
		["monteur"] = new(
			new[]{ "Na. Was klemmt denn? Ach so. Ich klemm.", "Hör mal, wenn ich weg bin, geht hier keiner mehr an den Mast. Das kann keiner. Ich hab das nie aufgeschrieben, ich Idiot.", "Ich bin kein Redner. Ich steh hier und mir laufen die Tränen runter, das ist mir zuletzt bei der Petra passiert, im Kreißsaal. Reicht dir das nicht?" },
			new[]{ "Er hat uns das Licht gebracht. Er wusste nicht, dass wir da sind. Er hat im Schacht eine Lampe vergessen, und sie hat drei Tage gebrannt.", "Drei Tage Licht, nach all den Jahren. Wir haben uns angesehen. Wir hatten vergessen, dass wir Gesichter hatten, und dann hatten wir keine.", "Als er sie holen wollte, habe ich ihn festgehalten. Ich wollte nur, dass er sie dalässt. Ich habe es ihm nicht erklären können. Ich hatte noch keine Stimme." },
			new( "Petra, seine Frau", "Ich bin die Petra. Der Dirk hat die Brotdose vergessen. Der vergisst die nie. Da ist Mett drauf, das muss gegessen werden. Ist er oben am Mast? Ich ruf die ganze Zeit hoch.",
				"Sie stellt die Brotdose auf die Theke und macht sie auf. Zwei Brote, in Dreiecke geschnitten. 'Der sagt immer, Dreiecke schmecken besser', sagt sie. 'Das ist doch Quatsch. Das ist doch Quatsch, oder?'",
				"'Er hat abends das Licht angelassen', sagt sie. 'In jedem Zimmer. Er saß davor und hat reingeguckt wie ein Kind.' Sie wischt sich übers Gesicht. 'Ich hab gedacht, er wird romantisch.'",
				"'Dann häng ich sie ihm unten an den Mast', sagt sie. 'Der kommt schon runter, wenn er Hunger hat.'", "Unten am Strommast hängt eine Brotdose. Eine Frau steht daneben und sieht nach oben. Dort ist niemand." ) ),
	};
	public static Heart Of( string id ) => All[id];

	// ---- der Finger auf dem Knopf
	/// <summary>Was man sieht, während die Person bittet. Gilt für beide.</summary>
	public static readonly string[] Trembling =
	{
		"Ihr Finger liegt auf dem Knopf. Er ist wärmer, als Plastik sein sollte.", "Das Summen der Röhren hat aufgehört. Oder Sie hören es nicht mehr.", "Zwei Hände auf der Theke, flach, damit Sie sie sehen können. Sie zittern.",
		"Etwas tropft auf den Bon. Die Zahlen verlaufen.", "Sie suchen in dem Gesicht nach einem Fehler. Sie finden nur Angst.",
	};
	/// <summary>Manche weinen nicht. Auch das sagt nichts.</summary>
	public static readonly string[] Dry = { "Keine Träne. Manche Menschen können das auch nicht.", "Das Gesicht ist ganz ruhig geworden. So sieht Schock aus. Oder etwas anderes." };
	/// <summary>Menschen geben irgendwann alles zu, und Skinwalker haben das beobachtet.</summary>
	public static readonly string[] FalseConfession = { "Gut! Dann bin ich es eben! Ist es das, was Sie hören wollen? Dann bin ich so was! Hört es dann auf?", "Vielleicht haben Sie ja recht. Vielleicht merkt man das gar nicht. Ich hab heute in den Spiegel gesehen und gewartet, ob was passiert." };
	public static readonly string[] Released =
	{
		"Sie nehmen die Hand weg. Es dauert eine Weile, bis einer von Ihnen beiden wieder atmet. Der Einkauf bleibt liegen.", "'Danke', hören Sie. Es klingt nicht wie Danke. Es klingt wie etwas, das man zu einem Hund sagt, der nicht gebissen hat.",
		"Niemand sagt etwas. An der Tür dreht sich die Person noch einmal um und sieht Ihre Hand an. Nicht Ihr Gesicht.",
	};
	/// <summary>Skinwalker, die nichts bereuen. Es gibt sie, aber sie sind nicht die Mehrheit.</summary>
	public static readonly string[][] Cold =
	{
		new[]{ "Schade. Es hat gerade angefangen zu passen.", "Ihr Gesicht. Ich habe es mir gemerkt." }, new[]{ "Endlich hören Sie auf zu lächeln. Das war anstrengend, für uns beide." , "Es war kein gutes Leben. Ich hatte mir mehr davon versprochen." },
	};

	// ---- der Nachfrager kommt wieder
	public static readonly string[] Again =
	{
		"'Sie haben gesagt, Sie hätten nichts gesehen.' Die Stimme ist heiser vom Rufen. 'Ich habe jetzt jeden gefragt. Alle sagen: zuletzt bei Ihnen an der Kasse.'",
		"'Ich will nicht schimpfen', hören Sie. 'Ich will nur wissen, ob ich noch den Tisch decken soll. Sagen Sie mir nur das.'", "'Ich war bei der Agentur. Die haben eine Liste. Die haben gesagt, ich soll Sie fragen, wer angerufen hat.'",
	};
	public const string AgainTruth = "Sie sagen es. Dieses Mal sagen Sie es. Es wird ganz still, und dann hören Sie: 'Warum haben Sie mich dann noch suchen lassen?'";
	public const string AgainLie = "Sie sagen es noch einmal. Sie sagen es inzwischen sehr gut. 'Dann suche ich weiter', hören Sie. Draußen ist es dunkel, und Sie halten niemanden auf.";

	// ---- Gnade und was daraus wird
	public const string ConfessAsk = "{0} kauft nichts. 'Ihre Hand lag auf dem Knopf, und Sie haben sie weggenommen. Das hat noch nie jemand getan. Darum sage ich es Ihnen. Sie hatten recht. Ich bin es nicht. Ich esse seit Tagen nicht, ich wollte wissen, ob das geht. Es geht nicht. Heute Nacht wird es jemand sein, und ich will nicht wissen, wer.'";
	public const string ConfessPress = "Eine Hand legt sich auf Ihre und drückt mit. 'So ist es besser', hören Sie. 'Sagen Sie denen, es war ein schönes Leben. Sagen Sie denen, ich habe versucht, es nicht kaputt zu machen.'";
	public const string ConfessGo = "Sie zeigen zum Bahndamm, nach Norden. 'Da sind keine Menschen', sagen Sie. 'Dann bin ich da auch keiner mehr', hören Sie. 'Das ist gut.' Die Gestalt geht, bis man sie nicht mehr sieht, und dreht sich nicht um. Das Haus bleibt dunkel.";
}

/// <summary>Jemand ist am Ende. Es sieht aus wie ein Anzeichen und ist keines.</summary>
/// <param name="Look">Bild der Person: patchy, eyes, teeth, peel.</param>
/// <param name="Where">Die Stelle, an der es auffällt.</param>
/// <param name="Close">Was man aus der Nähe sieht, wenn man sich die Mühe macht.</param>
/// <param name="Story">Was die Person sagt, wenn man nach ihr fragt.</param>
public sealed record Breakdown( string Look, Part Where, string Line, string Note, string Answer, string Close, string[] Story, string Fact );

public static class Breakdowns
{
	public static readonly Breakdown[] All =
	{
		new( "patchy", Part.Hair, "Bitte sehen Sie nicht so auf meinen Kopf. Kassieren Sie einfach.", "Ein Büschel Haare bleibt am Kragen hängen.", "Zum Festkleben. Das war ein Witz. Das sollte ein Witz sein.", "Kreisrunde kahle Stellen. Die Haut darunter ist gesund, nur müde. Das macht kein Monster. Das macht Angst.",
			new[]{ "Morgens liegt es auf dem Kissen. Erst ein bisschen, dann viel.", "Der Arzt sagt: Stress. Ich hab gelacht. Dann hab ich gefragt, ob er auch schon welche hat, die das nicht überleben." }, "Verliert Haare. Der Arzt sagt, es sind die Nerven." ),
		new( "eyes", Part.Eyes, "Ich schlafe nicht. Ich mache nur die Augen zu und wieder auf. Wie spät ist es? Welcher Tag?", "Starrt durch Sie hindurch. Blinzelt seit einer Minute nicht.", "Damit ich wach bleibe. Wenn ich einschlafe, tauscht mich einer aus.", "Die Pupille ist riesig und wird nur langsam kleiner. Tabletten. Jemand hält sich seit Tagen mit Gewalt wach.",
			new[]{ "Vier Nächte. Ich sitz mit dem Rücken zur Wand und zähl die Atemzüge von nebenan.", "Gestern hat mein Spiegelbild gegähnt und ich nicht. Ich weiß, wie das klingt. Ich weiß, wie das für Sie klingt." }, "Hält sich mit Tabletten wach. Hat Angst, im Schlaf ersetzt zu werden." ),
		new( "teeth", Part.Teeth, "Alles gut! Alles gut. Alles gut. Ich lächle, sehen Sie? Man soll lächeln.", "Das Lächeln geht nicht weg. Die Augen machen nicht mit.", "Weil man das kauft. Weil normale Leute so etwas kaufen. Oder? Ist das nicht normal?", "Ganz normale Zähne. Aufgebissene Lippen. Das Lächeln ist ein Krampf, und darunter zittert das Kinn.",
			new[]{ "Die Nachbarn sagen: Die Falschen lächeln nicht richtig. Also übe ich. Jeden Morgen, eine Stunde.", "Jetzt geht es nicht mehr weg. Ich war auf einer Beerdigung, und es ging nicht weg." }, "Übt Lächeln, um nicht verdächtig zu sein. Kann nicht mehr aufhören." ),
		new( "peel", Part.Skin, "Es juckt. Es juckt überall. Haben Sie das auch, dass es nicht mehr passt?", "Kratzt sich am Hals, bis es blutet, und sieht dann nach, was darunter ist.", "Gegen das Jucken. Ich muss nur wissen, ob da noch ich drunter bin.", "Wundgekratzt. Blut, Schorf, ein Fingernagel. Darunter ist Haut, und darunter wieder Haut. Alles eine Person.",
			new[]{ "Ich hab gelesen, bei denen sitzt es lose. Da hab ich angefangen nachzusehen.", "Erst nur am Arm. Ich hab nichts gefunden. Ich hör erst auf, wenn ich etwas finde. Oder wenn mir jemand sagt, dass ich aufhören darf." }, "Kratzt sich blutig, um zu prüfen, ob die Haut echt ist." ),
		new( "base", Part.Hair, "Ich nehm das. Und das. Und ... hab ich das eben schon gesagt? Hab ich das eben schon gesagt?", "Dreht sich dreimal zur Tür um. Da ist niemand.", "Hab ich Ihnen das nicht schon erklärt? Gestern? War gestern?", "Ein Wirbel, graue Ansätze. Es ist alles echt. Nur der Mensch darunter ist nicht ganz da.",
			new[]{ "Ich hab heute meine Mutter gesiezt. Sie hat mich zurückgesiezt.", "Wir haben dann beide so getan, als wäre das lustig. Jetzt schläft sie bei offener Tür und ich auch, und keiner von uns schläft." }, "Traut der eigenen Mutter nicht mehr. Die Mutter traut auch niemandem mehr." ),
	};
	public const string News = "{0} war ein Mensch. Die Nachbarn sagen: seit Tagen kein Schlaf, niemand habe gefragt. Die Agentur spricht von einem verständlichen Irrtum.";
	public const string Deed = "Du erkennst, wie nah das beieinander liegt. {0} hatte Angst und sah aus wie ein Monster. Du hattest Angst und warst eins.";
}
