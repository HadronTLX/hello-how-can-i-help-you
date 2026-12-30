using Sandbox.UI;

/// <summary>
/// Auswählen mit dem Controller: merkt sich, welcher Knopf gerade markiert ist, und springt in der
/// gedrückten Richtung zum nächsten. Der Rahmen selbst steht in Hud.razor.
/// </summary>
public static class PadNav
{
	public static Panel Root { get; set; }
	static Panel focus; static RealTimeUntil again; static Vector2 held;
	/// <summary>Was über allem anderen liegt, bekommt die Auswahl. Reihenfolge = von oben nach unten.</summary>
	static readonly string[] Layers = { "menu", "end", "file", "laptop", "book", "inspect", "questions" };
	static readonly string[] Kinds = { "btn", "offer", "sec", "hotspot", "opt" };
	static readonly string[] Dead = { "off", "used", "asked", "nopad" };

	public static bool Has => Usable( focus );
	public static void Clear() { focus = null; held = default; }

	static bool Usable( Panel p ) => p.IsValid() && p.IsVisible && !Dead.Any( p.HasClass ) && p.Ancestors.Any( x => x == Root );
	static List<Panel> Items()
	{
		if ( !Root.IsValid() ) return new();
		var scope = Layers.Select( l => Root.Descendants.FirstOrDefault( x => x.HasClass( l ) && x.IsVisible ) ).FirstOrDefault( x => x is not null ) ?? Root;
		return scope.Descendants.Where( x => Kinds.Any( x.HasClass ) && Usable( x ) ).ToList();
	}

	/// <summary>Fläche auf dem Bildschirm. Waren sind um die halbe Größe verschoben (siehe .hotspot im Stylesheet).</summary>
	static Rect Area( Panel p ) { var r = p.Box.Rect; return p.HasClass( "hotspot" ) ? new Rect( r.Left - r.Width / 2, r.Top - r.Height / 2, r.Width, r.Height ) : r; }
	/// <summary>Rahmen in Einheiten des Stylesheets.</summary>
	public static Rect? Frame { get { if ( !Controls.Pad || !Has ) return null; var r = Area( focus ); var s = Root.ScaleFromScreen; return new Rect( r.Left * s, r.Top * s, r.Width * s, r.Height * s ); } }

	/// <summary>Jeden Frame rufen. stick = auch der linke Stick wählt; auto = gleich etwas markieren.</summary>
	public static void Move( bool stick, bool auto = false )
	{
		var items = Items(); if ( focus is not null && !items.Contains( focus ) ) focus = null;
		if ( items.Count == 0 ) return; if ( auto && focus is null ) focus = items[0];
		var dir = Controls.Direction( stick );
		if ( dir.Length < .5f ) { held = default; return; }
		if ( dir == held && !again ) return;
		again = dir == held ? .13f : .38f; held = dir;
		if ( focus is null ) { focus = items[0]; Tick(); return; }
		var from = Area( focus ).Center; Panel best = null; var bestCost = float.MaxValue;
		foreach ( var p in items )
		{
			if ( p == focus ) continue;
			var to = Area( p ).Center - from; var along = to.x * dir.x + to.y * dir.y; var across = MathF.Abs( to.x * dir.y ) + MathF.Abs( to.y * dir.x );
			if ( along < 4 ) continue;
			var cost = along + across * 2; if ( cost < bestCost ) { bestCost = cost; best = p; }
		}
		if ( best is not null ) { focus = best; Tick(); }
	}
	static void Tick() => Sfx.Play( "blip", .2f, 1.3f );
	public static void Click() { if ( Has ) focus.CreateEvent( "onclick" ); }

	/// <summary>Notizbuch: beide Spalten zusammen rollen.</summary>
	public static void Scroll( float amount )
	{
		if ( !Root.IsValid() || MathF.Abs( amount ) < .15f ) return;
		foreach ( var c in Root.Descendants.Where( x => x.HasClass( "col" ) ).ToList() ) c.ScrollOffset = new Vector2( 0, MathX.Clamp( c.ScrollOffset.y + amount * RealTime.Delta * 1400, 0, MathF.Max( 0, c.ScrollSize.y ) ) );
	}
}
