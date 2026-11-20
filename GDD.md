# Spielkonzept

## GDD für Codex · Arbeitsstand

Der Bremshandschuh hat eine Ladung pro Bahn. Beim Auslösen verliert der rollende Ball kräftig an Tempo und rollt in seiner bisherigen Richtung aus. Der Einsatz verbraucht die Ladung. Die genaue Bremsstärke wird im spielbaren Build abgestimmt. Weitere Schläge auf derselben Bahn laden sie nicht auf. Beim Start der nächsten Bahn steht wieder eine Ladung bereit.

Bei ausreichendem Guthaben kann man im Shop zwei Gegenstände kaufen und kombinieren. Felix möchte den Shop auch als Werkstatt nutzen. In Version 0.1 wechselt man Teile im Shop und an festen Planungspausen. Während einer Bahn gilt die gewählte Ausrüstung. Im Shop kann ein Zusatzteil einmal gegen Münzen verbessert werden. Beim Abbau und erneuten Montieren behält das Teil seine Aufwertung. Der sichtbare Umbau hat Vorrang. Herausforderungen belohnen sowohl einzelne Trickschläge als auch ein Ergebnis über die Bahn hinweg. Münzen sind als Belohnung bestätigt. Zusätzliche Schläge sind eine mögliche Belohnung. Jeder Auftrag hat eine feste, vor dem Schlag sichtbare Prämie. Vorschlag für Version 0.1: je ein freiwilliger Auftrag auf der Einstiegsbahn und an der Gabelung, jeweils mit einmaliger Auszahlung. Vorschlag für Version 0.1: ein wechselbarer Zusatzplatz am Ball. Der Verkauf bleibt offen.

Vor dem Boss gibt es in Version 0.1 einen Gegenstand, der sich mit beiden Start-Builds kombinieren lässt. Die spätere Spezialisierung bleibt für längere Runs vorgesehen.

**Technischer Rahmen.** PC ist die Hauptplattform. Flüssiges Spielen auf iPad und Handy ist ein Entwicklungsziel ab der ersten Bahn. Für Version 0.1 festgelegt: Unity mit C#. Vorgeschlagenes Messziel: 60 FPS bei gleichmäßigen Bildzeiten während zehn Minuten Spiel auf Felix’ iPad Pro M1 und iPhone 16. Ballphysik mit festem Zeitschritt. Maus, Controller und Touch steuern dieselben Spielaktionen. Früh auf echten Geräten messen. Für lokale Apple-Builds Mac mit Xcode einplanen, alternativ Cloud-Build. Quellen: [Unity für iOS](https://docs.unity3d.com/6000.0/Documentation/Manual/ios-environment-setup.html), [Godot zu C# auf Mobilgeräten](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/).

Ziel ist ein erweiterbarer, spielbarer PC-Prototyp. Der erste Mini-Run endet mit einem kleinen Boss. Für Version 0.1 ist eine mit dem Golfball treffbare Rüstungsplatte als Bossziel vorgesehen. Der Bahnentwurf dient als Beispielinhalt. Direkt am ersten Abschlag, vor dem ersten Schlag, wählt man seine Ausrüstung für den Run. Der Abprall-Ball behält beim Bandenkontakt mehr Tempo. Mit dem Bremshandschuh kann der Spieler den rollenden Ball im richtigen Moment abbremsen. Ablauf für den Bauauftrag: Startwahl, Einstiegsbahn mit freiwilliger Herausforderung, Planungshalt, Gabelung, Shop oder Truhe, gemeinsamer Bossraum und Neustart. Erster Bauauftrag: Eine handgebaute Bahn mit Abschlag, Bande und Loch umsetzen. Richtung und Kraft einstellen, Schlag auslösen, einlochen und direkt neu starten. Abnahme auf iPhone und iPad: Die Bahn lässt sich vollständig spielen und ein zweiter TestFlight-Build lässt sich als Update installieren. Version 0.1: Richtung und Kraft lassen sich einstellen und korrigieren. Erst eine separate Bestätigung löst den Schlag aus. Die Produktionsetappen stehen in der Roadmap.

## Bauauftrag 1 · Erste spielbare Bahn

Bestätigt: Für das Roguelite wird ein frisches Unity-Projekt mit C# angelegt.

Erstelle in Unity mit C# eine handgebaute Szene mit Abschlag, Bande, Loch und leicht schräger Kamera. Verwende Platzhaltergrafik. Ein ruhender Ball zeigt eine kurze Ziellinie. Richtung und Kraft sind bis zur Bestätigung korrigierbar. Maus, Controller und Touch bedienen dieselben Spielaktionen. Richtung, Kraft und Bestätigung von der Schlagphysik trennen. Startvorrat, Reibung und Abprallstärke als einstellbare Startwerte anlegen.

Abnahme:

- Einstellen und Loslassen bewegt den Ball nicht. Bestätigen löst genau einen Schlag aus und verbraucht einen Schlag. Während der Ball rollt, löst erneutes Bestätigen keinen weiteren Schlag aus.
- Der Ball kann von der Bande abprallen. Sobald er ruht, kann man von dort weiterspielen. Einlochen beendet die Testbahn. Auch der letzte Schlag wird vollständig ausgespielt.
- Neustart setzt Ball und Vorrat zurück. Eine kurze Startanleitung nennt Unity-Version, Szene, Bedienung und Build-Schritte.
- Für die Geräteabnahme einen signierten iOS-Build über den vorgesehenen internen TestFlight-Weg installieren und ein Update erproben. Auf iPhone 16 Touch und auf iPad Pro M1 Controller testen. Den Windows-Build separat prüfen. Fehlende Konten, Signierung oder Gerätetests bei der Übergabe als offen kennzeichnen.
- Vorgeschlagenes Leistungsziel: zehn Minuten Spiel mit 60 FPS auf beiden Apple-Referenzgeräten, Bildzeiten bei Abschlag und Abpraller prüfen.

Folgeauftrag: Startwahl und beide Fähigkeiten ergänzen, dann Gabelung, Shop oder Truhe und Boss zu einem vollständigen Mini-Run verbinden.

## Spielidee

Ein Golf-Roguelite für PC, in dem du deinen Weg zum Boss planst, ihn über echte Löcher erspielst und durch deinen Build neue Schlaglinien entdeckst.

## Entschieden

Auf der Testbahn erhält man einen Schlag zurück, wenn der Ball nach dem Schlag in der markierten Landezone auf dem Plateau zur Ruhe kommt. Bloßes Durchrollen löst die Belohnung nicht aus. Die Markierung liegt mittig auf der breiten Ablagefläche. Wer sie knapp verfehlt, bleibt auf dem Plateau und hat einen kurzen Putt.

- An normalen Truhen wählt man selbst ein Upgrade aus mehreren Angeboten. Auf der Karte ist nur das Shop-Symbol sichtbar. Sortiment und Preise entdeckt man im Laden. Alle Routen führen nach einigen Bahnen zu einem festen Zwischenstopp. Dort kann man Ausrüstung sortieren, die nächste Etappe planen und die nächste Bahn freiwillig umbauen.
- Die Schlagkraft lässt sich vor dem Abschlag in Ruhe einstellen und korrigieren.
- Aktive Fähigkeiten können den rollenden Ball situativ beeinflussen. Beim Einsatz zählt das Timing. Fähigkeiten werden im laufenden Run freigeschaltet, etwa über Funde und Upgrades. Die Einsatzbedingungen und mögliche Ladungen hängen von der Fähigkeit ab und bleiben offen.
- Fällt der Ball in ein Loch, folgt sofort der Abstieg auf die zugehörige Route. Vor dem Abschlag zeigt die Karte die nächsten zwei Ebenen mit ihren Verbindungen.
- Fähigkeiten sollen vor allem Abkürzungen eröffnen.
- Jeder Schlag kostet einen Schlag aus einem gemeinsamen Vorrat für den Run. Schläge gewinnt man hauptsächlich durch gute Schläge auf der Bahn zurück. Der letzte Schlag wird vollständig ausgespielt. Das erfüllte finale Bossziel zählt als Sieg, auch bei null Schlägen. Sonst zählen zunächst verdiente Schläge einschließlich der erreichten Lochbelohnung. Bleibt der Vorrat bei null, endet der Run.
- Die konkret entworfene Gabelung hat eine Rampe und ein Plateau. Eine flache Fläche genügt für den ersten technischen Schlagtest.
- Gelegentliche Planungspausen geben Raum zum Sortieren und für Build-Entscheidungen. Die große Wahl prägt den gesamten Run. Passende Funde und freiwillige Golfprüfungen wirken bei der späteren Spezialisierung zusammen. Nach einer misslungenen Prüfung bleibt der Fund für einen weiteren Versuch auf einer späteren Ebene desselben Runs erhalten.
- Zwischen Runs bleiben neue Fundmöglichkeiten und spürbare Startvorteile freigeschaltet. Das Golfbag wird dauerhaft ausgebaut. Für jeden Run wird ein wechselbares Startteil eingepackt. Viele Upgrades sollen am Ball und an der Figur sichtbar sein.

## Bevorzugtes Spielerlebnis

Dave the Diver ist Felix’ Referenz für Grafik und Stimmung. Testidee: räumliche Golfbahnen mit drehbarer Kamera, ausdrucksstarke Figuren in Pixelart und ein gemütliches Clubhaus mit trockenem Humor. Ein Clubhaus ist ein Vorschlag. Für die Stilprobe dieselbe Bahn aus zwei Winkeln zeigen und prüfen, ob Ball, Figuren und Abpraller lesbar sind. [MINTROCKET – offizielle Spielbeschreibung](https://store.steampowered.com/app/1868140/DAVE_THE_DIVER/)

Felix bevorzugt gezielte Treffer auf Rüstungsteile und das Zurückspielen gegnerischer Kugeln. Arbeitsfassung für den ersten Boss-Test: Sowohl ein Bandentreffer als auch eine zurückgespielte Kugel kann die letzte Rüstungsplatte zerstören und den Kampf beenden.

Eine zusammenhängend wirkende Welt mit Kreuzungen, absehbaren Belohnungen und einem Boss als Fernziel. Ein Fehlschlag kann den Plan ändern. Kreativer Bahnbau und freiwillig erschwerte Ebenen sind mögliche Erweiterungen.

## Beispielrunde · Vorschlag

Du wählst den Bremshandschuh. An der Gabelung spielst du über die flache Bande und bremst auf dem Plateau. Bleibt der Ball in der markierten Zone liegen, gewinnst du den Schlag zurück. Du puttest ins Shop-Loch und gelangst nach dem Einkauf zum Boss. Dort kannst du einen ersten Schlag nutzen, um den Ball günstig für den Treffer auf die Rüstungsplatte abzulegen.

## Perspektive und Steuerung · Testentwurf

Für den ersten Test zeigt eine kurze Ziellinie die Startrichtung. Die leicht schräge Kamera lässt sich vor dem Abschlag drehen. Während der Ball rollt, bleibt der gewählte Blickwinkel stabil. Vorgeschlagen sind Maus oder Controller für Richtung und Kraft sowie eine eigene Taste für den Eingriff. Spätere Buffs und Debuffs könnten die Vorschau verlängern oder einen Streubereich einführen. Offen sind Eingabedetails, Höhen und die genaue Ausgestaltung des Neustarts.

## Herkunft

Felix hat mit C#, Blazor/Razor und Canvas gearbeitet. Unity war Thema. Aus früheren Gesprächen wurden Schlagvorschau, Kraftanzeige, mehrere Bahnen, Editor und Hindernisse als diskutierte Ideen berichtet. Die frühere Umsetzung von Slingshot, Generator, konkreten Hindernissen und Levelsystem ist offen. Seit dem Neustart beim Chat „Codex erklärt“ zählt für die Gestaltung, was im neuen Konzept gewählt wird.