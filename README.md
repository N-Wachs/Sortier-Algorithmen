# 🏁 Sortier-Algorithmen Battle

Eine interaktive C# Konsolenanwendung (.NET 10), in der verschiedene effiziente, klassische und völlig absurde Sortieralgorithmen gegeneinander antreten können!

## 🎮 Features
- **Interaktiver Battle-Modus**: Wähle zwei Algorithmen (z. B. MergeSort vs. ThanosSort) und lass sie gegeneinander antreten.
- **Anpassbare Parameter**: Bestimme selbst die Anzahl der zu sortierenden Array-Elemente und den maximalen Zufallswert.
- **Detaillierte Auswertung**: Misst nicht nur die Ausführungszeit, sondern loggt auch algorithmenspezifische Metriken (Vergleiche, Swaps, Shuffles, Snaps, etc.).
- **Korrektheitsprüfung**: Erkennt, ob ein Algorithmus das Array überhaupt richtig sortiert hat (besonders wichtig bei den Joke-Algorithmen).
- **Siegerermittlung**: Kürt den Gewinner unter Berücksichtigung von Korrektheit und Geschwindigkeit.

## 🧠 Enthaltene Algorithmen

### Effiziente & Klassische Algorithmen
- **QuickSort**: `O(n log n)` - Der rasante Klassiker mit zufälligem Pivot.
- **MergeSort**: `O(n log n)` - Zuverlässig dank Teile-und-Herrsche Schema.
- **RadixSort**: `O(n · k)` - Superschneller, nicht-vergleichsbasierter Algorithmus.
- **BubbleSort**: `O(n²)` - Tauscht benachbarte, falsch sortierte Elemente.
- **CocktailShakerSort**: `O(n²)` - Die bidirektionale Optimierung des BubbleSorts.
- **GnomeSort**: `O(n²)` - Ein Gartenzwerg, der vorwärts und rückwärts wandert, um Blumentöpfe zu sortieren.
- **PancakeSort**: `O(n²)` - Sortiert durch wiederholtes "Flippen" (Wenden) des Arrays.

### Absurde, Esoterische & Meme-Algorithmen
- **BogoSort**: `O((n+1)!)` - Mischt das Array komplett neu, in der Hoffnung, dass es danach sortiert ist.
- **BozoSort**: `O(n!)` - Tauscht zufällig zwei Elemente, bis alles passt.
- **ThanosSort**: `O(n log n)` *(mit starkem Datenverlust)* - Löscht zufällig die Hälfte der Elemente, bis der Rest aufsteigend ist. 🫰
- **SleepSort**: `O(max(val))` - Jeder Wert schläft in einem eigenen Thread gemäß seinem Wert in Millisekunden und fügt sich beim Aufwachen in die Ergebnisliste ein.
- **VibeSort**: Nutzt ein lokales LLM, um die Zahlenfolgen einfach nach "Vibe" bzw. Gefühl zu ordnen.

## 🚀 Systemvoraussetzungen
- **.NET 10 SDK**: Erforderlich zum Kompilieren und Ausführen.
- **Ollama (Optional)**: Für die Nutzung von `VibeSort` muss Ollama lokal laufen (Port `11434`). Das im Code konfigurierte LLM-Modell kann in `VibeSort.cs` angepasst werden.

## 🛠️ Ausführen

Einfach in **Visual Studio** öffnen und starten, oder per CLI im Projektverzeichnis ausführen:

```bash
dotnet run
```