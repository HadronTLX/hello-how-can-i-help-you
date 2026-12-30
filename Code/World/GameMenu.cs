/// <summary>Einstellungen, die über Spiele hinweg gelten.</summary>
public sealed class GameSettings
{
	public int Volume { get; set; } = 10;
	public int LookSpeed { get; set; } = 5;
	public bool Rumble { get; set; } = true;

	const string File = "einstellungen.json";
	static GameSettings current;
	public static GameSettings Current => current ??= FileSystem.Data.ReadJsonOrDefault<GameSettings>( File, null ) ?? new();
	/// <summary>Faktor für Maus und rechten Stick, 1 in der Mitte.</summary>
	public float Look => MathF.Pow( 1.2f, LookSpeed - 5 );
	public void Apply() { if ( Sandbox.Audio.Mixer.Master is { } m ) m.Volume = Volume / 10f; }
	/// <summary>Fenster oder ganzer Bildschirm. Gibt es nur in der eigenen exe, in s&amp;box stellt man das in s&amp;box ein (dann leer).</summary>
	public static string WindowText => Application.RenderSettings is { } r ? r.Borderless || r.Fullscreen ? "Ganzer Bildschirm" : "Fenster" : "";
	public static void SwitchWindow() { if ( Application.RenderSettings is not { } r ) return; var full = r.Borderless || r.Fullscreen; r.Fullscreen = false; r.Borderless = !full; r.Apply(); }
	public void Save() { Apply(); FileSystem.Data.WriteJson( File, this ); }
}

public enum MenuPage { None, Main, Pause, Settings, Controls, Leave }

/// <summary>Vorspann, Hauptmenü und Pause. Hält das Spiel an, solange es im laufenden Spiel offen ist.</summary>
public sealed class GameMenu
{
	readonly ShopGame game;
	public GameMenu( ShopGame g ) => game = g;
	public MenuPage Page { get; private set; } = MenuPage.Main;
	public bool Open => Page != MenuPage.None;
	public bool Paused => Open && game.Phase != Phase.Title;
	float speed = 1;

	public void Go( MenuPage p )
	{
		if ( p == MenuPage.Pause && !Open ) speed = game.Scene.TimeScale;
		Page = p; PadNav.Clear(); game.Scene.TimeScale = Paused ? 0 : speed; Sfx.Play( "beep", .25f );
	}
	/// <summary>Zum Titel, ohne Ton und ohne Pause.</summary>
	public void Title() { Page = MenuPage.Main; PadNav.Clear(); game.Scene.TimeScale = speed; }
	public void Close() { if ( Page == MenuPage.Main || !Open ) { Page = MenuPage.None; return; } Page = MenuPage.None; PadNav.Clear(); game.Scene.TimeScale = speed; }
	public void Back()
	{
		if ( Page is MenuPage.Main or MenuPage.None ) return;
		if ( Page == MenuPage.Pause ) { Close(); return; }
		Go( game.Phase == Phase.Title ? MenuPage.Main : MenuPage.Pause );
	}
	public void Toggle() { if ( Open ) Back(); else Go( MenuPage.Pause ); }

	// ---- Vorspann: Er übt den Satz. Nur einmal je Start.
	public const string IntroLine = "Hallo. Wie kann ich Ihnen helfen?";
	static bool introSeen;
	RealTimeSince introTime = 0; int heard;
	public bool Intro => !introSeen && game.Phase == Phase.Title;
	public string IntroText => IntroLine[..Math.Clamp( (int)((introTime - 1.2f) * 13), 0, IntroLine.Length )];
	public bool IntroNote => introTime > 4.6f;
	/// <summary>Dunkelheit über dem Titelbild, 1 = ganz schwarz.</summary>
	public float Black => Intro ? 1 : MathX.Clamp( 1 - introTime / 2.2f, 0, 1 );
	public void SkipIntro() { if ( !Intro ) return; introSeen = true; introTime = 0; }
	public void Update()
	{
		if ( !Intro ) return;
		var n = IntroText.Length; if ( n / 3 > heard ) { heard = n / 3; Sfx.Play( "blip_him", .4f, Game.Random.Float( .85f, 1f ) ); }
		if ( introTime > 7.5f ) { Sfx.Play( "glassknock", .7f, .85f ); SkipIntro(); }
	}
}
