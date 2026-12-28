# Hello, how can I help you

Ein Horrorspiel für s&box: Du bist Kassierer. Jeder kauft ein, aber nicht jeder ist ein Mensch.

## Spielen

1. [s&box](https://sbox.game) und **Half-Life 2** über Steam installieren (Fernseher und Regalwaren kommen aus Half-Life 2 und liegen nicht in diesem Repository).
2. Repository klonen oder als ZIP laden.
3. `hello_how_can_i_help_you.sbproj` im s&box-Editor öffnen. Der erste Start dauert ein paar Minuten.
4. `scenes/shop.scene` öffnen und Play drücken.

## Steuerung

| Taste | Aktion |
|---|---|
| WASD, Maus | laufen und umsehen (an der Kasse: aufstehen) |
| E | benutzen: Tür aufschließen, Kasse, Fernseher, Fenster, Spiegel, Laptop, Herd, kleiner Fernseher, Bett |
| Tab | Notizbuch |
| Ware anklicken | nachfragen (kostet Geduld) |
| 1 | abkassieren |
| 2 | melden |
| 3 | reden: vier Fragen zur Wahl (kostet Geduld) |
| 4 | untersuchen: Augen, Zähne, Haare, Haut (2 Energie), dann Maustaste gedrückt halten |
| Q | Koingstrong trinken (kostet Geld, gibt 4 Energie) |
| Leertaste | weiter |
| 1 bis 6 | nachts und morgens an der Glastür: Fragen stellen, entscheiden |
| linke Maustaste | benutzen, im Albtraum schießen und wenn nachts jemand hereinkommt |

## Ändern

- `Code/Logic/People.cs`: Kunden, Dialoge, Gespräche
- `Code/Logic/ItemTalk.cs`: Kommentare zu den Waren
- `Code/Logic/Double.cs`: der Doppelgänger, alles was er nachts sagt
- `Code/Logic/Colleague.cs`: Larry, der Kollege, und der Albtraum
- `Code/Logic/Agent.cs`: der Mann im schwarzen Anzug (Tag 1 und Tag 7)
- `Code/Logic/Lore.cs`: die Wahrheit in 20 Fundstücken, Begegnungen mit Doppelgängern, Geschichten der Überlebenden, der Film
- `Code/Logic/Nature.cs`: wer Fragen mag, wer Ruhe will, und was dann im Notizbuch steht
- `Code/World/NightMood.cs`: Aufwachen um 3:17, Dunst und Licht
- `Code/World/StairsHaunt.cs`: die langen Treppen in der Nacht
- `Code/Logic/Gisela.cs`: Gisela, die Katze
- `art_source/letter.py`: der Brief mit der Pistole
- `Code/Logic/GuardTalk.cs`: Uwe, der Wachmann
- `Code/World/TrainRide.cs`: das Ende im Zug
- `Code/Logic/Town.cs`: Adressen, letzte Worte und Häuser aller Bewohner, Texte zur Untersuchung
- `Code/Logic/Trouble.cs`: Laptop-Angebote und Spiegeltexte (Ereignisse stehen in `Run.Trouble.cs`)
- `Code/Logic/Catalog.cs`: Produkte, Werbung, Anzeichen, Tage
- `Code/Logic/Run.cs`: Spielstand und Tagesbeginn. Die Regeln stehen nach Thema in `Run.Customers.cs`, `Run.Talk.cs`, `Run.Nerves.cs`, `Run.Money.cs`, `Run.Trouble.cs`, `Run.Cat.cs`, `Run.Larry.cs`, `Run.Night.cs` und `Run.News.cs`
- `Code/Logic/Visit.cs`: ein Kunde an der Kasse
- `Assets/textures`: PNGs von Kunden, Produkten und TV (gleicher Dateiname = sofort ausgetauscht)
- `art_source`: Python-Skripte, die PNGs und Sounds erzeugen

## Ideen für später

- Aufnahmen einer Überwachungskamera: die Stadt bei Nacht
- Pistole nur einmal: beim ersten Mal, wenn der Doppelgänger in den Laden kommt (bisher: zwei Patronen, jedes Mal wenn er hereinkommt)
