/// <summary>Talks = freut sich über Fragen, Quiet = will Ruhe, Picky = es kommt auf die Frage an.</summary>
public enum Temper { Talks, Quiet, Picky }
/// <summary>Was jemand mag. Das Spiel sagt es nie direkt, man merkt es an der Reaktion und schreibt es sich auf.</summary>
public sealed record Nature( Temper Temper, Topic? Loves, Topic? Hates );

/// <summary>
/// Wie man sich versteht. Wer die richtige Frage stellt oder im richtigen Moment schweigt, bekommt Nähe und Trinkgeld.
/// Ein Skinwalker kennt den Geschmack der Person nicht und reagiert gern genau falsch herum.
/// </summary>
public static class Natures
{
	public static readonly Dictionary<string, Nature> All = new()
	{
		["krause"] = new( Temper.Quiet, Topic.World, Topic.Home ), ["lena"] = new( Temper.Talks, Topic.Self, Topic.Home ), ["timo"] = new( Temper.Talks, Topic.Self, Topic.World ), ["albers"] = new( Temper.Talks, Topic.Others, null ),
		["sandner"] = new( Temper.Picky, Topic.World, Topic.Self ), ["jonas"] = new( Temper.Quiet, Topic.Self, Topic.Home ), ["demir"] = new( Temper.Talks, Topic.World, Topic.Home ), ["nadja"] = new( Temper.Picky, Topic.Self, Topic.Others ),
		["wanda"] = new( Temper.Talks, Topic.World, Topic.Self ), ["gustav"] = new( Temper.Quiet, Topic.World, Topic.Others ), ["eli"] = new( Temper.Talks, Topic.Self, Topic.Home ), ["rosa"] = new( Temper.Talks, Topic.Others, null ),
		["vertreter"] = new( Temper.Picky, Topic.World, Topic.Home ), ["studentin"] = new( Temper.Picky, Topic.Others, Topic.Home ), ["tourist"] = new( Temper.Talks, Topic.Others, null ), ["paketbotin"] = new( Temper.Quiet, Topic.Others, Topic.Self ),
		["wanderer"] = new( Temper.Quiet, Topic.Home, Topic.Others ), ["musiker"] = new( Temper.Picky, Topic.Self, Topic.Others ), ["braut"] = new( Temper.Talks, Topic.Self, Topic.Home ), ["monteur"] = new( Temper.Quiet, Topic.World, Topic.Self ),
	};
	public static Nature Of( string id ) => All[id];

	/// <summary>Für das Notizbuch, Index = Topic.</summary>
	static readonly string[] About = { "zur eigenen Person", "nach den anderen", "nach dem Zuhause", "nach der Welt" };
	public static string Liked( Topic t ) => $"Fragen {About[(int)t]} kommen gut an.";
	public static string Disliked( Topic t ) => $"Fragen {About[(int)t]} besser lassen.";
	public const string Talkative = "Freut sich, wenn man fragt.", Bothered = "Will nicht ausgefragt werden.", Peace = "Hat die Ruhe genossen.", Ignored = "Hätte gern geredet. Ich habe nichts gefragt.";

	// ---- was man im Augenblick sieht
	public static readonly string[] Warm = { "Das war die richtige Frage. Etwas im Gesicht geht auf.", "Ein kurzes Lächeln. Es war nicht geplant.", "Die Schultern sinken ein Stück. Offenbar fragt das sonst niemand." };
	public static readonly string[] Pleased = { "Das kommt gut an.", "Die Antwort kommt schneller als sonst. Gern sogar." };
	public static readonly string[] Cold = { "Das war die falsche Frage. Der Blick geht zur Tür.", "Eine Pause, die zu lang ist. Das Portemonnaie geht ein Stück zu." };
	public static readonly string[] Annoyed = { "Lieber wäre es still gewesen.", "Ein knappes Nicken. Mehr will hier niemand reden." };
	public static readonly string[] Quiet = { "Kein Wort zu viel. Das hat gutgetan.", "Ein Nicken, fast dankbar. Manche brauchen nur jemanden, der nicht fragt." };
	public static readonly string[] Blank = { "Keine Regung.", "Es ist, als hätte jemand eine Taste gedrückt und die Antwort abgespielt." };

	/// <summary>Ob wir glauben, uns zu verstehen.</summary>
	public static string Understanding( int felt ) => felt switch { <= -2 => "Wir verstehen uns nicht. Glaube ich.", < 2 => "Schwer zu sagen, ob wir uns verstehen.", < 4 => "Ich glaube, wir verstehen uns ein bisschen.", < 7 => "Ich glaube, wir verstehen uns.", _ => "Wir verstehen uns. Da bin ich fast sicher." };
}
