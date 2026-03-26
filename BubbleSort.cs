using System;
using System.Diagnostics;

public class BubbleSort
{
    /// <summary>
    /// Sortiert ein Array via BubbleSort.
    /// Prinzip: Benachbarte Elemente vergleichen und tauschen – größte Werte
    /// "blubbern" Schritt für Schritt ans Ende.
    /// Zeitkomplexität: O(n²) avg/worst, O(n) best (bereits sortiert mit Early Exit).
    /// </summary>
    public static void Sort(int[] arr, out int comparisonCount, out int swapCount)
    {
        comparisonCount = 0;
        swapCount = 0;

        for (int i = 0; i < arr.Length - 1; i++)
        {
            bool swapped = false; // Early-Exit Flag

            // Nach jedem Pass ist das größte Element am Ende → Bereich schrumpft
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                comparisonCount++;

                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapCount++;
                    swapped = true;
                }
            }

            // Kein Swap in diesem Pass → Array bereits sortiert
            if (!swapped) break;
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
        Console.WriteLine($"\n--- BubbleSort | {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int cmp, out int swaps);
        sw.Stop();

        Console.WriteLine($"✔ {sw.Elapsed.TotalMilliseconds:F2} ms | Vergleiche: {cmp} | Swaps: {swaps}");
    }
}