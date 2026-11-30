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

Auf der ersten Bahn wählst du am Abschlag zwischen dem gestreiften
Abprall-Ball und dem Bremshandschuh. Beide Builds spielen dieselbe Bahn.
Nach dem Einlochen oder nach dem letzten Fehlschlag kannst du neu wählen.

## Spielkonzept und Bauauftrag

[Game Design Document](docs/GDD.md)

Bauauftrag 2 ergänzt die Start-Builds auf der Bahn aus „Bauauftrag 1 · Erste spielbare Bahn“.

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
| Start-Build wählen | Build-Schaltfläche klicken oder antippen | Steuerkreuz links / rechts | 1 / 2 |
| Richtung einstellen | Regler **Richtung** ziehen | Linker Stick links/rechts | ← / → |
| Kraft einstellen | Regler **Schlagkraft** ziehen | Linker Stick hoch/runter | ↑ / ↓ |
| Kamera um 15° drehen | **Links** / **Rechts** | Linke / rechte Schultertaste | Q / E |
| Schlag bestätigen | **Schlagen** klicken oder antippen | Untere Aktionstaste (A / Kreuz) | Leertaste |
| Rollenden Ball bremsen | **Bremsen · bereit** klicken oder antippen | Linke Aktionstaste (X / Quadrat) | B |
| Nach Bahnende neu beginnen | **Neu starten** klicken oder antippen | Untere Aktionstaste | Leertaste |

Die Bahn beginnt mit **5 Schlägen**. Beim Bestätigen wird ein Schlag abgezogen.
Solange Vorrat übrig ist, spielst du nach einem Fehlschlag von der neuen
Balllage weiter. Der letzte Schlag rollt vollständig aus. Trifft er das Loch,
erscheint **Eingelocht!**. Kommt er außerhalb zur Ruhe, erscheint **Vorrat leer**.
In beiden Fällen setzt **Neu starten** den Ball auf den Abschlag, füllt den
Vorrat und öffnet die Build-Wahl. Die Auswahl gilt für den gesamten Versuch.

- **Abprall-Ball:** Dunkelblaue Streifen markieren den Ball. Mit den
  Vorgabewerten bleiben beim Bandentreffer rund 96 % der Geschwindigkeit
  senkrecht zur Bande erhalten (beim Bremshandschuh 78 %).
- **Bremshandschuh:** Ein Einsatz reduziert das aktuelle Tempo auf 35 %.
  Der Ball rollt in derselben Richtung weiter. Die Anzeige wechselt von
  **Bremsen · bereit** zu **Bremse · verbraucht**. Ein weiterer Schlag lädt
  sie nicht auf. Nach dem Neustart ist der Handschuh bei erneuter Wahl wieder bereit.

Für einen direkten Treffer vom Abschlag stelle **+21° und 70 %** ein.
Mit dem **Bremshandschuh** führt **+42° und 95 %** ohne Bremseinsatz über
die rechte Bande ins Loch.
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

## iPhone und iPad über SideStore

Der Workflow **SideStore IPA** exportiert das Xcode-Projekt in Unity und
kompiliert auf einem GitHub-Mac eine native App für iPhone und iPad.
SideStore signiert die IPA beim Import. Dafür ist kein kostenpflichtiges
Apple-Entwicklerabo nötig. Der macOS-Job verbraucht GitHub-Actions-Minuten.

### Einmalige Einrichtung

1. SideStore muss auf dem Testgerät bereits eingerichtet sein.
2. Unter **Settings → Secrets and variables → Actions** die GitHub-Secrets
   `UNITY_LICENSE`, `UNITY_EMAIL` und `UNITY_PASSWORD` für Unity Personal
   hinterlegen. Die Lizenzdatei kommt aus Unity Hub. Siehe
   [GameCI-Aktivierung](https://game.ci/docs/github/activation/#personal-license).
   Die Zugangsdaten gehören in die Actions-Secrets.
3. Die Workflow-Datei muss auf dem Standardbranch liegen, damit GitHub den
   Knopf **Run workflow** anbietet.

### Einen Stand bauen und spielen

1. GitHub im Browser öffnen. Unter **Actions → SideStore IPA → Run workflow**
   den gewünschten Branch wählen und den Lauf starten.
2. Nach einem erfolgreichen Lauf unter **Artifacts** das ZIP
   **GolfRoguelite-SideStore-…** herunterladen. In der Dateien-App entpacken.
3. In SideStore unter **My Apps → +** die Datei **GolfRoguelite.ipa**
   auswählen. Das Spiel starten und die Spielprobe für beide Builds aus
   dem folgenden Abschnitt durchführen.
4. Für Updates denselben Ablauf mit dem neuen Stand wiederholen. GitHub
   bewahrt die IPA sieben Tage auf.

## iPhone und iPad über Safari

Für den früheren Vorschauweg fehlen die Vorschau-URL und die Angabe, welcher
Dienst oder welches Hosting-Projekt den Build veröffentlicht und wie dort ein
Update angestoßen wird. Der folgende Weg erzeugt eine lokale Safari-Vorschau
aus einem festgelegten Commit. Unity 6.3 führt iOS Safari ab Version 15 als
unterstützten Browser. [Unity-Handbuch](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-browsercompatibility.html)

1. Den Head-Commit des PR auschecken und die Ausgabe von `git rev-parse HEAD`
   für das Testprotokoll festhalten. In Unity Hub bei **6000.3.10f1** das
   Modul **Web Build Support** installieren.
2. In Unity **File → Build Profiles** öffnen, **Web** hinzufügen und mit
   **Switch Profile** aktivieren. In der Szenenliste muss
   `Assets/Golf/Scenes/ErsteBahn.unity` aktiviert an erster Stelle stehen.
   In **Player Settings → Publishing Settings** für diesen lokalen Test
   **Compression Format → Disabled** wählen. Das Web-Template **Default**
   verwenden und **Build** in einen frischen Ordner `Builds/Safari/<Commit>`
   exportieren. `<Commit>` durch den aufgezeichneten SHA ersetzen.
3. Im Repository-Ordner einen HTTP-Server starten.

   ```sh
   python3 -m http.server 8000 --bind 0.0.0.0 --directory Builds/Safari
   ```

   iPhone oder iPad mit demselben WLAN verbinden. In Safari
   `http://<LAN-IP-des-Build-Rechners>:8000/<Commit>/` direkt öffnen.
   Der Rechner muss über Port 8000 erreichbar sein. Für einen neueren
   Stand erneut in einen Ordner mit dessen SHA exportieren und die neue
   URL öffnen.
4. Die Spielprobe unten auf beiden Geräten per Touch durchführen. Gerät,
   iOS-/iPadOS-Version, Commit und Ergebnis festhalten.

### Spielprobe für beide Builds

1. Am Abschlag erscheint **Build wählen**. **Abprall-Ball** wählen und auf
   das dunkelblaue Streifenmuster achten. **+90° / 100 %** spielen und den
   Rücklauf an der rechten Bande beobachten.
2. Die Bahn bis zum Ende spielen, **Neu starten** wählen und den
   **Bremshandschuh** auswählen. **+90° / 100 %** ohne Bremsen wiederholen.
   Der Ball ist glatt und der Rücklauf fällt kürzer aus.
3. **Bremsen · bereit** ist vor dem Schlag sichtbar. Einen weiteren Schlag
   auslösen und während des Rollens **Bremsen · bereit** antippen. Der Ball
   wird deutlich langsamer, folgt derselben Richtung und der Knopf zeigt
   **Bremse · verbraucht**. Erneutes Tippen und ein weiterer Schlag ändern
   den Ladungsstatus nicht.
4. Die Bahn beenden, neu starten und wieder den Bremshandschuh wählen.
   Die Ladung ist erneut bereit. Mit **+21° / 70 %** ohne Bremsen lässt
   sich das Loch vom Abschlag direkt erreichen.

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
  `RoundTests` ausführen. Sie decken auch stärkeren Abprall, einmaliges
  Bremsen und die Rücksetzung bei Neustart ab. Für eine kurze Spielprobe den Startvorrat im Inspector
  auf 1 setzen. Den Bremshandschuh wählen und einen kurzen Fehlschlag spielen.
  Nach dem Neustart den Build erneut wählen und den direkten Treffer spielen. Beide Bälle müssen ihre Bewegung beenden, bevor der Neustart
  angeboten wird.
- **iPhone 16 mit Touch:** Richtung und Kraft mehrfach ändern und loslassen.
  Der Ball bleibt bis **Schlagen** am Abschlag. Während des Rollens erneut
  tippen und den Vorrat prüfen. Beide Beispielschläge und den Neustart in
  beiden Querformaten spielen. Auf Dynamic Island und Home-Indikator achten.
- **iPad Pro M1 mit Controller:** Controller koppeln. Ausschließlich mit
  Steuerkreuz, Stick, Schultertasten sowie linker und unterer Aktionstaste
  wählen, zielen, schlagen, bremsen, einlochen und neu starten. Die Kamera muss beim Rollen stabil bleiben.
- **Leistung:** Auf jedem Gerät zehn Minuten spielen. Als Ziel gelten 60 FPS
  und gleichmäßige Bildzeiten (rund 16,7 ms pro Bild). Bildzeiten insbesondere
  bei Abschlag und Bandentreffer mit Instruments messen und Spitzen festhalten.
