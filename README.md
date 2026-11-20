# Golf-Roguelite

Ein Golf-Roguelite, in dem du deine Route zum Boss durch echte
Golfschläge bestimmst. Am ersten Abschlag wählst du deinen Build.
Welches Loch du triffst, entscheidet, wo dein Run weitergeht.

## Technik und Plattformen

- Unity mit C#
- Hauptplattform: Windows-PC
- Mobile Testgeräte: iPhone 16 und iPad Pro M1
- Eingabe: Maus, Controller und Touch

## Aktueller Meilenstein

Eine handgebaute Bahn mit Abschlag, Bande und Loch. Richtung und
Schlagkraft lassen sich in Ruhe einstellen. Erst die separate
Bestätigung löst den Schlag aus. Nach dem Einlochen kann die Bahn
neu gestartet werden.

## Spielkonzept und Bauauftrag

[Game Design Document](docs/GDD.md)

Die im Repository vorhandene GDD-Fassung enthält den benannten Abschnitt
„Bauauftrag 1 · Erste spielbare Bahn“ bisher nicht. Der spielbare Umfang
folgt dem oben beschriebenen Meilenstein. Die Kamera und die kurze
Ziellinie stammen aus dem Steuerungsentwurf im GDD.

## Projekt starten

1. Unity **6000.3.10f1 (Unity 6.3 LTS)** in Unity Hub installieren.
2. Den Repository-Ordner mit `Assets`, `Packages` und `ProjectSettings`
   in Unity Hub als Projekt öffnen und den Paketimport abwarten.
3. `Assets/Golf/Scenes/ErsteBahn.unity` öffnen und **Play** drücken.
   Die Szene baut die Bahn beim Start auf. Sie steht auch an erster Stelle
   der Szenenliste in **File → Build Profiles**.

## Bedienung

Am Abschlag zeigt die gepunktete Linie die Startrichtung. 0° folgt der
Längsachse der Bahn. Positive Winkel zielen zur rechten Längsbande.
Beim Drehen der Kamera bleibt die gewählte Schlagrichtung erhalten.

| Aktion | Maus oder Touch | Controller | Tastatur |
| --- | --- | --- | --- |
| Richtung einstellen | Regler **Richtung** ziehen | Linker Stick links/rechts | ← / → |
| Kraft einstellen | Regler **Schlagkraft** ziehen | Linker Stick hoch/runter | ↑ / ↓ |
| Kamera um 15° drehen | **Links** / **Rechts** | Linke / rechte Schultertaste | Q / E |
| Schlag bestätigen | **Schlagen** klicken oder antippen | Untere Aktionstaste (A / Kreuz) | Leertaste |
| Nach dem Einlochen neu beginnen | **Neu starten** klicken oder antippen | Untere Aktionstaste | Leertaste |

Nach einem Fehlschlag spielst du von der neuen Balllage weiter, sobald
der Ball ruht. Für einen Probeschlag vom Abschlag aus stelle **+21° und
70 %** ein. Mit **+42° und 95 %** führt der Weg über die rechte Bande ins
Loch. Beide Wertepaare beziehen sich auf die Regler der Bahn.

## Abnahme

Die Regeltests liegen in `Assets/Golf/Tests/Editor/RoundTests.cs`. In
Unity unter **Window → General → Test Runner → EditMode → Run All** ausführen.
Für die Spielprobe im Editor beide Beispielschläge jeweils vom Abschlag
aus spielen. Nach dem Einlochen muss **Neu starten** den Ball zurücksetzen
und den Zähler auf **0 Schläge** stellen.

Für iPhone 16 und iPad Pro M1 mit dem Unity-Modul **iOS Build Support**
ein iOS-Buildprofil wählen und das Xcode-Projekt exportieren. Auf einem Mac
in Xcode das eigene Signing-Team und eine verfügbare Bundle-ID setzen und
die App auf beiden Geräten starten.

- In beiden Querformaten die ganze Bahn, Fahne und Ziellinie sowie die
  Bedienbarkeit am Rand prüfen. Auf dem iPhone auf Dynamic Island und
  Home-Indikator achten, auf dem iPad auf Reglerwege und Lesbarkeit.
- Beide Regler mit dem Finger verstellen und loslassen. Der Ball muss bis
  zum separaten Tippen auf **Schlagen** liegen bleiben. Während des Rollens
  mehrfach tippen und wischen. Schlagzähler und Kamerawinkel müssen stabil bleiben.
- Einen kurzen Schlag, einen Bandentreffer und das Einlochen spielen. Auf
  flüssiges Rollen achten und nach dem Neustart erneut abschlagen.
