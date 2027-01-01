/// <summary>Ein Blick durch das Fernglas. Target: Personen-Id des Hauses, "strasse", "laterne" oder "er".</summary>
/// <param name="Figure">Bild der Figur, die dort steht, leer = niemand.</param>
/// <param name="Text">Was man sieht.</param>
/// <param name="Thought">Was man dabei denkt.</param>
public sealed record Sight( string Target, string Figure, string Text, string Thought );
/// <summary>Ein Bild einer Szene, die über den ganzen Schirm läuft. Bild: textures/scenes/{Image}.png</summary>
public sealed record Slide( string Image, string Text, string Sound = "" );
/// <summary>Was die Kamera über der Tür nachts aufgenommen hat.</summary>
public sealed record Clip( string Time, string Image, int Act, string Text );

/// <summary>Folgen, die man sieht: Fernglas, Kamera, Spiegel, und Er, der zurücksieht.</summary>
public sealed partial class Run
{
	/// <summary>Was das Fernglas heute Abend zeigt, der Reihe nach.</summary>
	public List<Sight> Sights()
	{
		var l = new List<Sight>(); var t = Today.Where( x => x.Outcome == Outcome.Reported ).ToList();
		foreach ( var v in t.Where( x => !x.Walker ).Take( 2 ) ) l.Add( new( v.Person.Id, $"textures/people/kin_{v.Person.Id}_base.png", $"{Town.Of( v.Person.Id ).Address}. {Town.Of( v.Person.Id ).House}", Pick( Thoughts.Innocent ) ) );
		foreach ( var id in StillSearching.TakeLast( 2 ) ) if ( l.All( x => x.Target != id ) ) l.Add( new( id, $"textures/people/kin_{id}_cry.png", Hearts.Of( id ).Kin.Sight, Pick( Thoughts.Searching ) ) );
		if ( t.FirstOrDefault( x => x.Walker ) is { } w ) l.Add( new( w.Person.Id, "textures/people/agent_shades.png", $"{Town.Of( w.Person.Id ).Address}. Zwei Männer tragen Säcke aus dem Haus. Einer trägt ein gerahmtes Foto und sieht es zu lange an.", Pick( Thoughts.Right ) ) );
		if ( Today.Count( x => x.Walker && x.Outcome == Outcome.Served ) is > 0 and var fed ) l.Add( new( "strasse", "", fed == 1 ? "Auf der Straße liegt eine Einkaufstüte. Ihre. Daneben ein einzelner Schuh." : $"Auf der Straße liegen {fed} Einkaufstüten. Alle von Ihnen. Jemand hat sie ordentlich nebeneinandergestellt.", Pick( Thoughts.Fed ) ) );
		if ( SparedToday.Length > 0 && !Gone.Contains( SparedToday ) ) l.Add( new( SparedToday, People.Get( SparedToday ).Image( "cry" ), $"{People.Get( SparedToday ).Name} sitzt vor der eigenen Haustür und geht nicht hinein. Die Hände liegen im Schoß, als gehörten sie jemand anderem.", Pick( Thoughts.Spared ) ) );
		if ( Today.FirstOrDefault( x => x.Poor ) is { } poor && !Gone.Contains( poor.Person.Id ) ) l.Add( new( "laterne", poor.Person.Image( "base" ), $"{poor.Person.Name} steht an den Mülltonnen hinter Ihrem Laden. Sieht sich um. Greift hinein.", Pick( Thoughts.Poor ) ) );
		if ( l.Count == 0 ) l.Add( new( "strasse", "", Gone.Count == 0 ? "Vier Straßen, zwanzig Häuser. In fast jedem brennt noch Licht." : $"Vier Straßen. {Gone.Count} dunkle Häuser. Heute ist keines dazugekommen.", Pick( Thoughts.Calm ) ) );
		if ( l.Count > 5 ) l = l.Take( 5 ).ToList(); if ( Day >= 2 ) l.Add( new( "er", "", "Und dort, unter der Laterne, steht jemand. Er geht nirgendwohin. Er hat auch ein Gesicht. Er hält es in Ihre Richtung.", Pick( Thoughts.Him ) ) );
		return l;
	}

	// ---- Er sieht zurück
	/// <summary>An welchem Tag man ihn entdeckt hat.</summary>
	public int SpottedDay { get; private set; } = -9;
	public bool SpottedToday => SpottedDay == Day;
	/// <summary>Man hat ihn in der Stadt entdeckt. Er kommt dann nicht mehr überraschend, aber er weiß jetzt, wo man schläft.</summary>
	public string Spot() { if ( SpottedToday ) return ""; SpottedDay = Day; Nerve( -1 ); return Pick( Thoughts.Spotted ); }
	/// <summary>Er stand im Schlafzimmer.</summary>
	public string SeenInBedroom() { Nerve( -1 ); return Pick( Thoughts.Bedroom ); }

	// ---- Kamera
	/// <summary>Die Aufnahmen der letzten Nacht. Auffällig ist jeder, der nachts draußen ist. Das beweist nichts.</summary>
	public List<Clip> Footage()
	{
		var l = new List<Clip>(); var r = new Random( Day * 977 + Innocents * 31 + 5 ); T P<T>( IReadOnlyList<T> x ) => x[r.Next( x.Count )]; var alive = People.All.Where( x => !Gone.Contains( x.Id ) ).ToList(); string At( int h ) => $"0{h}:{r.Next( 10, 60 ):00}";
		var bad = alive.Where( x => IsReplaced( x.Id ) ).ToList(); var good = alive.Where( x => !IsReplaced( x.Id ) ).ToList();
		if ( good.Count > 0 ) { var p = P( good ); l.Add( new( At( 1 ), p.Image( "base" ), 0, $"{p.Name} geht vorbei. Bleibt stehen. Geht zurück. Geht wieder vorbei. Wer kann denn noch schlafen." ) ); }
		if ( StillSearching.Count > 0 ) { var id = StillSearching[^1]; l.Add( new( At( 2 ), $"textures/people/kin_{id}_cry.png", 1, $"{Hearts.Of( id ).Kin.Name}. Klebt einen Zettel an Ihre Scheibe. Sie haben ihn heute früh abgerissen." ) ); }
		if ( bad.Count > 0 && r.NextDouble() < .75 ) { var p = P( bad ); l.Add( new( At( 3 ), p.Image( "base" ), 2, $"{p.Name}. Steht vor der Tür. Elf Minuten. Bewegt nur die Lippen, als würde ein Gespräch geübt." ) ); }
		else if ( good.Count > 0 ) { var p = P( good ); l.Add( new( At( 3 ), p.Image( "base" ), 2, $"{p.Name}. Steht vor der Tür. Hebt die Hand zum Klopfen, lässt sie wieder sinken. Dreimal." ) ); }
		l.Add( VisitCount > 0 ? new( "03:17", "er", 3, "Er. Er winkt nicht Ihnen. Er winkt der Kamera. Dann zeigt er nach oben, auf Ihr Fenster, und legt den Finger an die Lippen." ) : new( "03:17", "", 4, "Nichts. Nur die Laterne. Dann ist das Bild vier Sekunden lang schwarz, als hätte jemand die Hand darübergelegt." ) );
		return l;
	}

	// ---- Szenen im Spiegel
	readonly HashSet<string> scenes = new(); bool sceneToday;
	/// <summary>Löst der Blick in den Spiegel heute eine Szene aus? Höchstens eine am Abend.</summary>
	public List<Slide> MirrorScene()
	{
		if ( sceneToday ) return null; var guiltless = Today.FirstOrDefault( x => !x.Walker && x.Outcome == Outcome.Reported ); string name;
		if ( guiltless is not null && Once( "taken" + Innocents / 2 ) ) { name = guiltless.Person.Name; return new() { new( "me_cry", "Du erkennst dich nicht. Du erkennst jemanden, der weint, und du wartest darauf, dass er sagt, warum.", "heart" ), new( "button", $"Der Knopf war ganz leicht. Das hättest du nicht gedacht. Du dachtest, er müsste schwerer gehen.", "lock" ), new( "taken", $"{name} hat sich am Türrahmen festgehalten. Mit vier Fingern. Du hast sie gezählt. Du hast gezählt, statt etwas zu sagen.", "boots" ), new( "me_cry", $"Sag den Namen. Sag ihn laut. '{name}.' Noch einmal. Wenn du ihn nicht mehr sagst, sagt ihn keiner.", "" ) }; }
		if ( HairLoss && Once( "hair" ) ) return new() { new( "me_hair", "Du erkennst dich. Nur an den Rändern nicht mehr ganz.", "" ), new( "hair", "Es kommt einfach mit. Du ziehst gar nicht. Ein ganzes Büschel, und dann noch eins. Es tut nicht weh. Das ist das Unheimliche daran, dass nichts mehr wehtut.", "paper" ), new( "me_hair", "Der Arzt im Fernsehen sagt: Stress. Der Zettel in deiner Schublade sagt: Haare. Mindestens eines stimmt bei ihnen nicht. Du legst den Zettel wieder hin.", "heart" ) };
		if ( SpottedDay == Day && Once( "him" ) ) return new() { new( "me_him", "Du erkennst dich. Und hinter dir erkennst du jemanden, der dasselbe tut.", "breath" ), new( "me_him", "Du drehst dich nicht um. Er auch nicht. Ihr steht beide da und hofft, dass der andere zuerst wegsieht.", "heart" ), new( "me_gone", "Als du wieder hinsiehst, ist nur noch einer da. Du bist dir nicht sicher, welcher.", "static" ) };
		if ( Today.Any( x => x.Walker && x.Outcome == Outcome.Served && x.FlawFound ) && Once( "gone" ) ) return new() { new( "me_gone", "Du erkennst den, der es wusste. Du hast die Zähne gesehen und 'Schönen Abend noch' gesagt.", "heart" ), new( "button", "Der Knopf war da. Dein Finger war da. Dazwischen war ungefähr so viel Platz wie ein Mensch.", "" ), new( "me_gone", "Morgen steht eine Familie in der Zeitung. Du wirst sie nicht lesen. Du weißt ja, was drinsteht.", "static" ) };
		if ( guiltToday > 0 ) return null;
		if ( Day >= 2 && Once( "call" ) ) return new() { new( "call", "Zweihundertmal am Tag. 'Hallo, wie kann ich Ihnen helfen?' Vierzig Plätze, vierzig Stimmen, ein Satz. Du warst gut. Du warst der Beste. Du hast nie aufgelegt.", "murmur" ), new( "wait", "Leitung zwei. Er hat nicht gesagt, was er will. Er hat nur geatmet. Nach elf Minuten hat er gefragt: 'Sind Sie noch dran?'", "breath" ), new( "wait", "Du warst noch dran. Dann hat der Schichtleiter auf die Uhr gezeigt, und du hast ihn weitergeleitet. Dorthin, wo niemand abnimmt. Das war Vorschrift.", "lock" ), new( "call", "Am nächsten Tag war Leitung zwei frei. Sie ist immer noch frei. Keiner hat gefragt. Du auch nicht.", "" ) };
		if ( Day >= 4 && Once( "mother" ) ) return new() { new( "mother", "Sonntags. Der Film. Sie hat jedes Mal an derselben Stelle geweint, und du hast jedes Mal so getan, als würdest du es nicht sehen.", "radio" ), new( "mother", "Du hast dein Leben lang Fremde gefragt, wie du ihnen helfen kannst. Sie saß einen Meter neben dir.", "" ), new( "me_cry", "'Was ist denn, Mama?' Vier Wörter. Du übst sie jetzt. Vor einem Spiegel, in einer Stadt, in der dich keiner kennt.", "heart" ) };
		if ( Day >= 5 && Once( "platform" ) ) return new() { new( "platform", "Du bist mit dem letzten Zug gekommen. Niemand hat dich hingebracht, niemand hat dich abgeholt. Der Zettel hing in Augenhöhe, als hätte jemand gewusst, wie groß du bist.", "train" ), new( "platform", "'Gut zuhören können.' Du hast gelacht. Endlich will das mal einer. Wer das geschrieben hat, darüber hast du erst im Bett nachgedacht.", "paper" ), new( "chairs", "Vierzig Stühle im Kreis. Der einundvierzigste steht noch oben, hinter einer Kasse. Er ist warm. Du sitzt ja darauf.", "humsong" ) };
		return null;
		bool Once( string id ) { if ( !scenes.Add( id ) ) return false; sceneToday = true; return true; }
	}
}

/// <summary>Was man abends am Fenster denkt. Eine Stimme, die immer müder wird.</summary>
public static class Thoughts
{
	public static readonly string[] Innocent = { "Ich habe das getan. Nicht die Agentur. Die haben nur die Tür aufgehalten.", "Von hier oben sieht es aus wie ein Haus, in dem jemand früh ins Bett gegangen ist. Das könnte ich mir einreden. Ich versuche es gerade.", "Ich wollte niemandem schaden. Das sagen sie wahrscheinlich alle. Die da draußen auch." };
	public static readonly string[] Searching = { "Ich müsste nur hinuntergehen und einen einzigen Satz sagen. Meine Beine tun so, als hätten sie mich nicht gehört.", "Solange gesucht wird, gibt es noch jemanden, der lebt. Das habe ich mir ausgedacht, damit ich schlafen kann." };
	public static readonly string[] Right = { "Ich hatte recht. Ich habe darauf gewartet, dass es sich gut anfühlt. Ich stehe hier schon eine ganze Weile.", "Es hat gesagt, dass es ihn geliebt hat. Man sollte ihnen verbieten, am Ende noch etwas zu sagen." };
	public static readonly string[] Fed = { "Ich habe die Tüte selbst gepackt. Schweres nach unten, Eier obenauf. Ich bin sehr gewissenhaft.", "Ich habe 'Guten Appetit' gesagt. Ich sage das immer. Ich muss aufhören, das zu sagen." };
	public static readonly string[] Spared = { "Ich habe nicht gedrückt. Ich dachte, dafür bekommt man etwas. Ruhe oder so.", "Das wird mir nie jemand verzeihen, und es ist gar nichts passiert." };
	public static readonly string[] Poor = { "Fünfzig Prozent. Auf dem Papier war das nur eine Zahl.", "Ich könnte morgen etwas hinauslegen. Ich könnte auch einfach die Schilder wieder umdrehen." };
	public static readonly string[] Calm = { "Nichts passiert. Ich sehe trotzdem hin. Es fühlt sich an, als würde es sonst passieren.", "Zwanzig Häuser. Ich kenne alle ihre Einkäufe und keinen einzigen von ihnen." };
	public static readonly string[] Him = { "Wie lange steht der da schon? Nicht heute. Insgesamt.", "Ich hebe das Fernglas, und er hebt auch etwas. Es ist seine leere Hand, zur Faust gerollt, vor dem Auge." };
	public static readonly string[] Spotted = { "Er hat gemerkt, dass Sie ihn gefunden haben. Er hebt die Hand. Langsam, wie jemand, der es noch nie richtig durfte. Dann geht die Laterne aus. Als sie wieder angeht, steht da niemand.", "Ihre Blicke treffen sich. Auf diese Entfernung ist das unmöglich. Er nickt. Dann zeigt er auf das Fenster über Ihnen. Ihr Schlafzimmer." };
	public static readonly string[] Bedroom = { "Da stand jemand. Genau da, zwischen Spind und Wand. Es riecht nach Keller und ein bisschen nach Ihrem Shampoo.", "Er war kleiner, als Sie dachten. Er stand so da, wie man steht, wenn man nicht stören will." };
}
