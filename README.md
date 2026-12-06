# Laserpointer & Vortrags-Tools für Windows

Ein schlankes, eigenständiges **Präsentations- und Screencast-Toolkit** für Online-Vorträge, Unterricht und Bildschirmfreigaben unter Windows. Es kombiniert einen programmübergreifenden **Desktop-Laserpointer** mit **Klick-Effekten**, **Bildschirm-Zeichnen** und einer **Tasten-Anzeige (Keystroke-HUD)** – komplett ohne Installation und ohne externe Abhängigkeiten.

## Kurzübersicht zum Ausdrucken (DIN A6)

Eine druckfertige **DIN-A6-Spickzettel-Karte** (300 DPI) mit allen Tastenkürzeln zum Ausschneiden und Anpinnen am Monitor findest du direkt im Repository:

- **[LaserPointer_Kurzuebersicht_A6.pdf](LaserPointer_Kurzuebersicht_A6.pdf)**

## Funktionen & Tastenkürzel

Alle Werkzeuge lassen sich jederzeit per **globalem Tastenkürzel** oder über das **Symbol im Infobereich der Taskleiste (System-Tray)** steuern. Laserpointer, Klick-Effekte und Tasten-Anzeige lassen sich beliebig **kombinieren**.

| Funktion | Tastenkürzel | Beschreibung |
| :--- | :--- | :--- |
| **Laserpointer** | **`Strg + Alt + L`** | Leuchtender Laserpunkt mit weichem Glow über allen Programmen & Monitoren (auch per Linksklick aufs Tray-Symbol) |
| **Klick-Effekte** | **`Strg + Alt + K`** | Animierte Ringe bei Mausklicks: **Gold-Gelb** (Linksklick), **Blau** (Rechtsklick) |
| **Bildschirm-Zeichnen** | **`Strg + Alt + D`** | Direkt über Browser, PDF & Folien markieren, einkreisen, Pfeile und Rahmen zeichnen |
| **Tasten-Anzeige** | **`Strg + Alt + T`** | Blendet gedrückte Shortcuts & Sondertasten dezent unten mittig ein (ideal für Screenvideos) |

### Bedienung im Zeichenmodus (`Strg + Alt + D`)

- **Linke Maustaste ziehen:** Freihand zeichnen
- **`Umschalt` + ziehen:** Pfeil zeichnen
- **`Strg` + ziehen:** Rechteck / Rahmen zeichnen
- **Tasten `1`–`5`:** Farbe wechseln *(1: Rot, 2: Grün, 3: Blau, 4: Gelb/Orange, 5: Weiß)*
- **Mausrad:** Strichstärke anpassen
- **`Strg + Z`:** Letzten Strich rückgängig machen
- **`C` oder `Entf`:** Alle Zeichnungen löschen
- **`Esc` oder Rechtsklick:** Zeichenmodus sofort beenden (alle Markierungen verschwinden)

### Weitere Optionen (Rechtsklick auf das Tray-Symbol)

- **Laser-Farbe:** Rot (Standard), Grün, Blau, Orange
- **Laser-Größe:** Klein (44 px), Mittel / Standard (62 px), Groß (88 px)
- **Tasten-Anzeige:** Optional umschaltbar auf *„Auch einzelne Buchstaben zeigen“*
- **Beenden:** Beendet das Tool vollständig und gibt alle Hooks und Hotkeys sauber frei

## Sicherheit & Datenschutz

- **100 % offline:** Keinerlei Netzwerkzugriffe, keine Telemetrie, keine externen Bibliotheken.
- **Keine Spuren:** Keine Schreibzugriffe auf Dateisystem oder Windows-Registry, kein automatischer Autostart. Der Schnappschuss im Zeichenmodus bleibt ausschließlich kurzzeitig im Arbeitsspeicher (RAM).
- **On-Demand-Hooks:** Die Win32-Hooks für Maus (`WH_MOUSE_LL`) und Tastatur (`WH_KEYBOARD_LL`) werden nur dann registriert, wenn Klick-Effekte bzw. Tasten-Anzeige ausdrücklich eingeschaltet sind, und beim Deaktivieren sofort wieder entfernt.
- **Passwort-Schutz bei Screenvideos:** Die Tasten-Anzeige zeigt standardmäßig nur Tastenkombinationen (`Strg`, `Alt`, `Win`) und Sondertasten an – keine einzeln getippten Wörter oder Passwörter.

## Download & Nutzung

1. Lade die aktuelle `LaserPointer.exe` unter **[Releases](https://github.com/ddesignmedia/Laserpointer/releases)** herunter (oder kompiliere sie selbst aus dem Quellcode).
2. Starte `LaserPointer.exe` per Doppelklick (keine Installation erforderlich).
3. Steuere alle Funktionen per Tastenkürzel oder über das Symbol unten rechts in der Taskleiste (ggf. im `^`-Menü).

## Selbst kompilieren

Da nur der standardmäßig unter Windows vorinstallierte .NET-4-Compiler (`csc.exe`) benötigt wird, reicht ein Doppelklick auf `build.bat` (oder Ausführung in der Eingabeaufforderung):

```bat
build.bat
```

Dadurch wird `LaserPointer.exe` direkt im Projektordner aus `LaserPointer.cs` und `LaserPointer.ico` erzeugt.

## Systemvoraussetzungen

- Windows 10 oder Windows 11 (64-Bit)
- .NET Framework 4.x (in Windows standardmäßig enthalten)

## Lizenz

Dieses Projekt steht unter der [MIT-Lizenz](LICENSE).

## Hinweis

Dieses Projekt wurde mit Unterstützung von KI erstellt. Der Quellcode ist vollständig einsehbar; die Nutzung erfolgt auf eigene Verantwortung und ohne Gewährleistung im Rahmen der jeweiligen Lizenz.
