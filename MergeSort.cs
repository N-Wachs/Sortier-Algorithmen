using System;
using System.Diagnostics;

public class MergeSort
{
    /// <summary>
    /// Öffentlicher Einstiegspunkt für MergeSort.
    /// Zeitkomplexität: O(n log n) – immer, kein Worst Case wie QuickSort.
    /// Speicherkomplexität: O(n) – braucht extra Buffer zum Mergen.
    /// </summary>
    public static void Sort(int[] arr, out int comparisonCount)
    {
        comparisonCount = 0;
        Sort(arr, 0, arr.Length - 1, ref comparisonCount);
    }

    /// <summary>
    /// Rekursiver MergeSort über den Bereich [left, right].
    /// Teile-und-Herrsche: Array halbieren → beide Hälften sortieren → zusammenführen.
    /// </summary>
    private static void Sort(int[] arr, int left, int right, ref int comparisonCount)
    {
        if (left >= right) return; // Basisfall: 1 Element ist immer sortiert

        int mid = left + (right - left) / 2; // Mitte berechnen (verhindert Integer-Overflow)

        Sort(arr, left, mid, ref comparisonCount);       // Linke Hälfte sortieren
        Sort(arr, mid + 1, right, ref comparisonCount);  // Rechte Hälfte sortieren
        Merge(arr, left, mid, right, ref comparisonCount); // Beide Hälften zusammenführen
    }

    /// <summary>
    /// Führt zwei sortierte Teilbereiche [left..mid] und [mid+1..right] zusammen.
    /// Beide Hälften werden in temporäre Arrays kopiert und dann verglichen zurückgeschrieben.
    /// </summary>
    private static void Merge(int[] arr, int left, int mid, int right, ref int comparisonCount)
    {
        // Temporäre Kopien der beiden Hälften
        int leftSize = mid - left + 1;
        int rightSize = right - mid;

        int[] leftArr = new int[leftSize];
        int[] rightArr = new int[rightSize];

        Array.Copy(arr, left, leftArr, 0, leftSize);
        Array.Copy(arr, mid + 1, rightArr, 0, rightSize);

        int i = 0;      // Zeiger linke Hälfte
        int j = 0;      // Zeiger rechte Hälfte
        int k = left;   // Zeiger ins Original-Array

        // Kleineres Element der beiden Hälften zuerst zurückschreiben
        while (i < leftSize && j < rightSize)
        {
            comparisonCount++;

            if (leftArr[i] <= rightArr[j])
                arr[k++] = leftArr[i++];  // Links kleiner → links nehmen
            else
                arr[k++] = rightArr[j++]; // Rechts kleiner → rechts nehmen
        }

        // Übrige Elemente der linken Hälfte kopieren
        while (i < leftSize)
            arr[k++] = leftArr[i++];

        // Übrige Elemente der rechten Hälfte kopieren
        while (j < rightSize)
            arr[k++] = rightArr[j++];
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
    /// Führt den MergeSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int comparisonCount);
        sw.Stop();

        Console.WriteLine($"Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Vergleiche: {comparisonCount}");
    }
}