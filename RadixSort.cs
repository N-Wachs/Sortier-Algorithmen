using System;
using System.Diagnostics;

public class RadixSort
{
    /// <summary>
    /// Sortiert ein Array via RadixSort (LSD – Least Significant Digit).
    /// Prinzip: Sortiere stellenweise von der niedrigsten zur höchsten Stelle
    /// mit stabilem Counting Sort als Hilfssortierung.
    /// Zeitkomplexität: O(n · k) wobei k = Anzahl der Stellen der größten Zahl
    /// Kein Vergleichsbasierter Algorithmus → umgeht die O(n log n) Schranke
    /// </summary>
    public static void Sort(int[] arr, out int passCount)
    {
        passCount = 0;

        if (arr.Length == 0) return;

        // Negative Zahlen separat behandeln
        int[] positives = Array.FindAll(arr, x => x >= 0);
        int[] negatives = Array.FindAll(arr, x => x < 0);

        // Negative Zahlen: Betrag sortieren, dann umkehren
        int[] negAbs = Array.ConvertAll(negatives, x => -x);
        SortPositives(negAbs, ref passCount);
        Array.Reverse(negAbs); // Größter Betrag = kleinste Zahl
        int[] negSorted = Array.ConvertAll(negAbs, x => -x);

        // Positive Zahlen sortieren
        SortPositives(positives, ref passCount);

        // Zusammenführen: erst Negative, dann Positive
        negSorted.CopyTo(arr, 0);
        positives.CopyTo(arr, negSorted.Length);
    }

    /// <summary>
    /// Radix Sort für nicht-negative Zahlen.
    /// Iteriert über jede Dezimalstelle und sortiert stabil per Counting Sort.
    /// </summary>
    private static void SortPositives(int[] arr, ref int passCount)
    {
        if (arr.Length == 0) return;

        int max = FindMax(arr);

        // Jede Dezimalstelle durchgehen (1er, 10er, 100er, ...)
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            CountingSort(arr, exp);
            passCount++; // Ein Pass = eine Stelle komplett verarbeitet
        }
    }

    /// <summary>
    /// Stabiler Counting Sort nach der Stelle 'exp' (1, 10, 100, ...).
    /// Stabil = gleiche Werte behalten ihre relative Reihenfolge → wichtig für Radix!
    /// </summary>
    private static void CountingSort(int[] arr, int exp)
    {
        int n = arr.Length;
        int[] output = new int[n];  // Zwischenpuffer für sortierte Reihenfolge
        int[] count = new int[10];  // Zähler für Ziffern 0–9

        // Schritt 1: Ziffer jedes Elements zählen
        foreach (int val in arr)
            count[(val / exp) % 10]++;

        // Schritt 2: Prefix-Summe → count[i] = letzte Position von Ziffer i im Output
        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        // Schritt 3: Von hinten einfügen um Stabilität zu garantieren
        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (arr[i] / exp) % 10;
            output[--count[digit]] = arr[i];
        }

        // Schritt 4: Zurück ins Original-Array kopieren
        output.CopyTo(arr, 0);
    }

    /// <summary>
    /// Findet das Maximum im Array – bestimmt die Anzahl der Passes.
    /// </summary>
    private static int FindMax(int[] arr)
    {
        int max = arr[0];
        foreach (int val in arr)
            if (val > max) max = val;
        return max;
    }

    /// <summary>
    /// Erstellt ein zufälliges int-Array der gegebenen Länge.
    /// </summary>
    private static int[] GenerateRandomArray(int size)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rng.Next(1, 100000000);
        return arr;
    }

    /// <summary>
    /// Führt den RadixSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int passCount);
        sw.Stop();

        Console.WriteLine($"Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Passes: {passCount}");
    }
}