using System;
using System.Diagnostics;

public class PancakeSort
{
    /// <summary>
    /// Sortiert ein Array via PancakeSort.
    /// Prinzip: Finde das Maximum im unsortierten Teil, flip es an den Anfang,
    /// dann flip es an seine endgültige Position.
    /// Zeitkomplexität: O(n²)
    /// </summary>
    public static void Sort(int[] arr, out int flipCount)
    {
        flipCount = 0;

        // Unsortierter Bereich schrumpft von hinten nach vorne
        for (int size = arr.Length; size > 1; size--)
        {
            int maxIndex = FindMaxIndex(arr, size);

            // Schritt 1: Maximum liegt nicht schon an der richtigen Stelle?
            if (maxIndex == size - 1)
                continue; // Bereits an der richtigen Position → überspringen

            // Schritt 2: Maximum nicht am Anfang? Dann erstmal dahin flippen
            if (maxIndex != 0)
            {
                Flip(arr, maxIndex);
                flipCount++;
            }

            // Schritt 3: Maximum von Anfang an seine endgültige Position flippen
            Flip(arr, size - 1);
            flipCount++;
        }
    }

    /// <summary>
    /// Dreht das Array von Index 0 bis einschließlich 'endIndex' um.
    /// Wie einen Stapel Pfannkuchen wenden. 🥞
    /// </summary>
    private static void Flip(int[] arr, int endIndex)
    {
        int left = 0;
        int right = endIndex;

        while (left < right)
        {
            (arr[left], arr[right]) = (arr[right], arr[left]);
            left++;
            right--;
        }
    }

    /// <summary>
    /// Findet den Index des größten Elements im Bereich [0, size).
    /// </summary>
    private static int FindMaxIndex(int[] arr, int size)
    {
        int maxIndex = 0;

        for (int i = 1; i < size; i++)
        {
            if (arr[i] > arr[maxIndex])
                maxIndex = i;
        }

        return maxIndex;
    }

    /// <summary>
    /// Erstellt ein zufälliges int-Array der gegebenen Länge.
    /// </summary>
    private static int[] GenerateRandomArray(int size)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rng.Next(1, 1000);
        return arr;
    }

    /// <summary>
    /// Führt den PancakeSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");
        Console.WriteLine($"Vorher:  {string.Join(", ", arr)}");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int flipCount);
        sw.Stop();

        Console.WriteLine($"Nachher: {string.Join(", ", arr)}");
        Console.WriteLine($"✔ Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Flips: {flipCount}");
    }
}