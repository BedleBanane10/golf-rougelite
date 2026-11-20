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

Der aktuelle Bauauftrag steht im Abschnitt „Bauauftrag 1 · Erste spielbare Bahn“.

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
| Nach Bahnende neu beginnen | **Neu starten** klicken oder antippen | Untere Aktionstaste | Leertaste |

Die Bahn beginnt mit **5 Schlägen**. Beim Bestätigen wird ein Schlag abgezogen.
Solange Vorrat übrig ist, spielst du nach einem Fehlschlag von der neuen
Balllage weiter. Der letzte Schlag rollt vollständig aus. Trifft er das Loch,
erscheint **Eingelocht!**. Kommt er außerhalb zur Ruhe, erscheint **Vorrat leer**.
In beiden Fällen setzt **Neu starten** den Ball auf den Abschlag und füllt den Vorrat.

Für einen direkten Treffer vom Abschlag stelle **+21° und 70 %** ein.
Mit **+42° und 95 %** führt der Weg über die rechte Bande ins Loch.
Diese Werte gelten für die mitgelieferten Startwerte. Du kannst sie vor
**Play** im Inspector am Szenenobjekt **Erste Bahn → First Hole** ändern.

| Startwert | Vorgabe | Wirkung |
| --- | ---: | --- |
| Starting Strokes | 5 | Schläge pro Versuch |
| Rolling Deceleration | 2,65 m/s² | Höhere Werte verkürzen den Rollweg. |
| Restitution | 0,78 | Anteil der Geschwindigkeit senkrecht zur Bande, der beim Abprall erhalten bleibt (0 bis 1). |

## Windows-Build

In **File → Build Profiles** ein Windows-Profil für **Intel 64-bit (x64)**
anlegen und aktivieren. In der Szenenliste muss **ErsteBahn** an erster Stelle
aktiviert sein. **Build** wählen und in einen leeren Ordner exportieren.
Auf einem Windows-PC die erzeugte EXE mit dem zugehörigen Datenordner starten.
Mit Maus und Controller jeweils einen Versuch bis zum Neustart spielen.

## iPhone und iPad über internes TestFlight

1. Auf einem Mac Unity mit **iOS Build Support** und eine für App Store
   Connect unterstützte Xcode-Version installieren. In **Build Profiles**
   iOS aktivieren, dieselbe Szenenliste verwenden und das Xcode-Projekt exportieren.
2. Im Xcode-Target **Unity-iPhone** das Apple-Developer-Team und die zum
   App-Store-Connect-Eintrag gehörende Bundle-ID wählen. Signierung einrichten,
   das Ziel **Any iOS Device** wählen und **Product → Archive** ausführen.
3. Im Organizer das Archiv über **Distribute App → App Store Connect** hochladen.
   Nach der Verarbeitung in App Store Connect den Build einer internen
   TestFlight-Gruppe zuweisen. Auf beiden Geräten mit TestFlight installieren.
4. Für das Update dieselbe Bundle-ID und Version verwenden, die iOS-Buildnummer
   erhöhen (z. B. von 1 auf 2), erneut exportieren, signieren und hochladen.
   Den zweiten Build derselben internen Gruppe zuweisen. Auf beiden Geräten
   in TestFlight **Aktualisieren** wählen, die neue Buildnummer kontrollieren
   und die Bahn erneut spielen.

## Abnahme

- **Regeltests:** In **Window → General → Test Runner → EditMode** die
  `RoundTests` ausführen. Für eine kurze Spielprobe den Startvorrat im Inspector
  auf 1 setzen. Einen kurzen Fehlschlag und nach dem Neustart den direkten
  Treffer spielen. Beide Bälle müssen ihre Bewegung beenden, bevor der Neustart
  angeboten wird.
- **iPhone 16 mit Touch:** Richtung und Kraft mehrfach ändern und loslassen.
  Der Ball bleibt bis **Schlagen** am Abschlag. Während des Rollens erneut
  tippen und den Vorrat prüfen. Beide Beispielschläge und den Neustart in
  beiden Querformaten spielen. Auf Dynamic Island und Home-Indikator achten.
- **iPad Pro M1 mit Controller:** Controller koppeln. Ausschließlich mit
  Stick, Schultertasten und unterer Aktionstaste zielen, schlagen, einlochen
  und neu starten. Die Kamera muss beim Rollen stabil bleiben.
- **Leistung:** Auf jedem Gerät zehn Minuten spielen. Als Ziel gelten 60 FPS
  und gleichmäßige Bildzeiten (rund 16,7 ms pro Bild). Bildzeiten insbesondere
  bei Abschlag und Bandentreffer mit Instruments messen und Spitzen festhalten.
