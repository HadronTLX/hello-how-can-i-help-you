/// <summary>Der Augenblick vor dem Knopf, die Worte danach, und wer am nächsten Tag danach fragt.</summary>
public sealed partial class Run
{
	/// <summary>Finger auf dem Knopf: Was die Person sagt. Verrät nicht, was sie ist.</summary>
	public List<string> Plead( Visit v )
	{
		var l = Hearts.Of( v.Person.Id ).Plea.ToList(); v.Pleaded = true;
		if ( Chance( Late ? .3 : .18 ) ) l.Insert( l.Count - 1, Pick( Hearts.FalseConfession ) );
		if ( TrustLevel( v.Person.Id ) >= 2 || v.Walker && Felt( v.Person.Id ) >= 4 ) l.Insert( 1, "Wir haben doch geredet. Sie haben mir zugehört. War das auch nur, um mich zu prüfen?" );
		return l;
	}
	/// <summary>Weint sie? Manche können es nicht, auf beiden Seiten.</summary>
	public bool Weeps( Visit v ) => !v.Dry;
	public string PleaNote( Visit v ) => v.Dry ? Pick( Hearts.Dry ) : Pick( Hearts.Trembling );

	readonly Dictionary<string, int> spared = new(); readonly HashSet<string> confessed = new();
	/// <summary>Hand wegnehmen. Die Person geht ohne Einkauf und vergisst es nicht.</summary>
	public string LetGo( Visit v )
	{
		if ( v.Outcome != Outcome.Open ) return ""; v.Outcome = Outcome.Left; v.Tip = 0; History.Add( (Day, v) ); Feel( v, -3 ); Note( v, "Hat meine Hand auf dem Knopf gesehen." ); SparedToday = v.Person.Id;
		if ( v.Walker ) { spared[v.Person.Id] = Day; Threat = Math.Min( 100, Threat + 2 ); } return Pick( Hearts.Released );
	}
	/// <summary>Wen man heute fast gemeldet hätte.</summary>
	public string SparedToday { get; private set; } = "";
	/// <summary>Ein verschonter Skinwalker beherrscht sich, so gut er kann.</summary>
	bool HoldsBack( string id ) => spared.ContainsKey( id ) && Chance( .7 );

	/// <summary>Was er sagt, wenn es vorbei ist. Die meisten haben geliebt, was sie getötet haben.</summary>
	public List<string> Confession( Visit v ) => (v.Cold ? Pick( Hearts.Cold ) : Hearts.Of( v.Person.Id ).Love).ToList();

	// ---- Angehörige
	sealed class Search { public string Id; public int Due; public bool Walker, Again; }
	readonly List<Search> searches = new();
	/// <summary>Wer weiter sucht, weil man nichts gesehen haben will.</summary>
	public List<string> StillSearching { get; } = new();
	/// <summary>Wie oft man die Wahrheit gesagt hat, und wie oft nicht.</summary>
	public int Truths { get; private set; } public int Lies { get; private set; }
	Trouble NextSearch( int customersDone )
	{
		if ( customersDone is not (1 or 4) ) return null; var s = searches.FirstOrDefault( x => x.Due <= Day ); if ( s is null ) return null; var kin = Hearts.Of( s.Id ).Kin;
		return new( "suche:" + s.Id, kin.Name, $"textures/people/kin_{s.Id}_{(s.Again ? "cry" : "base")}.png", s.Again ? Pick( Hearts.Again ) : kin.Ask, "Die Wahrheit sagen", s.Again ? "'Ich habe nichts gesehen.' Noch einmal." : "'Nein. Heute nicht gesehen.'", 0 );
	}
	string SettleSearch( string id, bool truth )
	{
		var s = searches.First( x => x.Id == id ); searches.Remove( s ); var kin = Hearts.Of( id ).Kin; var p = People.Get( id ); StillSearching.Remove( id );
		if ( truth )
		{
			Truths++; Nerve( s.Walker && !s.Again ? -1 : -2 ); deeds.Add( string.Format( s.Walker ? Mirror.ToldWalker : Mirror.ToldHuman, p.Name ) );
			return s.Again ? Hearts.AgainTruth : s.Walker ? kin.Walker : kin.Human;
		}
		Lies++; if ( !s.Walker || s.Again ) Nerve( -1 ); Deed( string.Format( Mirror.LiedKin, p.Name ), s.Walker ? 0 : 1 ); StillSearching.Add( id );
		if ( s.Again ) { lostKin = id; return Hearts.AgainLie; }
		searches.Add( new() { Id = id, Due = Day + 2, Walker = s.Walker, Again = true } ); return kin.Lie;
	}
	/// <summary>Jemand hat so lange gesucht, bis er selbst gefunden wurde.</summary>
	string lostKin = "";

	/// <summary>Ein verschonter Skinwalker kommt zurück und sagt die Wahrheit.</summary>
	Trouble NextConfession( int customersDone )
	{
		if ( customersDone != 2 ) return null; var id = spared.Where( x => Day - x.Value >= 2 && IsReplaced( x.Key ) && !confessed.Contains( x.Key ) ).Select( x => x.Key ).FirstOrDefault(); if ( id is null ) return null;
		confessed.Add( id ); var p = People.Get( id ); return new( "gestaendnis:" + id, p.Name, p.Image( "cry" ), string.Format( Hearts.ConfessAsk, p.Name ), "Den Knopf drücken, wie gewünscht", "Den Weg nach Norden zeigen", 0 );
	}
	string SettleConfession( string id, bool press )
	{
		Gone.Add( id ); Today.RemoveAll( x => x.Person.Id == id && x.Outcome == Outcome.Open ); Threat = Math.Max( 0, Threat - 4 ); searches.Add( new() { Id = id, Due = Day + 1, Walker = true } );
		if ( press ) { Caught++; Relics.Add( id ); Nerve( -2 ); deeds.Add( Mirror.Asked ); return Hearts.ConfessPress; }
		Nerve( 1 ); Released++; deeds.Add( Mirror.North ); return Hearts.ConfessGo;
	}
	/// <summary>Wie viele man nach Norden geschickt hat.</summary>
	public int Released { get; private set; }
}
