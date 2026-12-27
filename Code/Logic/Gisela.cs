/// <summary>
/// Gisela, Larrys Katze ohne Fell. Sie kommt wirklich: weil Larry sie bringt, oder weil man sie nachts hereinlässt.
/// Danach wohnt sie mit im Haus. Tagsüber auf der Theke, abends auf dem Bett, nachts oben an der Treppe.
/// </summary>
public static class Gisela
{
	public const int StartFood = 3, TinsPerOrder = 4;

	// ---- wie sie zu einem kommt
	public const string LetIn = "Sie schlüpft unter Ihrem Arm hindurch. Sie sieht noch einmal hinaus, die Straße hinauf, zu Larrys Haus. Dann geht sie zur Treppe, als hätte sie es immer schon getan.";
	public const string FirstNight = "Sie rollt sich auf Ihren Füßen zusammen. Sie ist heiß wie eine Wärmflasche und zittert trotzdem. Es ist lange her, dass jemand in diesem Zimmer geatmet hat, außer Ihnen.";
	public const string MorningHuman = "Sag, dass sie bei dir ist! Das Klofenster war offen und ... Oh Gott. Gisela! Ich hab die ganze Nacht gesucht, in Socken. ... Guck mal, sie sitzt schon auf deiner Theke. Weißt du was? Lass sie hier. Bei mir ist es eh so leer geworden.";
	public const string MorningWalker = "Guten Morgen. Du hast etwas, das mir gehört. Es ist klein und warm. Du kannst es behalten, wenn du die Tür aufmachst.";
	public const string BroughtHealthy = "Moin! Sie hat gefressen! Der Tierarzt sagt, so eine zähe Katze hat er noch nie gesehen. Ich hab sie gleich mitgebracht. Darf sie bei dir bleiben? Sie mag dich. Sie hat dich noch nicht mal gebissen. Futter für drei Tage ist dabei.";
	public const string BroughtSick = "Moin. ... Ohne Geld kann der Tierarzt nur zugucken, hat er gesagt. Ich bin dir nicht böse, ehrlich. Kann sie bei dir im Warmen liegen? Ich hab sie in Kapitän Krümel gewickelt. In den vom Sonntag.";

	// ---- Larry und sie, wenn sie schon da ist
	public const string AskHow = "Frag sie doch selbst, sie sitzt hinter dir! Hallo, Dicke! ... Sie guckt weg. Alles gut bei uns.";
	public const string AskSick = "Sie liegt doch bei dir. Du weißt es besser als ich. ... Sag mir einfach, dass sie es warm hat.";
	public const string AskNight = "Bei dir war sie, die Verräterin. Ich hör sie bis hier draußen schnurren.";
	public const string AtDoorHuman = "Gisela sitzt auf der Theke und maunzt zur Tür. Ihr Schwanz steht kerzengerade.", AtDoorWalker = "Gisela steht auf der Theke. Sie macht sich groß und faucht die Glastür an.", AtDoorUnsure = "Gisela sieht zur Tür und wieder weg.";
	/// <summary>Larry ist fort. Sie versteht das nicht.</summary>
	public static readonly string[] Waiting = { "Um acht sitzt Gisela vor der Glastür. Sie wartet auf jemanden, der um acht kommt.", "Gisela hat wieder an der Glastür gewartet. Heute nur noch bis halb neun.", "Um acht hebt Gisela kurz den Kopf. Dann legt sie ihn auf Ihre Hand." };

	// ---- an der Kasse
	public static readonly string[] Hisses = { "Gisela legt die Ohren an und faucht. Das macht sie sonst nur beim Staubsauger.", "Gisela macht einen Buckel. Aus der kleinen Katze kommt ein sehr großes Geräusch.", "Gisela starrt auf etwas dicht hinter dem Gesicht. Dann faucht sie." };
	public static readonly string[] Likes = { "Gisela reibt den Kopf an der Einkaufstüte.", "Gisela blinzelt langsam. Das heißt bei Katzen: schon in Ordnung.", "Gisela lässt sich hinter den Ohren kraulen. Kurz." };
	public const string AgentGlare = "Gisela faucht den Mann im Anzug an. Er sieht sie an, ohne zu blinzeln, bis sie aufhört.";

	// ---- abends
	public static readonly string[] Pet = { "Sie streicheln Gisela. Ihre Haut ist weich und heiß wie ein Ohr. Sie schnurrt so laut, dass man das Haus nicht mehr knacken hört.", "Gisela tritt dreimal im Kreis und legt sich genau dorthin, wo Sie liegen wollten. Sie nehmen den Rand.", "Gisela legt Ihnen eine Pfote aufs Gesicht. Sie prüft, ob Sie noch Sie sind. Offenbar ja.", "Sie erzählen Gisela von Ihrem Tag. Sie hört zu. Danach will sie nichts dafür." };
	public const string Hungry = "Der Napf ist leer. Gisela sieht erst den Napf an und dann Sie. Futter gibt es am Laptop.";
	public const string SickEvening = "Gisela liegt auf Ihrem Bett, in Larrys T-Shirt gewickelt. Sie hebt den Kopf nicht mehr. Nur die Ohren drehen sich zu Ihnen.";
	public const string Stay = "Sie legen sich auf den Boden neben das Bett, damit Ihr Gesicht auf ihrer Höhe ist. Sie erzählen ihr, was Larry heute gesagt hat. Irgendwann schnurrt sie noch einmal, ganz kurz. Dann erzählen Sie weiter, obwohl niemand mehr zuhört.";
	public const string GoneAlone = "Morgens ist es still auf dem Bett. Sie ist nachts gegangen, während Sie geschlafen haben. Sie hatte sich noch bis zu Ihrer Hand geschoben.";
	public const string GoneWarm = "Morgens liegt das T-Shirt da wie ein Nest. Sie waren bei ihr. Das ändert nichts, und es ist das Einzige, was zählt.";
	public const string GoneOld = "Gisela ist heute Nacht nicht mehr aufgewacht. Sie lag auf Ihren Füßen. Sie haben sich bis zum Morgen nicht bewegt.";
	public const string TellLarry = "Moin. Wo ist ... Nein. Sag nichts. Du musst nichts sagen, ich seh's dir an. ... War sie allein? Sag mir bitte nur, dass sie nicht allein war.";
	public const string Box = "Ein Karton unter dem Fenster, Kapitän Krümel obenauf. Larry wollte sie nicht in die Erde legen. 'Zu kalt', hat er gesagt. 'Sie hat doch kein Fell.'";

	// ---- nachts
	public const string OnStairs = "Gisela sitzt oben an der Treppe und sieht hinunter. Sie geht keinen Schritt weiter.";
	public const string Him = "Du hast jetzt eine Katze. Sie hat mich vorhin angesehen, durch den Türspalt. Uns hat noch nie ein Tier verwechselt. Ich habe mich fast gefreut.";

	// ---- Spiegel
	public const string MirrorStay = "Du erkennst Katzenhaare auf dem Kittel. Das kann nicht sein. Sie hatte keine. Du klopfst sie trotzdem nicht ab.";

	// ---- Larrys Haus, vom Schlafzimmer aus
	public const string HouseLit = "Larrys Haus. Licht im zweiten Stock. Im Fenster liegt ein leeres Kissen mit einer Kuhle. Die Kuhle schläft jetzt bei Ihnen.", HouseWrong = "Larrys Haus. Er steht in jedem Fenster und sieht zu Ihnen herüber. Er sucht die Katze.", HouseDark = "Larrys Haus. Dunkel. Die Katze muss niemand mehr füttern. Das machen Sie.", HouseBuried = "Larrys Haus. Dunkel. Im zweiten Stock steht noch der Napf.";

	// ---- im Zug
	public const string TrainLarry = "Gisela schläft in Larrys Armen, die Pfoten auf Kapitän Krümel. 'Ohne dich gäb's die gar nicht mehr', sagt er. Sie öffnet ein Auge, sieht Sie an und macht es wieder zu.";
	public const string TrainAlone = "Der Aktenkoffer bewegt sich. Er war doch nicht leer. Eine Katze ohne Fell schiebt den Deckel hoch, sieht aus dem Fenster und legt sich auf Ihren Schoß. Sie sind zu zweit.";
	public const string Captured = " Die Katze lassen Sie sich nicht nehmen. Sie hat den Mann im Anzug gebissen, und er hat nicht geblutet.";
}
