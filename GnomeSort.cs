using System;
using System.Diagnostics;

public class GnomeSort
{
    /// <summary>
    /// Sortiert ein Array via GnomeSort.
    /// Prinzip: Wie ein Gartenzwerg der Blumentöpfe sortiert – vergleiche aktuelles
    /// mit vorherigem Element. Passt es? Schritt vor. Passt es nicht? Tausche und
    /// Schritt zurück. Kein innerer Loop – nur ein Index der vor und zurück wandert.
    /// Zeitkomplexität: O(n²) avg/worst, O(n) best (bereits sortiert).
    /// </summary>
    public static void Sort(int[] arr, out int comparisonCount, out int swapCount)
    {
        comparisonCount = 0;
        swapCount = 0;

        int i = 0;

        while (i < arr.Length)
        {
            if (i == 0 || arr[i] >= arr[i - 1])
            {
                // Aktuelles Element passt → einen Schritt vor
                comparisonCount++;
                i++;
            }
            else
            {
                // Aktuelles Element zu klein → tauschen und einen Schritt zurück
                comparisonCount++;
                (arr[i], arr[i - 1]) = (arr[i - 1], arr[i]);
                swapCount++;
                i--;
            }
        }
    }

    private static int[] GenerateRandomArray(int size)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rng.Next(1, 1000);
        return arr;
    }

    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int cmp, out int swaps);
        sw.Stop();

        Console.WriteLine($"{sw.Elapsed.TotalMilliseconds:F2} ms | Vergleiche: {cmp} | Swaps: {swaps}");
    }
}