using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

public class SleepSort
{
    /// <summary>
    /// Sortiert ein Array via SleepSort.
    /// Prinzip: Jedes Element startet einen eigenen Thread der so lange schläft
    /// wie sein Wert in Millisekunden. Kleinste Werte wachen zuerst auf → sortierte Reihenfolge.
    /// Zeitkomplexität: O(max(arr)) – abhängig vom größten Wert, nicht von n!
    /// </summary>
    public static async Task<int[]> Sort(int[] arr, int multiplierMs = 10)
    {
        var result = new List<int>();
        object lockObj = new object(); // Lock damit Threads nicht gleichzeitig in die Liste schreiben

        // Für jedes Element einen Task starten der multiplierMs * Wert wartet
        var tasks = new List<Task>();

        foreach (int val in arr)
        {
            int captured = val; // Lokale Kopie – sonst greift der closure auf falschen Wert zu
            tasks.Add(Task.Run(async () =>
            {
                await Task.Delay(captured * multiplierMs); // Schlafen proportional zum Wert

                lock (lockObj)
                {
                    result.Add(captured); // Aufgewacht → in Ergebnis eintragen
                }
            }));
        }

        await Task.WhenAll(tasks); // Warten bis alle Threads fertig sind
        return result.ToArray();
    }

    /// <summary>
    /// Erstellt ein zufälliges int-Array der gegebenen Länge.
    /// Werte bewusst klein halten – sonst dauert der Sort ewig (max * multiplierMs ms).
    /// </summary>
    private static int[] GenerateRandomArray(int size, int maxValue = 200)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rng.Next(1, maxValue + 1);
        return arr;
    }

    private static bool IsNumericallyCorrect(int[] original, int[] sorted)
    {
        // Prüft: gleiche Elemente + aufsteigend sortiert
        int[] expected = (int[])original.Clone();
        Array.Sort(expected);
        return expected.SequenceEqual(sorted);
    }

    /// <summary>
    /// Führt den SleepSort-Test für eine bestimmte Array-Größe durch.
    /// multiplierMs: Wie viele ms pro Einheit gewartet wird.
    /// → Kleiner = schneller, aber ungenauer bei gleichen Werten.
    /// </summary>
    public static async Task RunTest(int size, int multiplierMs = 10)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente (Multiplier: {multiplierMs}ms) ---");
        Console.WriteLine($"Erwartete Wartezeit: ~{arr[Array.IndexOf(arr, arr[0])] * multiplierMs}ms bis {20 * multiplierMs}ms");

        Stopwatch sw = Stopwatch.StartNew();
        int[] result = await Sort(arr, multiplierMs);
        sw.Stop();

        string correctness = IsNumericallyCorrect(arr, result) ? "Korrekt" : "Falsch";

        Console.WriteLine($"{correctness} Sortiert in: {sw.Elapsed.TotalMilliseconds:F0} ms");
    }
}