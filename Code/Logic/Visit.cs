public enum Behaviour { Habit, Ad, News, Odd, Skinwalker }
/// <summary>Wie gesprächig jemand heute ist.</summary>
public enum Mood { Hurry, Normal, Chatty }
public enum Outcome { Open, Served, Reported, Left }

public sealed class CartItem
{
	public Product Product; public string Answer; public bool Asked;
	/// <summary>Standardantwort, die nichts verrät.</summary>
	public bool Plain;
}

public sealed class Visit
{
	public Person Person; public Behaviour Behaviour; public bool Walker => Behaviour == Behaviour.Skinwalker;
	public List<CartItem> Cart = new(); public string Look = "base", Line, Note;
	/// <summary>Giselas Meinung: 1 faucht, -1 mag.</summary>
	public int Cat;
	/// <summary>Was man sieht, wenn man die Person draußen durch die Glastür beobachtet.</summary>
	public string DoorNote = ""; public Sign? Sign;
	public int Tip; public Outcome Outcome;
	public Mood Mood; public bool Gift;
	/// <summary>Körperteile, die nicht stimmen. Nur aus der Nähe zu sehen.</summary>
	public HashSet<Part> Flaws = new(); public HashSet<Part> Checked = new(); public HashSet<Topic> Talked = new();
	public bool FlawFound => Checked.Any( x => Flaws.Contains( x ) );
	/// <summary>Wie sehr man die Person schon genervt hat und wie viel sie erträgt.</summary>
	public int Annoyance, Patience = 4; public bool Unmoved;
	public bool Angry => !Unmoved && Annoyance >= Patience;
	public bool Fed_Up => !Unmoved && Annoyance >= Patience + 3;
	/// <summary>Hat heute wirklich viel zu erzählen.</summary>
	public bool Rambles => Mood == Mood.Chatty && global::Rambles.All.ContainsKey( Person.Id );
	public string MoodText => Angry ? "wütend" : !Unmoved && Annoyance >= Patience - 1 ? "gereizt" : Mood switch { Mood.Hurry => "in Eile", Mood.Normal => "ansprechbar", _ => Rambles ? "sehr redselig" : "gesprächig" };
	/// <summary>Preisaufschlag des Tages.</summary>
	public float Factor = 1;
	public int PriceOf( CartItem c ) => (int)MathF.Round( c.Product.Price * Factor / 10 ) * 10;
	public int Total => Cart.Sum( PriceOf );
	/// <summary>Am Ende der Nerven: sieht verdächtig aus und ist es nicht.</summary>
	public Breakdown Breakdown;
	/// <summary>Dry = weint nicht, Cold = bereut nichts, Poor = musste etwas dalassen.</summary>
	public bool Dry, Cold, Poor, Pleaded;
}
