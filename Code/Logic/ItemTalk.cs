/// <summary>Kommentare zu einzelnen Waren. Menschen, Skinwalker und die Standardantworten ohne Hinweis.</summary>
public static class ItemTalk
{
	/// <summary>Nichts dahinter: kurze Antworten, die nichts verraten.</summary>
	public static readonly string[] Standard = { "Einfach Einkauf.", "Brauch ich halt.", "Steht auf dem Zettel.", "War alle zu Hause.", "Nichts Besonderes.", "Kaufe ich öfter.", "Für die Woche.", "Hm? Ach, nur so." };

	public static readonly Dictionary<string, string[]> Human = new()
	{
		["sushi"] = new[]{ "Der Lachs glänzt heute verdächtig schön.", "Die Stäbchen behalte ich immer. Ich habe bestimmt hundert." },
		["dietcola"] = new[]{ "Ohne Zucker. Mit schlechtem Gewissen.", "Die mit Zucker macht mich hibbelig." },
		["broetchen"] = new[]{ "Von gestern? Egal, wird getoastet.", "Früher haben die zwanzig Pfennig gekostet." },
		["mett"] = new[]{ "Mit Zwiebeln. Viel Zwiebeln.", "Heute noch essen, ich weiß, ich weiß." },
		["osaft"] = new[]{ "Mit Fruchtfleisch, sonst zählt es nicht.", "Vitamin C, der Winter kommt." },
		["zahnpasta"] = new[]{ "Minze. Alles andere ist Betrug.", "Die Tube zu Hause ist flacher als mein Konto." },
		["kaffee"] = new[]{ "Schwarz wie die Straße da draußen.", "Der dritte heute. Wer zählt schon mit." },
		["tabak"] = new[]{ "Ich höre auf. Morgen.", "Selbst gedreht schmeckt nach Geduld." },
		["bier"] = new[]{ "Eins. Vielleicht zwei.", "Feierabend in Flaschen." },
		["katzenfutter"] = new[]{ "Sie isst besser als ich.", "Huhn geht. Fisch wird beleidigt angestarrt." },
		["milch"] = new[]{ "Frisch? Gut. Die letzte hat geklumpt.", "Für den Kaffee. Und die Nerven." },
		["brot"] = new[]{ "Kruste muss krachen.", "Das Ende gehört mir. Immer." },
		["kaese"] = new[]{ "Die Löcher zahle ich hoffentlich nicht mit.", "Je mehr er riecht, desto besser." },
		["eier"] = new[]{ "Einmal schütteln, dann weiß man's.", "Zehn Stück. Neun kommen heil an." },
		["aepfel"] = new[]{ "Einer hat eine Delle. Den esse ich zuerst.", "Knackig. Hört man bis nach drüben." },
		["nudeln"] = new[]{ "Acht Minuten. Ich nehme sieben.", "Hält sich ewig. Wie meine Laune." },
		["tomatensosse"] = new[]{ "Mit Basilikum. Steht zumindest drauf.", "Geht nie wieder aus dem Hemd." },
		["schokolade"] = new[]{ "Überlebt den Heimweg nicht.", "Für schlechte Zeiten. Also für jetzt." },
		["zeitung"] = new[]{ "Erst die Todesanzeigen. Dann das Wetter.", "Papier lügt langsamer als das Fernsehen." },
		["wasser"] = new[]{ "Aus der Leitung kommt's bräunlich.", "Man wird ja vorsichtig." },
		["haarfarbe"] = new[]{ "Drei graue Haare. Ich kenne sie beim Namen.", "Nur der Ansatz. Wirklich." },
		["muetze"] = new[]{ "Meine alte hat der Wind.", "Kratzt ein bisschen. Hält aber warm." },
		["kleber"] = new[]{ "Die Lieblingstasse. Henkel ab.", "Beim letzten Mal klebte ich am Tisch." },
		["lotion"] = new[]{ "Die Heizungsluft, furchtbar.", "Ellbogen wie Schmirgelpapier." },
		["pflaster"] = new[]{ "Brotmesser. Fragen Sie nicht.", "Neue Schuhe, alte Fersen." },
		["sonnenbrille"] = new[]{ "Auf die alte habe ich mich gesetzt.", "Steht mir, oder? Sagen Sie ja." },
		["augentropfen"] = new[]{ "Zu viel Bildschirm.", "Heuschnupfen. Im Winter. Typisch." },
		["deo"] = new[]{ "Für den Bus. Aus Nächstenliebe.", "Arktis. Riecht nach blau." },
		["salz"] = new[]{ "Kostet nichts, fehlt immer.", "Ohne Salz schmeckt alles nach Montag." },
		["kerzen"] = new[]{ "Falls der Strom wieder ausfällt.", "Meine Oma sagte: eine Kerze, dann sieht man, wer im Raum ist." },
		["batterien"] = new[]{ "Die Taschenlampe flackert nur noch.", "Es sind immer die falschen. Immer." },
		["leber"] = new[]{ "Mit Apfel und Zwiebel, wie früher.", "Muss man mögen. Mag ich." },
		["volta"] = new[]{ "Wach. Immer. Das singe ich seit Tagen.", "Schmeckt nach Strom. Wirkt auch so." },
		["koingstrong"] = new[]{ "Koing! Strong! Entschuldigung.", "Danach höre ich Farben." },
		["bepsi"] = new[]{ "Bepsi. Nicht die andere. Bepsi.", "Sprudelt, als hätte sie was zu sagen." },
		["suppe"] = new[]{ "Dose auf, Tag zu.", "Mit Buchstaben. Gestern stand da HILF. Lustig, oder?" },
		["tee"] = new[]{ "Fünf Minuten ziehen, zehn Minuten Ruhe.", "Kamille. Gegen alles, was hilft." },
		["klebeband"] = new[]{ "Hält mein halbes Auto zusammen.", "Damit geht alles. Fast alles." },
	};

	public static readonly Dictionary<string, string[]> Walker = new()
	{
		["sushi"] = new[]{ "Fisch ohne Fisch darin. Klug." }, ["dietcola"] = new[]{ "Sie beißt in der Kehle. In der neuen Kehle." }, ["broetchen"] = new[]{ "Weich. Wie eine Wange." },
		["mett"] = new[]{ "Schon offen. Das spart Zeit.", "Wie hieß es vorher?" }, ["osaft"] = new[]{ "Das Blut von Orangen. Man gewöhnt sich." }, ["zahnpasta"] = new[]{ "Damit bleiben sie drin.", "Es schmeckt sauber, wenn man sie schluckt." },
		["kaffee"] = new[]{ "Menschen trinken es und reden dann schneller." }, ["tabak"] = new[]{ "Man brennt es in sich hinein. Freiwillig." }, ["bier"] = new[]{ "Danach schläft er fest. Der, bei dem ich wohne." },
		["katzenfutter"] = new[]{ "Die Katze ist drin, oder? Es ist ein Bild drauf." }, ["milch"] = new[]{ "Für die Kleinen. Wir haben jetzt Kleine." }, ["brot"] = new[]{ "Innen hohl. Fast." }, ["kaese"] = new[]{ "Die Löcher sind schon da. Praktisch." },
		["eier"] = new[]{ "Da ist noch jemand drin. In manchen." }, ["aepfel"] = new[]{ "Man schält sie und darunter ist es weiß. Bei allen." }, ["nudeln"] = new[]{ "Sie sehen aus wie innen." },
		["tomatensosse"] = new[]{ "Damit es natürlich aussieht. Auf dem Boden." }, ["schokolade"] = new[]{ "Kinder kommen näher, wenn man sie hat." }, ["zeitung"] = new[]{ "Ich suche mein Foto. Mein altes." }, ["wasser"] = new[]{ "Wir trinken es nicht. Wir wohnen darin." },
		["haarfarbe"] = new[]{ "Die alten sind im Abfluss. Es müssen aber dieselben sein.", "Braun fällt nicht auf. Hat man mir gesagt." }, ["muetze"] = new[]{ "Darunter ist nichts. Fassen Sie nicht hin.", "Sie hält alles zusammen." },
		["kleber"] = new[]{ "Drei sind noch locker.", "Für das Lächeln." }, ["lotion"] = new[]{ "Sonst reißt es, wenn ich lache.", "Eine Flasche pro Gesicht." }, ["pflaster"] = new[]{ "Es soll nichts herausschauen.", "Für die Naht." },
		["sonnenbrille"] = new[]{ "Ihr Licht ist sehr laut.", "Dann zucken die Leute nicht." }, ["augentropfen"] = new[]{ "Sie gehen nicht mehr zu.", "Sie trocknen aus, wenn man sie nicht selbst gemacht hat." },
		["deo"] = new[]{ "Man riecht den Vorigen noch.", "Damit Hunde still bleiben." }, ["salz"] = new[]{ "Für jemand anderen. Ich fasse es nicht an." }, ["kerzen"] = new[]{ "Der Rauch überdeckt es.", "Sie riechen nach warmen Zimmern." },
		["batterien"] = new[]{ "Bei ihnen geht das Licht einfach so aus." }, ["leber"] = new[]{ "Meine ist nicht mehr gut.", "Roh. Natürlich roh." }, ["volta"] = new[]{ "Wach. Immer. Wir schlafen nie. Schönes Lied." }, ["koingstrong"] = new[]{ "Das Herz klopft davon. Beide." },
		["bepsi"] = new[]{ "Sie zischt, wenn man sie öffnet. Wie Ihr." }, ["suppe"] = new[]{ "Man kann alles zu Suppe machen. Alles." }, ["tee"] = new[]{ "Heißes Laub. Ihr seid seltsam." }, ["klebeband"] = new[]{ "Damit niemand schreit. Damit nichts schreit. Quietscht." },
	};
}
