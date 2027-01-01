/// <summary>Wer in den Laden kommt, was er kauft und was man mit ihm macht.</summary>
public sealed partial class Run
{
	/// <summary>Trinkgeld von Menschen: Fremde geben Münzen, wer einen mag, gibt mehr. Und manchmal ist einfach jemand großzügig.</summary>
	int HumanTip( string id )
	{
		if ( Chance( .05 ) ) return rng.Next( 6, 13 ) * 100;
		return TrustLevel( id ) switch { 0 => Chance( .4 ) ? rng.Next( 5, 21 ) * 10 : 0, 1 => Chance( .5 ) ? rng.Next( 8, 26 ) * 10 : 0, 2 => Chance( .7 ) ? rng.Next( 15, 50 ) * 10 : 0, _ => Chance( .8 ) ? rng.Next( 3, 10 ) * 100 : 0 };
	}

	Visit Make( Person p ) => IsReplaced( p.Id ) ? MakeWalker( p ) : MakeHuman( p );
	CartItem Item( string id, string answer ) => new() { Product = Catalog.Get( id ), Answer = answer };

	/// <summary>Harmloses Geplauder über die Ware oder eine Standardantwort ohne Hinweis.</summary>
	CartItem Chat( string id )
	{
		if ( Chance( .55 ) && ItemTalk.Human.TryGetValue( id, out var lines ) ) return Item( id, Pick( lines ) );
		var item = Item( id, Pick( ItemTalk.Standard ) ); item.Plain = true; return item;
	}

	string WalkerSays( string id ) => Chance( .7 ) && ItemTalk.Walker.TryGetValue( id, out var lines ) ? Pick( lines ) : Pick( People.WalkerAnswers );

	Visit MakeHuman( Person p )
	{
		var v = new Visit { Person = p, Line = Pick( p.Lines ), Note = Chance( .35 ) ? Pick( People.HumanNotes ) : null };
		var own = rng.Next( p.Habit.Length );   // eine Ware bekommt die persönliche Antwort
		for ( var i = 0; i < p.Habit.Length; i++ ) v.Cart.Add( i == own ? Item( p.Habit[i], Pick( p.Answers ) ) : Chat( p.Habit[i] ) );
		var roll = rng.NextDouble();
		// erster Tag: Gewohnheiten kennenlernen
		if ( Day == 1 ) roll *= p.Kind == PersonKind.Regular ? .5 : 1;
		if ( roll < .42 ) { v.Behaviour = Behaviour.Habit; if ( v.Cart.Count > 2 && Chance( .25 ) ) v.Cart.RemoveAt( rng.Next( v.Cart.Count ) ); }
		else if ( roll < .67 ) { v.Behaviour = Behaviour.Ad; AddOnce( v, Plan.AdProduct, Pick( People.AdAnswers ) ); }
		else if ( roll < .86 ) { v.Behaviour = Behaviour.News; AddOnce( v, Plan.PanicProduct, Pick( People.PanicAnswers ) ); }
		else { v.Behaviour = Behaviour.Odd; v.Line = p.OddLine; v.Cart = p.OddBasket.Select( x => Item( x, p.OddAnswer ) ).ToList(); }
		// Nähe hört man an der Begrüßung. Skinwalker haben sie nie gelernt.
		var near = TrustLevel( p.Id );
		if ( v.Behaviour != Behaviour.Odd && near >= 1 && p.Kind == PersonKind.Sporadic ) v.Line = Pick( Trust.Sporadic );
		if ( Trust.All.TryGetValue( p.Id, out var bond ) )
		{
			if ( v.Behaviour != Behaviour.Odd && near >= 2 ) v.Line = Pick( near >= 3 ? bond.Friend.Concat( bond.Known ).ToArray() : bond.Known );
			if ( near >= 3 && gifts.Add( p.Id ) ) { v.Gift = true; v.Line = bond.Friend[0]; v.Note = $"{bond.Gift} (+{GiftEnergy} Energie)"; }
		}
		if ( VisitCount > 1 && !v.Gift && v.Behaviour != Behaviour.Odd && Chance( .14 ) ) v.Line = Pick( DoubleTalk.Witness );
		if ( Day >= 3 && !Late && !v.Gift && v.Behaviour != Behaviour.Odd && Chance( .22 ) && sighted.Add( p.Id ) ) { v.Line = Lore.Sightings[p.Id]; Facts.Add( (Day, p.Id, "Hat jemanden gesehen, der genauso aussah.") ); }
		if ( Late && !told.Contains( p.Id ) && Lore.Losses.TryGetValue( p.Id, out var loss ) ) { v.Line = loss.Greeting; v.Behaviour = Behaviour.Habit; v.Look = "base"; v.Note = null; return v; }
		// jemand, bei dem die Nerven durch sind: sieht aus wie ein Anzeichen
		if ( v.Behaviour != Behaviour.Odd && !v.Gift && Day > 1 && broken.Count < 6 && Chance( .1 + Math.Min( .1, Threat * .002 ) ) && !broken.Contains( p.Id ) )
		{
			broken.Add( p.Id ); var b = Breakdowns.All.Where( x => !(p.Bald && x.Where == Part.Hair) && !shownBreaks.Contains( x ) ).OrderBy( _ => rng.Next() ).FirstOrDefault() ?? Pick( Breakdowns.All );
			if ( p.Bald && b.Where == Part.Hair ) b = Breakdowns.All[3]; shownBreaks.Add( b ); v.Breakdown = b; v.Look = b.Look; v.Line = b.Line; v.Note = b.Note; v.Cart[rng.Next( v.Cart.Count )].Answer = b.Answer; return v;
		}
		// harmloser Verdachtsmoment
		if ( v.Behaviour != Behaviour.Odd && Day > 1 && Chance( .16 ) ) { AddOnce( v, p.Alibi.Product, p.Alibi.Answer ); v.Look = p.Alibi.Look; }
		return v;
	}

	readonly HashSet<string> broken = new(); readonly HashSet<Breakdown> shownBreaks = new();

	void AddOnce( Visit v, string id, string answer )
	{
		if ( v.Cart.Any( x => x.Product.Id == id ) ) return;
		if ( v.Cart.Count >= 4 ) v.Cart.RemoveAt( v.Cart.Count - 1 );
		v.Cart.Add( Item( id, answer ) );
	}

	Visit MakeWalker( Person p )
	{
		var v = new Visit { Person = p, Behaviour = Behaviour.Skinwalker };
		var known = Catalog.Days.Take( Math.Min( Day, LastDay ) ).Select( x => Catalog.Info( x.NewSign ) ).ToList();
		var sign = Chance( .5 ) ? known[^1] : Pick( known );
		v.Sign = sign.Sign;
		var clumsy = Math.Max( .3, .85 - Day * .09 );     // sie lernen dazu
		var regular = p.Kind == PersonKind.Regular;
		var habitBreak = regular && Chance( .6 );
		string Answer( string id )
		{
			if ( Chance( clumsy ) ) return WalkerSays( id );
			// überprüfbare Lüge: beruft sich auf Werbung/News, die es so nie gab
			if ( id != Plan.AdProduct && id != Plan.PanicProduct ) return Pick( Chance( .5 ) ? People.AdAnswers : People.PanicAnswers );
			return WalkerSays( id );
		}
		if ( habitBreak )
		{
			var other = Catalog.All.Where( x => !p.Habit.Contains( x.Id ) && x.Price < 600 ).OrderBy( _ => rng.Next() ).Take( rng.Next( 1, 3 ) );
			foreach ( var o in other ) v.Cart.Add( Item( o.Id, regular ? "Das nehme ich doch immer." : Answer( o.Id ) ) );
			v.Line = Pick( People.WalkerHabitLines );
		}
		else
		{
			foreach ( var h in p.Habit.Take( rng.Next( 1, p.Habit.Length + 1 ) ) ) v.Cart.Add( Chance( clumsy * .5 ) ? Item( h, WalkerSays( h ) ) : Chance( .4 ) ? Item( h, Pick( p.Answers ) ) : Chat( h ) );
			v.Line = Chance( clumsy ) ? Pick( People.WalkerLines ) : Pick( p.Lines );
		}
		var looks = sign.Looks.Where( x => !(p.Bald && x == "patchy") ).ToList();
		var hasLook = looks.Count > 0 && Chance( .85 - Day * .09 );   // immer seltener sieht man es von Weitem
		if ( hasLook ) v.Look = Pick( looks );
		if ( sign.Products.Length > 0 && (!hasLook || Chance( .7 )) ) { var id = Pick( sign.Products ); AddOnce( v, id, Answer( id ) ); }
		if ( Late ) v.Line = Chance( .3 ) && !told.Contains( p.Id ) ? Lore.Losses[p.Id].Greeting : Pick( Lore.NoGrief );
		if ( sign.Sign == Sign.Echo ) v.Line = $"{v.Line} ... {v.Line}";
		if ( sign.Sign == Sign.Erinnerung ) v.Line = Pick( Lore.Stolen.Where( x => x.Owner != p.Id ).ToList() ).Line;
		if ( sign.Sign == Sign.Ahnungslos ) { v.Line = Lore.Losses[p.Id].Greeting; v.Note = null; v.Unmoved = false; }
		v.Note = sign.Sign == Sign.Geruch ? People.SmellNote : Chance( .35 ) ? Pick( People.WalkerNotes ) : Chance( .3 ) ? Pick( People.HumanNotes ) : null;
		// manche zahlen viel zu gut. Aber eben nicht alle: Sie haben auch das Knausern beobachtet.
		v.Tip = rng.NextDouble() switch { < .4 => rng.Next( 4 + Day, 8 + Day * 3 ) * 100, < .74 => rng.Next( 5, 36 ) * 10, _ => 0 };
		// mindestens eine Stelle hält der Lampe nicht stand
		v.Flaws.Add( sign.Sign switch { Sign.Haare => Part.Hair, Sign.Zaehne => Part.Teeth, Sign.Haut => Part.Skin, Sign.Augen => Part.Eyes, _ => (Part)rng.Next( 4 ) } );
		if ( v.Look is "hat" or "patchy" ) v.Flaws.Add( Part.Hair ); if ( v.Look == "teeth" ) v.Flaws.Add( Part.Teeth ); if ( v.Look == "peel" ) v.Flaws.Add( Part.Skin ); if ( v.Look is "eyes" or "shades" ) v.Flaws.Add( Part.Eyes );
		if ( Chance( .75 - Day * .08 ) ) v.Flaws.Add( (Part)rng.Next( 4 ) );
		return v;
	}

	public int InspectCost => Owns( "lampe" ) ? 1 : 2;
	public bool CanInspect( Visit v, Part p ) => Briefed && v.Outcome == Outcome.Open && !v.Checked.Contains( p ) && Energy >= InspectCost;

	/// <summary>Ganz nah hinsehen. Kostet Energie und viel Geduld, lügt aber nie. Wahr = da stimmt etwas nicht.</summary>
	public bool Inspect( Visit v, Part p, out bool angry )
	{
		angry = false; if ( !CanInspect( v, p ) ) return false;
		Energy -= InspectCost; v.Checked.Add( p ); angry = Bother( v, 2 ); return v.Flaws.Contains( p );
	}

	/// <summary>Genug ist genug: Die Person lässt alles stehen und geht.</summary>
	public void StormOff( Visit v ) { if ( v.Outcome != Outcome.Open ) return; v.Outcome = Outcome.Left; History.Add( (Day, v) ); }

	public void Serve( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Served; Money += v.Total + v.Tip; History.Add( (Day, v) ); if ( v.Poor && !v.Walker ) { Feel( v, -1 ); deeds.Add( string.Format( Prices.Deed, v.Person.Name ) ); }
		if ( v.Walker )
		{
			Fed++; Threat += 6f; if ( v.FlawFound ) { Nerve( -1 ); Deed( string.Format( Pick( Mirror.Knowing ), v.Person.Name ), 1 ); }   // man wusste es
			if ( ColleagueInside && Day >= 2 && Day - lastAsk >= 2 && Chance( .75 ) ) { asking = true; knewIt = v.FlawFound; }
		}
		Echo = ""; var n = Natures.Of( v.Person.Id ).Temper; var silent = v.Talked.Count == 0 && v.Checked.Count == 0 && v.Cart.Count( x => x.Asked ) <= 1;
		if ( n == Temper.Quiet && silent && !v.Walker ) { Feel( v, 2 ); Note( v, Natures.Peace ); Echo = Pick( Natures.Quiet ); }
		else if ( n == Temper.Talks && v.Talked.Count == 0 && !v.Walker ) Note( v, Natures.Ignored ); else if ( !v.Angry ) Feel( v, 1 );
		if ( v.Gift ) Energy = Math.Min( MaxEnergy, Energy + GiftEnergy );
	}

	public void Report( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return;
		v.Outcome = Outcome.Reported; History.Add( (Day, v) ); Gone.Add( v.Person.Id ); searches.Add( new() { Id = v.Person.Id, Due = Day + 1, Walker = v.Walker } );
		if ( v.Walker ) { Caught++; Threat = Math.Max( 0, Threat - 3 ); Relics.Add( v.Person.Id ); }
		else { Innocents++; Deed( string.Format( v.Breakdown is null ? Pick( Mirror.Innocent ) : Breakdowns.Deed, v.Person.Name ), 1 ); Nerve( TrustLevel( v.Person.Id ) >= 2 ? -3 : -2 ); }
	}
}
