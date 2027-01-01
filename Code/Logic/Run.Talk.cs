/// <summary>Reden, Vertrauen und was im Notizbuch landet.</summary>
public sealed partial class Run
{
	/// <summary>Was man in Gesprächen erfahren hat.</summary>
	public List<(int Day, string PersonId, string Text)> Facts { get; } = new();
	public List<(int Day, string From, string Text)> Rumors { get; } = new();
	readonly Dictionary<string, int> trust = new(); readonly HashSet<string> secrets = new(), gifts = new();
	/// <summary>0 flüchtig, 1 bekannt, 2 vertraut, 3 befreundet.</summary>
	public int TrustLevel( string id ) => Trust.Level( trust.GetValueOrDefault( id ) );
	readonly Dictionary<string, int> talkStage = new(), rambleStage = new();

	/// <summary>Nervt die Person. Wahr, wenn sie gerade eben wütend geworden ist.</summary>
	bool Bother( Visit v, int n )
	{
		var was = v.Angry; v.Annoyance += n; if ( was || !v.Angry ) return false;
		v.Tip = 0; Feel( v, -2 ); return true;
	}

	/// <summary>Was man sich über jemanden notiert hat. Kann auch von einem Skinwalker stammen, also widersprüchlich sein.</summary>
	public List<(int Day, string PersonId, string Text)> Impressions { get; } = new();
	readonly Dictionary<string, int> felt = new();
	/// <summary>Wie gut man sich zu verstehen glaubt. Das Notizbuch weiß nicht, wer an dem Tag vor einem stand.</summary>
	public int Felt( string id ) => felt.GetValueOrDefault( id );
	/// <summary>Reaktion auf die letzte Frage, zum Anzeigen.</summary>
	public string Echo { get; private set; } = "";

	void Feel( Visit v, int d )
	{
		var id = v.Person.Id; felt[id] = Math.Clamp( felt.GetValueOrDefault( id ) + d, -5, 12 );
		if ( !v.Walker ) trust[id] = Math.Clamp( trust.GetValueOrDefault( id ) + d, -3, 12 );
	}

	void Note( Visit v, string text ) { Impressions.RemoveAll( x => x.PersonId == v.Person.Id && x.Text == text ); Impressions.Add( (Day, v.Person.Id, text) ); }

	/// <summary>Kommt die Frage an? Gibt zurück, wie viel Geduld sie kostet.</summary>
	int React( Visit v, Topic t )
	{
		var n = Natures.Of( v.Person.Id ); var loves = n.Loves == t; var hates = n.Hates == t; Echo = "";
		if ( v.Walker )
		{
			// kennt den Geschmack der Person nicht: das Falsche gefällt, das Richtige lässt kalt
			if ( hates || !loves && n.Temper == Temper.Quiet && Chance( .5 ) ) { if ( Chance( .6 ) ) { Echo = Pick( Natures.Pleased ); Feel( v, 1 ); Note( v, hates ? Natures.Liked( t ) : Natures.Talkative ); return 0; } }
			if ( loves || Chance( .3 ) ) Echo = Pick( Natures.Blank ); return 1;
		}
		if ( loves ) { Echo = Pick( Natures.Warm ); Feel( v, 2 ); Note( v, Natures.Liked( t ) ); if ( !v.Angry ) v.Tip += rng.Next( 3, 12 ) * 10; return 0; }
		if ( hates ) { Echo = Pick( Natures.Cold ); Feel( v, -2 ); Note( v, Natures.Disliked( t ) ); v.Tip /= 2; return 2; }
		switch ( n.Temper )
		{
			case Temper.Talks: if ( v.Talked.Count <= 2 ) { Echo = Pick( Natures.Pleased ); Feel( v, 1 ); Note( v, Natures.Talkative ); } return 0;
			case Temper.Quiet: Echo = Pick( Natures.Annoyed ); Feel( v, -1 ); Note( v, Natures.Bothered ); return 2;
			default: return 1;
		}
	}

	public bool CanAsk( Visit v ) => v.Outcome == Outcome.Open;
	/// <summary>Nach einer Ware fragen. Kostet nur Geduld.</summary>
	public bool Ask( Visit v, CartItem item ) { if ( item.Asked || !CanAsk( v ) ) return false; item.Asked = true; Echo = ""; if ( !v.Walker && Natures.Of( v.Person.Id ).Temper == Temper.Quiet && v.Cart.Count( x => x.Asked ) == 2 ) { Echo = Pick( Natures.Annoyed ); Feel( v, -1 ); Note( v, Natures.Bothered ); } return Bother( v, 1 ); }
	public bool CanTalk( Visit v, Topic t ) => v.Outcome == Outcome.Open && !v.Talked.Contains( t );

	/// <summary>
	/// Reden ist frei, kostet aber Geduld. Menschen verraten Wahres, Skinwalker widersprechen sich,
	/// kennen ihre Adresse nicht und lenken den Verdacht auf Unschuldige.
	/// </summary>
	public List<string> Talk( Visit v, Topic t, out bool angry )
	{
		angry = false; if ( !CanTalk( v, t ) ) return new();
		v.Talked.Add( t ); var p = v.Person; var lines = new List<string>();
		if ( v.Mood == Mood.Hurry && t is Topic.Self or Topic.World && v.Mood == Mood.Hurry && Natures.Of( p.Id ).Loves != t ) { Echo = ""; angry = Bother( v, 1 ); lines.Add( Pick( People.Refuse ) ); return lines; }
		angry = Bother( v, Math.Max( 0, React( v, t ) - (v.Mood == Mood.Chatty ? 1 : 0) ) );
		switch ( t )
		{
			case Topic.Home:
				var home = Town.Of( p.Id );
				if ( !v.Walker ) lines.Add( string.Format( Pick( TalkText.HomeHuman ), home.Street, home.No, home.Since ) );
				else if ( Chance( .35 ) ) lines.Add( Pick( TalkText.HomeWalker ) );
				else if ( Chance( .7 ) ) { var other = Pick( People.All.Where( x => x != p ).ToList() ); var w = Town.Of( other.Id ); lines.Add( string.Format( Pick( TalkText.HomeHuman ), w.Street, w.No, home.Since ) ); }   // die Adresse vom letzten Opfer
				else lines.Add( string.Format( Pick( TalkText.HomeHuman ), home.Street, home.No, home.Since ) );
				break;
			case Topic.World:
				if ( global::Rambles.All.TryGetValue( p.Id, out var all ) && v.Mood == Mood.Chatty )
				{
					var n = rambleStage.GetValueOrDefault( p.Id ); rambleStage[p.Id] = n + 1; var speech = all[n % all.Length];
					if ( v.Walker ) { lines.AddRange( speech.Take( 2 ) ); lines.Add( Pick( global::Rambles.Slip ) ); } else lines.AddRange( speech );
				}
				else if ( !v.Walker && Day >= 2 && sighted.Add( p.Id ) ) { lines.Add( Lore.Sightings[p.Id] ); Facts.Add( (Day, p.Id, "Hat jemanden gesehen, der genauso aussah.") ); }
				else lines.Add( Pick( v.Walker && Chance( .75 ) ? TalkText.WorldWalker : TalkText.WorldHuman ) );
				break;
			case Topic.Others: lines.Add( Gossip( v ) ); break;
			default:
				if ( v.Breakdown is { } broke ) { lines.AddRange( broke.Story ); Facts.Add( (Day, p.Id, broke.Fact) ); break; }
				if ( v.Walker && Late ) { lines.AddRange( Pick( Lore.LateWalkerTalks ) ); break; }
				if ( v.Walker ) { lines.AddRange( Pick( p.WalkerTalks.Length > 0 ? p.WalkerTalks : People.StrangerWalkerTalks ) ); break; }
				var level = TrustLevel( p.Id ); if ( level >= 2 && !calmed ) { calmed = true; Nerve( 1 ); }
				if ( Late && told.Add( p.Id ) ) { var loss = Lore.Losses[p.Id]; lines.AddRange( loss.Story ); Facts.Add( (Day, p.Id, loss.Fact) ); break; }
				if ( level >= 2 && Trust.All.TryGetValue( p.Id, out var close ) && secrets.Add( p.Id ) ) { lines.AddRange( close.Secret ); Facts.Add( (Day, p.Id, close.SecretFact) ); break; }
				var stage = talkStage.GetValueOrDefault( p.Id ); var talk = p.Talks[Math.Min( stage, p.Talks.Length - 1 )];
				lines.AddRange( talk.Lines ); talkStage[p.Id] = stage + 1; if ( stage < p.Talks.Length ) Facts.Add( (Day, p.Id, talk.Fact) );
				break;
		}
		return lines;
	}

	bool calmed;
	string Tell( string[] templates, Person p ) => string.Format( Pick( templates ), p.Name, p.NameObj );

	string Gossip( Visit v )
	{
		var later = Today.Where( x => x.Outcome == Outcome.Open && x != v && Today.IndexOf( x ) > Today.IndexOf( v ) ).ToList();
		var evil = later.Where( x => x.Walker ).ToList(); var good = later.Where( x => !x.Walker ).ToList(); string rumor;
		if ( v.Walker ) rumor = good.Count > 0 ? Tell( People.RumorWalker, Pick( good ).Person ) : null;
		else if ( evil.Count > 0 && Chance( .65 ) ) rumor = Tell( People.RumorWalker, Pick( evil ).Person );
		else if ( Gone.Count > 0 && Chance( .4 ) ) return Tell( TalkText.Missing, People.Get( Pick( Gone.ToList() ) ) );
		else rumor = good.Count > 0 ? Tell( People.RumorHuman, Pick( good ).Person ) : null;
		if ( rumor is null ) return Pick( TalkText.Alone );
		Rumors.Add( (Day, v.Person.Name, rumor) ); return rumor;
	}

	readonly HashSet<string> sighted = new(), told = new();
}
