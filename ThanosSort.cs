using System;
using System.Diagnostics;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

public class ThanosSort
{
    private static Random _rng = new Random();

    /// <summary>
    /// Sortiert ein Array via ThanosSort.
    /// Prinzip: Solange nicht sortiert → zufällig die Hälfte der Elemente "snappen" (löschen).
    /// Terminiert garantiert – im schlimmsten Fall bleibt 1 Element übrig (immer sortiert).
    /// Zeitkomplexität: O(n log n) durchschnittlich – aber mit massivem Datenverlust. 🫰
    /// </summary>
    public static int[] Sort(int[] arr, out int snapCount)
    {
        snapCount = 0;
        int[] current = (int[])arr.Clone(); // Original nicht verändern

        while (!IsSorted(current))
        {
            current = Snap(current); // Hälfte zufällig eliminieren
            snapCount++;
        }

        return current;
    }

    /// <summary>
    /// Eliminiert zufällig ~50% der Elemente.
    /// Jedes Element hat eine 50/50 Chance zu überleben.
    /// </summary>
    private static int[] Snap(int[] arr)
    {
        // Jeden Eintrag einzeln mit 50% Chance behalten
        var survivors = new System.Collections.Generic.List<int>();

        foreach (int val in arr)
        {
            if (_rng.Next(2) == 0) // 0 oder 1 → 50/50
                survivors.Add(val);
        }

        // Mindestens 1 Element behalten – sonst ist das Array trivial leer
        if (survivors.Count == 0)
            survivors.Add(arr[_rng.Next(arr.Length)]);

        return survivors.ToArray();
    }

    /// <summary>
    /// Prüft ob das Array aufsteigend sortiert ist.
    /// </summary>
    private static bool IsSorted(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            if (arr[i] > arr[i + 1])
                return false;
        }
        return true;
    }

    /// <summary>
    /// Erstellt ein zufälliges int-Array der gegebenen Länge.
    /// </summary>
    private static int[] GenerateRandomArray(int size)
    {
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = _rng.Next(1, 1000);
        return arr;
    }

    /// <summary>
    /// Führt den ThanosSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        int[] result = Sort(arr, out int snapCount);
        sw.Stop();

        Console.WriteLine($"Fertig in: {sw.Elapsed.TotalMilliseconds:F2} ms | Snaps: {snapCount} | Überlebt: {result.Length}/{arr.Length} ({100.0 * result.Length / arr.Length:F1}%)");
    }
}