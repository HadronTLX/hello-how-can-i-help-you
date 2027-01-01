/// <summary>Abends in der Wohnung: Zeit, Ruhe, Preise, die Sachen des Vorgängers, Haarausfall und Schlaflähmung.</summary>
public sealed partial class Run
{
	/// <summary>Wie viele Dinge an diesem Abend noch gehen.</summary>
	public int HoursLeft { get; private set; } = Evening.Hours;
	bool Spend() { if ( HoursLeft <= 0 ) return false; HoursLeft--; return true; }
	bool bathed, wrote; int baths, letters;
	public bool CanBathe => !bathed && HoursLeft > 0; public bool CanWrite => !wrote && HoursLeft > 0;
	public string Bathe() { if ( !CanBathe || !Spend() ) return ""; bathed = true; Nerve( 1 ); return Evening.Bath[baths++ % Evening.Bath.Length]; }
	public string Write() { if ( !CanWrite || !Spend() ) return ""; wrote = true; Nerve( 1 ); return Evening.Letters[Math.Min( letters++, Evening.Letters.Length - 1 )]; }

	// ---- Paul
	public int Found { get; private set; } bool foundToday;
	/// <summary>Was heute Abend zu finden ist, oder nichts.</summary>
	public Leftover Hidden => foundToday || Found >= Evening.Paul.Length || Day <= Found ? null : Evening.Paul[Found];
	public Leftover Find() { var h = Hidden; if ( h is null ) return null; Found++; foundToday = true; Nerve( h.Nerve ); return h; }

	// ---- Preise
	/// <summary>0 normal, 1 teurer, 2 Wucher. Gilt ab dem nächsten Morgen.</summary>
	public int NextPrices { get; set; }
	public int PriceLevel { get; private set; }
	void PriceDay()
	{
		PriceLevel = Math.Clamp( NextPrices, 0, 2 ); foreach ( var v in Today ) v.Factor = Prices.Factor[PriceLevel]; if ( PriceLevel == 0 ) return;
		foreach ( var v in Today )
		{
			v.Patience = Math.Max( 1, v.Patience - PriceLevel ); if ( v.Gift ) continue; if ( !v.Walker && Chance( .3 * PriceLevel ) ) v.Tip = 0;
			if ( Chance( v.Walker ? .2 * PriceLevel : .35 * PriceLevel ) ) v.Line = $"{v.Line} {(v.Walker && Chance( .4 ) ? Pick( Prices.Pleased ) : Pick( Prices.Complain[PriceLevel - 1] ))}";
			// wer es sich nicht leisten kann, lässt etwas da
			if ( PriceLevel == 2 && v.Cart.Count > 1 && v.Breakdown is null && Chance( v.Walker ? .15 : .38 ) ) { var c = Pick( v.Cart ); v.Cart.Remove( c ); v.Note = string.Format( Prices.PutBack, c.Product.Name ); v.Poor = true; }
		}
	}

	// ---- Haare
	/// <summary>Einmal am Ende der Nerven, und es wächst nicht so schnell nach.</summary>
	public bool HairLoss { get; private set; }

	// ---- Schlaflähmung
	public bool ParalysisTonight { get; private set; }
	int lastParalysis = -9; public int Paralyses { get; private set; }
	void DecideParalysis()
	{
		ParalysisTonight = Day >= 3 && !DreamTonight && Ending == Ending.None && Day - lastParalysis >= 3 && (Paralyses == 0 && Day >= 4 || Chance( (Nerves <= 5 ? .45 : .15) + (SpottedDay == Day ? .35 : 0) ));
	}
	/// <summary>Aufgewacht: rechtzeitig einen Finger bewegt, oder er saß schon auf der Brust.</summary>
	public string EndParalysis( bool reached ) { ParalysisTonight = false; lastParalysis = Day; Paralyses++; Nerve( reached ? -2 : 0 ); return reached ? Pick( Paralysis.Reached ) : Pick( Paralysis.Free ); }
	/// <summary>Nur zum Ansehen und Testen.</summary>
	public void ForceParalysis() { ParalysisTonight = true; VisitTonight = DreamTonight = CatTonight = false; Ending = Ending.None; }

	void EveningBegins()
	{
		HoursLeft = Evening.Hours; bathed = wrote = foundToday = false; sceneToday = false; SparedToday = ""; if ( Nerves <= 4 ) HairLoss = true;
	}
}

/// <summary>Wach, aber der Körper schläft noch.</summary>
public static class Paralysis
{
	public const string Wake = "Sie sind wach. Ihre Augen gehen auf. Sonst nichts.", Hint = "Nur ein Finger. Wenn Sie nur einen einzigen Finger bewegen könnten.";
	/// <summary>Was er sagt, während er näher kommt. Er meint es freundlich.</summary>
	public static readonly string[] Lines =
	{
		"Nicht erschrecken. Ich sehe dir nur zu.", "Du machst das so schön. Schlafen. Als ob es nichts wäre.", "Ich stehe da oft. Meistens merkst du es nicht.", "Ich habe noch nie geschlafen. Ist es wie weg sein? Ich bin immer weg. Es ist nicht schön.",
		"Ich will dir nichts tun. Ich will das haben, was du hast. Das ist nicht dasselbe. Ich wünschte, es wäre nicht dasselbe.",
	};
	public static readonly string[] Free = { "Ein Finger. Dann die Hand. Dann schreien Sie, und es ist niemand da. Die Decke ist am Fußende eingedrückt.", "Der kleine Finger zuckt, und alles ist vorbei. Das Zimmer ist leer. Die Tür steht weiter offen als vorhin." };
	public static readonly string[] Reached = { "Er legt sein Ohr auf Ihre Brust und hört zu. Lange. Als Sie sich wieder bewegen können, ist die Stelle nass.", "Er deckt Sie zu, bis unters Kinn, ganz vorsichtig. So hat Ihre Mutter das gemacht. Genau so. Woher weiß er das?" };
}
