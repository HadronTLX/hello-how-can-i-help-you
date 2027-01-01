/// <summary>Was zwischen zwei Kunden dazwischenkommt.</summary>
public sealed partial class Run
{
	readonly List<int> troubles = new(); readonly HashSet<string> hadTrouble = new();

	/// <summary>Kommt nach diesem Kunden etwas dazwischen?</summary>
	public Trouble NextTrouble( int customersDone )
	{
		if ( NextSearch( customersDone ) is { } search ) return search; if ( NextConfession( customersDone ) is { } confession ) return confession;
		if ( PleaDue && customersDone >= Today.Count ) { hadTrouble.Add( "bitte" ); return new( "bitte", "Larry", $"textures/people/larry_base.png", Colleague.Plea, "Den Knopf drücken", "Nein sagen und bei ihm bleiben", 0 ); }
		if ( asking && ColleagueInside && customersDone < Today.Count )
		{
			asking = false; lastAsk = Day;
			return colleagueWalker ? new( "frage_falsch", "Larry", $"textures/people/larry_{ColleagueLook}.png", Colleague.AskWalker, "'Woher weißt du, dass er Hunger hatte?'", "Nicken", 0 )
				: new( "frage", "Larry", $"textures/people/larry_{ColleagueLook}.png", Colleague.AskHuman, "'Ja. Ich hab's gesehen.'", "'Nein. Ich hab nichts gesehen.'", 0 );
		}
		if ( !troubles.Remove( customersDone ) ) return null;
		var l = new List<string> { "amt", "strom", "falschgeld", "kuehlung" };
		if ( ColleagueInside && !CatDead && !CatHere ) l.Add( "gisela" ); if ( Day >= 3 ) { l.Add( "ueberfall" ); l.Add( "abgabe" ); } if ( !Gone.Contains( "monteur" ) ) l.Add( "rohr" ); if ( Loose > 0 ) l.Add( "anton" );
		l.RemoveAll( x => hadTrouble.Contains( x ) ); if ( l.Count == 0 ) return null;
		var id = Day >= 3 && l.Contains( "gisela" ) ? "gisela" : Pick( l ); hadTrouble.Add( id ); int c;
		switch ( id )
		{
			case "amt": c = Loss( .28f, 900 + Day * 200 ); return new( id, "Herr Vogel, Ordnungsamt", "textures/people/vogel_base.png", $"Guten Tag. Ihre Fluchtwege sind zu schmal, Ihre Auslage zu breit, und das Ende der Welt ist nicht angemeldet. Das macht {Euro( c )}.", $"Zahlen ({Euro( c )})", "Widersprechen", c );
			case "strom": c = Loss( .22f, 800 + Day * 180 ); return new( id, "Brief der Stadtwerke", "textures/people/vogel_base.png", $"Wegen der vielen dunklen Häuser verteilen wir die Kosten auf die hellen. Nachzahlung: {Euro( c )}. Sonst drehen wir ab.", $"Zahlen ({Euro( c )})", "Nicht zahlen (morgen -4 Energie)", c );
			case "falschgeld": c = Loss( .25f, 700 + Day * 200 ); return new( id, "Die Kasse", "textures/world/money.png", $"Zwischen den Scheinen liegen nasse Blätter. Sie waren heute Morgen noch Geld. Es fehlen {Euro( c )}.", $"Abschreiben ({Euro( c )})", "Alles nachzählen (-3 Energie)", c );
			case "kuehlung": c = Loss( .24f, 800 + Day * 180 ); return new( id, "Das Kühlregal", "textures/products/mett.png", $"Die Kühlung ist ausgefallen. Alles ist warm. Das Fleisch hat sich bewegt. Neue Ware kostet {Euro( c )}.", $"Alles wegwerfen ({Euro( c )})", "Trotzdem verkaufen (Nerven -2)", c );
			case "gisela": c = Loss( .3f, 900 + Day * 200 ); return new( id, "Larry", $"textures/people/larry_{ColleagueLook}.png", $"Du ... ich brauch Geld. Gisela frisst nicht mehr, der Tierarzt will {Euro( c )}. Ich weiß, wie das klingt. Ich hab sonst keinen, den ich fragen kann.", $"Geben ({Euro( c )})", "Nein sagen", c );
			case "ueberfall": c = Loss( .45f, 1200 ); return new( id, "Ein Mann mit Strumpfmaske", "textures/people/agent_shades.png", "Kasse auf. Bitte. Ich hab sowas noch nie gemacht. Ich hab zwei Töchter und keine Tür mehr.", $"Kasse öffnen ({Euro( c )})", Bullets > 0 ? "Pistole zeigen (Nerven -2)" : "Sich weigern (Nerven -3)", c );
			case "abgabe": c = Loss( .25f, 1000 + Day * 150 ); return new( id, "Der Mann im Anzug", "textures/people/agent_base.png", $"Sonderabgabe. Die Särge sind teurer geworden. {Euro( c )}. Sie können natürlich ablehnen. Wir merken uns das.", $"Zahlen ({Euro( c )})", "Ablehnen (Schutz heute +40 %)", c );
			case "rohr": c = Loss( .24f, 800 + Day * 150 ); return new( id, "Dirk Basler, Monteur", "textures/people/monteur_base.png", $"Tach. Oben bei Ihnen läuft Wasser durch die Decke. Im Rohr steckt was. Haare, glaube ich. Viele. Mach ich Ihnen für {Euro( c )}.", $"Machen lassen ({Euro( c )})", "Selbst hineingreifen (-4 Energie, Nerven -1)", c );
			default: c = Math.Min( Money, 500 ); return new( id, "Anton von der Straße", "textures/people/anton_base.png", $"Ich steh nachts an meiner Tonne und sehe, wer schläft und wer nur so tut. Haben Sie {Euro( c )}? Ich frag nicht gern.", $"Geben ({Euro( c )})", "Wegschicken", c );
		}
	}

	/// <summary>Entscheidung treffen. Gibt zurück, was daraus wird.</summary>
	public string Settle( Trouble t, bool first )
	{
		if ( t.Id.StartsWith( "suche:" ) ) return SettleSearch( t.Id[6..], first ); if ( t.Id.StartsWith( "gestaendnis:" ) ) return SettleConfession( t.Id[12..], first );
		switch ( t.Id )
		{
			case "bitte":
				if ( first ) { ColleagueHere = ColleagueInside = false; CalledForLarry = true; mercy = DreamTonight = true; Deed( Mirror.Called, 3 ); Nerve( -3 ); return Colleague.PleaCalled; }
				LarryStays = stayed = true; Nerve( -1 ); deeds.Add( Mirror.Stayed ); return Colleague.PleaStay;
			case "frage":
				if ( first ) { Deed( Mirror.Confessed, 1 ); Nerve( -1 ); return Colleague.AnswerSeen; }
				if ( knewIt ) Deed( Mirror.Lied, 1 ); else deeds.Add( Mirror.Blind ); return Colleague.AnswerBlind;
			case "frage_falsch": return first ? Colleague.AnswerWalkerAsk : Colleague.AnswerWalkerNod;
		}
		if ( first && t.Id != "anton" ) Pay( t.Cost );
		switch ( t.Id )
		{
			case "amt": if ( first ) return "Er stempelt drei Formulare. Eines davon ist leer. Er stempelt es besonders gründlich."; if ( Chance( .4 ) ) return "Er sieht Sie lange an. 'Sie sind der Erste, der sich noch wehrt.' Dann geht er, ohne Bescheid."; Pay( t.Cost * 3 / 2 ); return $"Widerspruchsgebühr. Es kostet jetzt {Euro( t.Cost * 3 / 2 )}.";
			case "strom": if ( first ) return "Das Licht bleibt an. Vorerst. Bei Ihnen."; tired = 4; return "Um Mitternacht geht oben die Heizung aus. Sie werden schlecht schlafen.";
			case "falschgeld": if ( first ) return "Sie kehren das Laub zusammen. Es ist noch warm."; Energy = Math.Max( 0, Energy - 3 ); var half = t.Cost / 20 * 10; Pay( half ); return $"Sie zählen jeden Schein zweimal. Am Ende fehlen nur {Euro( half )}. Manche Blätter hatten Adern.";
			case "kuehlung": if ( first ) return "In der Tonne raschelt es noch eine Weile."; Nerve( -2 ); return "Niemand beschwert sich. Das ist das Schlimme.";
			case "gisela":
				vetDay = Day; vetPaid = first; if ( !first && !colleagueWalker ) Deed( Mirror.NoVet, 1 );
				if ( first ) { Nerve( 1 ); return colleagueWalker ? "'Danke', sagt er. Er steckt die Scheine nicht ein. Er steckt sie in den Mund." : "Er umarmt Sie. Er riecht nach Kakao und Katze. 'Das vergess ich dir nie.'"; }
				larryGrudge = true; return "'Schon gut', sagt er. Er sieht dabei die Kasse an, nicht Sie.";
			case "ueberfall": if ( first ) return "Er zählt nicht nach. An der Tür sagt er: 'Entschuldigung.' Und dann, leiser: 'Schönen Abend noch.'"; Nerve( Bullets > 0 ? -2 : -3 ); return Bullets > 0 ? "Er sieht die Pistole und fängt an zu weinen. Dann ist er weg. Sie haben auf einen Menschen gezielt und hätten es getan." : "Er steht da mit einem Küchenmesser. Sie sehen sich lange an. Dann geht er. Ihre Hände hören nicht auf zu zittern.";
			case "abgabe": if ( first ) return "Er zählt nicht nach. 'Sie sind ein guter Mensch', sagt er. 'Das sagen wir jedem.'"; agencyAngry = true; return "Er nickt. Draußen notiert er etwas. Es dauert länger als Ihr Name.";
			case "rohr": if ( first ) return "Er zieht einen Zopf aus dem Rohr. Er ist geflochten. 'Kommt vor', sagt Dirk. Es kommt nicht vor."; Energy = Math.Max( 0, Energy - 4 ); Nerve( -1 ); return "Sie greifen hinein. Etwas greift zurück. Dann läuft das Wasser wieder ab.";
			default:
				if ( !first ) return "Er nickt. 'Hätte ich auch so gemacht', sagt er. 'Früher.'";
				Money -= t.Cost; var w = Pick( People.All.Where( x => IsReplaced( x.Id ) ).ToList() ); Rumors.Add( (Day, "Anton", $"{w.Name} schläft nicht mehr. Steht die ganze Nacht am Fenster.") ); return $"'{w.Name}', sagt er. 'Schläft nicht mehr. Steht die ganze Nacht am Fenster und übt Winken.'";
		}
	}
}
