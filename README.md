# Hello, how can I help you

Ein Horrorspiel für s&box: Du bist Kassierer. Jeder kauft ein, aber nicht jeder ist ein Mensch.

## Spielen

1. [s&box](https://sbox.game) über Steam installieren. **Half-Life 2** ist empfohlen, aber nicht nötig: Fernseher und einige Regalwaren kommen von dort. Fehlt es, baut das Spiel eigene.
2. Repository klonen oder als ZIP laden.
3. `hello_how_can_i_help_you.sbproj` im s&box-Editor öffnen und online bleiben: Beim ersten Start werden 14 Modelle heruntergeladen (Regale, Theke, Häuser, Laternen). Das dauert ein paar Minuten, so lange sieht man einfache Ersatzmodelle.
4. `scenes/shop.scene` öffnen und Play drücken. Fehlt etwas, steht es im Hauptmenü.

## Steuerung

| Aktion | Tastatur und Maus | Controller |
|---|---|---|
| laufen, an der Kasse aufstehen | WASD | linker Stick |
| umsehen | Maus | rechter Stick |
| benutzen, weiter | E, Leertaste | A |
| zurück | E | B |
| auswählen | Mausklick, 1 bis 6 | Steuerkreuz und A |
| nach einer Ware fragen (kostet Geduld) | Ware anklicken | Steuerkreuz und A |
| abkassieren | 1 | X |
| melden: Finger auf den Knopf, dann entscheiden | 2, danach 1 oder 2 | RB gedrückt halten, danach Steuerkreuz und A |
| reden: vier Fragen zur Wahl (kostet Geduld) | 3 | Y |
| untersuchen (2 Energie), dann gedrückt halten | 4, dann Maustaste | LB, dann A |
| Koingstrong trinken (kostet Geld, gibt 4 Energie) | Q | LT |
| Notizbuch | Tab | View |
| Fernglas: nächstes Bild, suchen, näher | Leertaste, Maus, Mausrad | A, rechter Stick, linker Stick |
| Fernglas oder Kamera weglegen | rechte Maustaste | B |
| Schlaflähmung: Finger bewegen | Leertaste halten und ihn ansehen | A halten |
| schießen | linke Maustaste | RT |
| Pause, Einstellungen | Esc | Menü |

## Eigene exe

Im s&box-Editor: Project, Export. Symbol: `art_source/icon.ico`, Startbild: `art_source/startup.png` (beide aus `art_source/exe_art.py`). Der Ordner `Exports` kommt nicht ins Repository.
**Nicht weitergeben:** Laut [Facepunch](https://sbox.game/dev/doc/exporting/) braucht man vor dem Verteilen eine Freigabe von Valve und eine Lizenz von Facepunch. Freunde spielen über den s&box-Editor.

## Ändern

- `Code/Logic/People.cs`: Kunden, Dialoge, Gespräche
- `Code/Logic/ItemTalk.cs`: Kommentare zu den Waren
- `Code/Logic/Double.cs`: der Doppelgänger, alles was er nachts sagt
- `Code/Logic/Colleague.cs`: Larry, der Kollege, und der Albtraum
- `Code/Logic/Agent.cs`: der Mann im schwarzen Anzug (Tag 1 und Tag 7)
- `Code/Logic/Lore.cs`: die Wahrheit in 20 Fundstücken, Begegnungen mit Doppelgängern, Geschichten der Überlebenden, der Film
- `Code/Logic/Nature.cs`: wer Fragen mag, wer Ruhe will, und was dann im Notizbuch steht
- `Code/Logic/Heart.cs`: was jeder bittet, bevor man drückt, was ein Skinwalker danach gesteht, welche Angehörigen am nächsten Tag fragen, und Menschen mit Nervenzusammenbruch
- `Code/Logic/Evening.cs`: Abend in der Wohnung (Bad, Briefe), die Sachen von Paul, dem Vorgänger, und die Preise
- `Code/Logic/Street.cs`: der Weg hinter Gisela her und das Gespräch vor dem Kino
- `Code/Logic/Run.Town.cs`: Fernglas, Kamera, Szenen im Spiegel, Gedanken
- `Code/World/Monster.cs`: die 3D-Figuren. Form und Haut kommen aus `art_source/monster.py`, im Gespräch sieht man weiter die PNGs
- `Code/World/Binoculars.cs` (mit Ihm in der Stadt und im Schlafzimmer), `SleepParalysis.cs`, `CatWalk.cs`, `StreetCam.cs`
- `art_source/scenes.py`: Bilder der Spiegelszenen, Suchmeldungen, Pauls Sachen
- `Code/World/GameMenu.cs`, `Code/UI/MenuView.razor`: Vorspann, Hauptmenü, Pause, Einstellungen
- `Code/World/Controls.cs`, `Code/UI/PadNav.cs`: Controller
- `Code/World/Substitutes.cs`: Ersatz für Modelle, die auf einem Rechner fehlen
- `Code/World/NightMood.cs`: Aufwachen um 3:17, Dunst und Licht
- `Code/World/StairsHaunt.cs`: die langen Treppen in der Nacht
- `Code/Logic/Gisela.cs`: Gisela, die Katze
- `art_source/letter.py`: der Brief mit der Pistole
- `Code/Logic/GuardTalk.cs`: Uwe, der Wachmann
- `Code/World/TrainRide.cs`: das Ende im Zug
- `Code/Logic/Town.cs`: Adressen, letzte Worte und Häuser aller Bewohner, Texte zur Untersuchung
- `Code/Logic/Trouble.cs`: Laptop-Angebote und Spiegeltexte (Ereignisse stehen in `Run.Trouble.cs`)
- `Code/Logic/Catalog.cs`: Produkte, Werbung, Anzeichen, Tage
- `Code/Logic/Run.cs`: Spielstand und Tagesbeginn. Die Regeln stehen nach Thema in `Run.Customers.cs`, `Run.Talk.cs`, `Run.Nerves.cs`, `Run.Money.cs`, `Run.Trouble.cs`, `Run.Cat.cs`, `Run.Larry.cs`, `Run.Night.cs`, `Run.News.cs`, `Run.Mercy.cs`, `Run.Evening.cs`, `Run.Town.cs` und `Run.Street.cs`
- `Code/Logic/Visit.cs`: ein Kunde an der Kasse
- `Assets/textures`: PNGs von Kunden, Produkten und TV (gleicher Dateiname = sofort ausgetauscht)
- `art_source`: Python-Skripte, die PNGs und Sounds erzeugen

## Ideen für später

- Pistole nur einmal: beim ersten Mal, wenn der Doppelgänger in den Laden kommt (bisher: zwei Patronen, jedes Mal wenn er hereinkommt)
