/// <summary>
/// Uwe Hartwig, der Wachmann. Steht wirklich vor der Tür, sobald man ihn bezahlt hat, und vertreibt Ihn, wenn es reicht.
/// </summary>
public static class GuardTalk
{
	public const string Name = "Uwe Hartwig";
	public static readonly string[] Arrive =
	{
		"n'Abend. Hartwig, Uwe. Ich stell mich dann mal hin. Gehen Sie ruhig schlafen, das machen die meisten.", "Wieder ich. Meine Frau sagt, ich soll nicht. Meine Frau sagt aber auch, wir brauchen eine neue Waschmaschine.",
		"n'Abend. Ich hab heute zwei Lampen dabei. Eine für ihn, eine für mich.", "Ich hab bei dem Krause gelernt, wissen Sie. Der hat immer gesagt: Das Dunkel ist höflich. Höflich! Ich hab blaue Flecken.",
		"Meine Frau hat heute nichts mehr gesagt. Sie stand nur in der Tür und hat gewinkt. Ist gut. Ich bin lieber hier.", "n'Abend. Bei mir zu Hause ist keiner mehr. Ich mach das jetzt nicht wegen der Waschmaschine.",
	};
	public static readonly string[] Chat =
	{
		"Kalt? Nee. Kalt ist es nur, wenn man stehen bleibt. Ich steh nur so da, aber innen lauf ich.", "Der kommt immer von rechts. Und immer mit so kleinen Schritten, als würde er sie zählen.", "Wenn ich mal nicht zuhaue, sondern ihm die Tür aufhalte: Dann bin ich's nicht mehr. Merken Sie sich das.",
	};
	public static readonly string[] Morning = { "Ruhige Nacht. Na ja. Eine Nacht.", "So. Hell. Ich geh dann. Nicht, dass die Frau denkt, ich hätte Spaß.", "Der hat Ihren Gang. Hab ihn erst gar nicht hauen wollen." };
	public const string TeamArrive = "Vier Schatten verteilen sich um den Laden. Keiner grüßt. Einer stellt fest: 'Steht noch.' Er meint Sie.";
	public const string Lamp = "Auf dem Gehweg steht eine Lampe. Der Mann dazu fehlt.";
}
