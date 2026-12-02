# Laserpointer für Windows

Ein schlanker, eigenständiger **Desktop-Laserpointer** für Präsentationen, Unterricht und Bildschirmfreigaben unter Windows. Das Tool legt einen gut sichtbaren, leuchtenden Laserpunkt mit weichem Glow-Effekt über den Mauszeiger – programmübergreifend, klick-durchlässig und ohne Installation.

## Funktionen

- **Programmübergreifendes Overlay:** Bleibt auch über Vollbild-Präsentationen (PowerPoint, PDF, Browser, Whiteboard etc.) und mehreren Monitoren sichtbar.
- **Klick-durchlässig:** Mausklicks, Zeichnen und Tippen funktionieren uneingeschränkt weiter.
- **DPI-Aware:** Exakte Positionierung unter dem Mauszeiger auch bei 125 % / 150 % Windows-Skalierung.
- **Schnell umschaltbar:** Per globalem Tastenkürzel **`Strg + Alt + L`** oder per Linksklick auf das Symbol im Infobereich (System-Tray).
- **Anpassbar (Rechtsklick auf das Tray-Symbol):**
  - **Farben:** Rot (Standard), Grün, Blau, Orange
  - **Größen:** Klein, Mittel (Standard), Groß
- **Ohne externe Abhängigkeiten:** Nutzt ausschließlich Windows-Bordmittel (.NET Framework 4.x & Win32-APIs) und startet als einzelne `.exe`-Datei.

## Download & Nutzung

1. Lade die aktuelle `LaserPointer.exe` unter **[Releases](https://github.com/ddesignmedia/Laserpointer/releases)** herunter.
2. Starte `LaserPointer.exe` per Doppelklick (keine Installation erforderlich).
3. Aktiviere oder deaktiviere den Laserpointer jederzeit mit **`Strg + Alt + L`** oder über das Symbol unten rechts in der Taskleiste.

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
