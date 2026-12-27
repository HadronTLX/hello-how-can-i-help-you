/// <summary>
/// Nähe zu Stammkunden. Wächst mit jedem Besuch als Mensch, schneller mit Gesprächen.
/// Ein Skinwalker kennt diese Nähe nicht: Er grüßt wie am ersten Tag.
/// </summary>
public static class Trust
{
	public static readonly int[] Steps = { 2, 4, 6 };
	public static readonly string[] Names = { "flüchtig", "bekannt", "vertraut", "befreundet" };
	public static int Level( int points ) => Steps.Count( x => points >= x );

	/// <param name="Known">Begrüßungen ab "vertraut".</param>
	/// <param name="Friend">Begrüßungen ab "befreundet".</param>
	/// <param name="Secret">Vertrauliches Gespräch, einmalig.</param>
	/// <param name="Gift">Geschenk, einmalig, gibt Energie.</param>
	public sealed record Bond( string[] Known, string[] Friend, string[] Secret, string SecretFact, string Gift );

	public static readonly Dictionary<string, Bond> All = new()
	{
		["krause"] = new( new[]{ "'n Abend, Nachbar. Sie sind auch so ein Nachtmensch, was?", "Ah, Sie. Gut. Der einzige, der abends noch zurückgrüßt." }, new[]{ "Na, mein Freund. Haben Sie gut abgeschlossen gestern?" },
			new[]{ "Ich sage Ihnen was, das weiß keiner. Gerda ist nicht weggegangen.", "Sie kam eines Morgens zurück und hat den Kaffee mit Zucker getrunken. Gerda hasste Zucker.", "Ich bin aus dem eigenen Haus ausgezogen. Und keiner hat gefragt." }, "Gerda wurde ersetzt. Er ist vor ihr geflohen.", "Herr Krause schiebt Ihnen seine Thermoskanne hin. 'Selbst gekocht. Für die Nacht.'" ),
		["lena"] = new( new[]{ "Hey, du! Wir sind doch jetzt beim Du, oder?", "Hi! Ich hab dich heute in den Fuchs reingezeichnet. Als Dachs." }, new[]{ "Da ist ja mein Lieblingsmensch hinter Glas. So wie immer, du weißt schon." },
			new[]{ "Darf ich dich was fragen? Schaust du auch manchmal zu lange in den Spiegel?", "Seit das alles läuft, zeichne ich jeden Abend mein Gesicht. Aus dem Kopf. Und vergleiche.", "Falls ich mal komme und nicht über den Fuchs reden will: Dann war ich's nicht." }, "Vergleicht jeden Abend ihr Gesicht. Würde immer über den Fuchs reden.", "Lena legt eine Zeichnung auf die Theke: Sie als Dachs, mit Kittel. Und einen Kaffee." ),
		["timo"] = new( new[]{ "Moin Chef! Läuft?", "Moin! Hab den Jungs vom Bau erzählt, dass du der einzige Vernünftige bist." }, new[]{ "Moin Bruder. Ohne dich würd ich verhungern, ehrlich." },
			new[]{ "Du, das Date. Sie hat ja gesagt. Also zu mir. Zum Zusammensein.", "Sie heißt Merle. Ich bau ihr ein Regal. Ich kann eigentlich gar keine Regale.", "Wenn mir was passiert, sag ihr, die Schrauben sind im Handschuhfach." }, "Freundin heißt Merle. Er baut ihr ein Regal.", "Timo stellt Ihnen ein belegtes Brötchen hin. 'Von meiner Mutter. Du siehst aus, als bräuchtest du's.'" ),
		["albers"] = new( new[]{ "Da ist ja mein Schätzchen. Konrad lässt grüßen.", "Sie sehen heute besser aus. Haben Sie geschlafen? Ein bisschen?" }, new[]{ "Mein Junge, ich sag jetzt einfach mein Junge. In meinem Alter darf man das." },
			new[]{ "Wir hatten einen Sohn. Er wäre jetzt so alt wie Sie.", "Er kam letzte Woche an die Tür. Nach einunddreißig Jahren. Er sah genau so aus wie auf dem Foto.", "Ich habe nicht aufgemacht, Schätzchen. Es war das Schwerste, was ich je getan habe." }, "Ihr toter Sohn stand vor der Tür. Sie hat nicht aufgemacht.", "Frau Albers packt eine Dose Kekse aus. 'Mit Butter. Nicht diskutieren.'" ),
		["sandner"] = new( new[]{ "Guten Abend. Sie dürfen Mira sagen. Aber nicht vor Patienten.", "Abend. Zeigen Sie mal. ... Ja. Alles noch Ihre." }, new[]{ "Hallo, mein Lieblingsgebiss. Das ist ein Kompliment." },
			new[]{ "Ich habe angefangen, sie zu behandeln. Die anderen.", "Einer kam mit losen Zähnen und hat geweint. Echte Tränen. Ich habe sie ihm festgeklebt.", "Ich weiß nicht, ob das falsch war. Er hat sich bedankt. Das tun die Menschen nie." }, "Hat heimlich einen Skinwalker behandelt. Vorname Mira.", "Dr. Sandner legt eine Zahnbürste hin und, nach kurzem Zögern, eine Tafel Schokolade." ),
		["jonas"] = new( new[]{ "Hi! Die Kinder haben gefragt, ob du noch wach bist. Du bist jetzt offiziell 'der nette Mann'.", "Hallo. Fünf Minuten Ruhe. Darf ich kurz hier stehen?" }, new[]{ "Hey. Bei uns hängt ein Bild von dir am Kühlschrank. Du hast sehr lange Arme." },
			new[]{ "Kann ich dir was anvertrauen? Ich hab ein Zeichen mit Mia und Ben.", "Dreimal klopfen, dann der Name vom Teddy. Wenn ich das nicht weiß, sollen sie nicht aufmachen. Auch nicht, wenn ich weine.", "Welcher Vater bringt seinen Kindern sowas bei?" }, "Geheimzeichen mit den Kindern: dreimal klopfen, Name vom Teddy.", "Jonas gibt Ihnen eine Zeichnung mit sehr langen Armen und einen warmen Becher Nudeln." ),
		["demir"] = new( new[]{ "Mein Freund! Für Sie fahre ich immer umsonst. Fast umsonst.", "Da ist er ja! Der Philosoph an der Kasse!" }, new[]{ "Bruder! Meine Frau sagt, Sie müssen essen kommen. Sie diskutiert nicht." },
			new[]{ "Ich zeige Ihnen etwas. Unter dem Sitz liegt eine Tasche. Geld, Pässe, drei.", "Für meine Frau, für meine Tochter, und einer ist noch leer. Ich dachte, falls Sie mal jemanden brauchen, der fährt.", "Sagen Sie nichts. Sagen Sie einfach irgendwann: Nordring." }, "Hat einen Fluchtplan und einen Platz für Sie. Codewort: Nordring.", "Herr Demir stellt ein Glas Tee auf die Theke. Ein richtiges Glas. 'Bringen Sie es zurück, wenn alles vorbei ist.'" ),
		["nadja"] = new( new[]{ "Hey, du. Lebst du noch? Berufsfrage.", "Abend. Bei dir ist es wenigstens hell." }, new[]{ "Hallo, mein letzter normaler Mensch heute. Sag was Normales." },
			new[]{ "Ich zähle bei jedem den Puls. Auch privat. Beim Umarmen, beim Händeschütteln.", "Meine Schwester hatte am Sonntag keinen. Sie hat Kuchen mitgebracht.", "Gib mal deine Hand. ... Danke. Du glaubst nicht, wie gut das tut." }, "Prüft bei jedem den Puls. Ihre Schwester hat keinen mehr.", "Nadja schiebt Ihnen einen Müsliriegel und eine Vitamintablette zu. 'Ärztliche Anordnung. Fast.'" ),
	};

	/// <summary>Für alle, die nur ab und zu kommen.</summary>
	public static readonly string[] Sporadic = { "Ach, Sie erkennen mich wieder? Das ist nett. Ich Sie auch.", "Hallo wieder. Langsam wird das hier meine Stammtheke." };
}
