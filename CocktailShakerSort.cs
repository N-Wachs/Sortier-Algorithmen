using System;
using System.Diagnostics;

public class CocktailShakerSort
{
    /// <summary>
    /// Sortiert ein Array via CocktailShakerSort (bidirektionaler BubbleSort).
    /// Prinzip: Abwechselnd vorwärts (größtes ans Ende) und rückwärts (kleinstes an Anfang).
    /// Vorteil gegenüber BubbleSort: "Schildkröten" (kleine Werte weit hinten) werden
    /// schneller nach vorne gebracht.
    /// Zeitkomplexität: O(n²) avg/worst, O(n) best – aber in der Praxis oft schneller als Bubble.
    /// </summary>
    public static void Sort(int[] arr, out int comparisonCount, out int swapCount)
    {
        comparisonCount = 0;
        swapCount = 0;

        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            bool swapped = false;

            // Vorwärts-Pass: größtes Element nach rechts blubbern
            for (int i = left; i < right; i++)
            {
                comparisonCount++;
                if (arr[i] > arr[i + 1])
                {
                    (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                    swapCount++;
                    swapped = true;
                }
            }
            right--; // Rechtes Ende ist jetzt sortiert

            // Rückwärts-Pass: kleinstes Element nach links blubbern
            for (int i = right; i > left; i--)
            {
                comparisonCount++;
                if (arr[i] < arr[i - 1])
                {
                    (arr[i], arr[i - 1]) = (arr[i - 1], arr[i]);
                    swapCount++;
                    swapped = true;
                }
            }
            left++; // Linkes Ende ist jetzt sortiert

            if (!swapped) break; // Early Exit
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
        Console.WriteLine($"\n--- CocktailShakerSort | {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int cmp, out int swaps);
        sw.Stop();

        Console.WriteLine($"{sw.Elapsed.TotalMilliseconds:F2} ms | Vergleiche: {cmp} | Swaps: {swaps}");
    }
}