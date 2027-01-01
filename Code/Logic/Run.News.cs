/// <summary>Die Nachrichten am Abend.</summary>
public sealed partial class Run
{
	public List<TvLine> BuildNews()
	{
		var l = new List<TvLine>();
		if ( Day == 1 )
		{
			l.Add( new( "news", "SONDERSENDUNG", "Guten Abend. Es ist bestätigt: Etwas trägt die Haut von Menschen. Und es geht darin einkaufen." ) );
			l.Add( new( "news", "GESICHT GLEICH, GEWOHNHEIT NICHT", "Sie kopieren das Gesicht, nicht die Gewohnheiten. Merken Sie sich, was Ihre Stammkunden kaufen." ) );
		}
		{
			var reported = Today.Where( x => x.Outcome == Outcome.Reported ).ToList();
			foreach ( var v in reported.Take( 4 ) )
				l.Add( v.Walker ? new( "alarm", "MELDUNG BESTÄTIGT", $"{v.Person.Name}: Unter der Haut war nichts Menschliches mehr. Die Agentur dankt dem Laden." )
					: new( "news", "TRAGISCHER IRRTUM", v.Breakdown is not null ? string.Format( Breakdowns.News, v.Person.Name ) : $"{v.Person.Name} ({v.Person.Street}) war ein Mensch. {(TrustLevel( v.Person.Id ) >= 2 ? "In der Tasche fand man einen Zettel: 'Für meinen Freund an der Kasse.'" : Town.Of( v.Person.Id ).House)}" ) );
			if ( reported.Count > 4 ) l.Add( new( "news", "VIELE MELDUNGEN", $"{reported.Count} Festnahmen an einem Tag. Vor den Häusern stehen leere Schuhe." ) );
			if ( ColleagueUnmasked ) l.Add( new( "alarm", "LADENHILFE GEFUNDEN", $"Im Stadtpark fand man einen jungen Mann. Auf seiner Brust lag eine Katze ohne Fell und ließ niemanden heran. Er liegt dort seit Tagen. {(takenAfterRefusal ? "Zeugen sahen ihn zuletzt nachts vor einer Glastür. Er habe lange geklopft. Er habe dabei gelächelt." : "Heute Morgen wollte er zur Arbeit.")}" ) );
			if ( stolen > 0 ) l.Add( new( "news_wrong", "KASSE STIMMT NICHT", $"In Ihrer Kasse fehlen {stolen / 100},{stolen % 100:00} Euro. {(colleagueWalker ? "Ihr Kollege hat heute sehr gründlich aufgeräumt." : "Auf dem Boden der Schublade liegt ein Zettel: Es tut mir leid. Sie frisst wieder. L.")}" ) );
			if ( VisitCount > 0 && Day is (3 or 5) ) l.Add( new( "news_wrong", "ZEUGEN GESUCHT", "Mehrere Anwohner melden nachts einen Mann im grünen Kittel. Er winkt. Er soll einem Kassierer ähnlich sehen." ) );
			if ( mercy ) l.Add( new( "news", "EIN FREIWILLIGER", "Ein junger Mann ist heute aus freien Stücken mitgegangen. Er war ein Mensch. Er hat sich bei jedem vorgestellt und gefragt, ob wir hungrig sind." ) );
			var fed = Today.Count( x => x.Walker && x.Outcome == Outcome.Served );
			if ( fed == 1 ) l.Add( new( "city", "ANGRIFF IN DER NACHT", "Eine Familie wurde gefunden. Daneben eine Einkaufstüte. Aus Ihrem Laden." ) );
			if ( fed > 1 ) l.Add( new( "city", $"{fed} ANGRIFFE", $"{fed} Häuser stehen offen. Sie haben gut gegessen. Der Bon lag noch auf dem Tisch." ) );
			foreach ( var s in hints.Distinct().Take( 3 ) ) l.Add( new( "city", "SCHREIE GEMELDET", $"Anwohner hörten Schreie. Straße: {s}. Am Morgen grüßte dort jeder ganz normal." ) );
			foreach ( var id in reported.Select( x => x.Person.Id ).Concat( StillSearching ).Distinct().Take( 2 ) ) l.Add( new( "missing_" + id, "SUCHMELDUNG", $"{Hearts.Of( id ).Kin.Name} sucht {People.Get( id ).NameObj}. Zuletzt gesehen: an einer Kasse. Hinweise bitte an jede Dienststelle, die noch besetzt ist." ) );
			if ( lostKin.Length > 0 ) { l.Add( new( "missing_" + lostKin, "SUCHE EINGESTELLT", $"{Hearts.Of( lostKin ).Kin.Name} wird nun selbst vermisst. Man fand nur die Zettel. Sie lagen in einer Reihe, bis vor Ihre Tür." ) ); StillSearching.Remove( lostKin ); lostKin = ""; Nerve( -1 ); }
			if ( PriceLevel == 2 ) l.Add( new( "city", "TEURER LADEN", "Anwohner beschweren sich über Wucher. Ein Kassierer habe beim Kassieren gelächelt. Das Lächeln, heißt es, sei nicht echt gewesen." ) );
			var empty = Gone.Count; if ( empty >= 3 ) l.Add( new( "city", $"{empty} DUNKLE HÄUSER", empty < 6 ? "Der Bürgermeister bittet, nachts ein Licht brennen zu lassen. Damit es nach mehr aussieht." : "Der Bürgermeister bittet nicht mehr. Der Bürgermeister geht nicht ans Telefon." ) );
			l.Add( new( Threat >= 70 ? "news_true" : Threat >= 40 ? "news_wrong" : "news", "SCHUTZAGENTUR", Threat switch
			{
				< 25 => $"Auslastung {Threat:0} %. Die Lage ist unter Kontrolle.",
				< 50 => $"Auslastung {Threat:0} %. Die Teams arbeiten in Doppelschichten.",
				< 75 => $"Auslastung {Threat:0} %. Notrufe werden nicht mehr sofort beantwortet.",
				_ => $"Auslastung {Threat:0} %. Bei 100 % kommt niemand mehr. Zu niemandem.",
			} ) );
		}
		if ( Day == 6 ) l.Add( new( "news", "DURCHHALTEN", "Morgen trifft die Armee ein. Es ist nur noch ein Tag. Alles wird wieder, wie es war." ) );
		if ( Day == Agent.SecondDay ) l.Add( new( "news_true", "ES IST KEINE KRANKHEIT", "Die Regierung bestätigt alles. Prüfen Sie Ihre Angehörigen. Wenn Sie sicher sind, tun Sie es schnell. Wenn Sie nicht sicher sind ... Es tut uns leid. Hier steht nichts weiter." ) );
		if ( Day == 8 ) l.Add( new( "news_wrong", "LETZTE SENDUNG", "Ich lese Ihnen heute keine Zahlen vor. Mein Mann sitzt neben der Kamera. Er lächelt. Er hat früher nie gelächelt." ) );
		if ( Day == 9 ) l.Add( new( "static0", "KEIN SPRECHER", "Das Studio ist beleuchtet. Der Stuhl ist leer. Jemand hat einen Zettel auf den Tisch gelegt: BIN EINKAUFEN." ) );
		if ( Day >= LastDay ) { l.Add( new( "city", "DER ZUG", "Morgen früh, sechs Uhr zehn, Gleis eins. Es ist genug Platz." ) ); return l; }
		var sign = Catalog.Info( Plan.NewSign );
		l.Add( new( "news", "NEUES ANZEICHEN: " + sign.Title.ToUpperInvariant(), sign.News ) );
		l.Add( new( "news", "HINWEIS DER BEHÖRDE", Plan.PanicText ) );
		l.Add( new( "ad_" + Plan.AdProduct, "WERBUNG", Plan.AdText ) );
		return l;
	}
}
