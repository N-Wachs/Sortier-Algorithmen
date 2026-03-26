using System.Diagnostics;

public class QuickSort
{
    private static Random _rng = new Random();

    /// <summary>
    /// Öffentlicher Einstiegspunkt für QuickSort.
    /// Zeitkomplexität: O(n log n) durchschnittlich, O(n²) worst case (ungünstiger Pivot)
    /// </summary>
    public static void Sort(int[] arr, out int comparisonCount)
    {
        comparisonCount = 0;
        Sort(arr, 0, arr.Length - 1, ref comparisonCount);
    }

    /// <summary>
    /// Rekursiver QuickSort über den Bereich [left, right].
    /// Teile-und-Herrsche: Pivot wählen → partitionieren → rekursiv sortieren.
    /// </summary>
    private static void Sort(int[] arr, int left, int right, ref int comparisonCount)
    {
        if (left >= right) return; // Basisfall: 0 oder 1 Elemente → bereits sortiert

        int pivotIndex = Partition(arr, left, right, ref comparisonCount);

        // Linke und rechte Hälfte rekursiv sortieren
        Sort(arr, left, pivotIndex - 1, ref comparisonCount);
        Sort(arr, pivotIndex + 1, right, ref comparisonCount);
    }

    /// <summary>
    /// Partitioniert das Array um einen zufälligen Pivot (Lomuto-Schema).
    /// Alle Elemente kleiner als Pivot kommen links, größere rechts.
    /// Zufälliger Pivot verhindert den O(n²) Worst Case bei sortierten Arrays.
    /// </summary>
    private static int Partition(int[] arr, int left, int right, ref int comparisonCount)
    {
        // Zufälligen Pivot wählen und ans Ende tauschen
        int randomIndex = _rng.Next(left, right + 1);
        (arr[randomIndex], arr[right]) = (arr[right], arr[randomIndex]);

        int pivot = arr[right];
        int i = left - 1; // Zeiger auf letztes Element das kleiner als Pivot ist

        for (int j = left; j < right; j++)
        {
            comparisonCount++;

            if (arr[j] <= pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]); // Element in linke Partition schieben
            }
        }

        // Pivot an seine endgültige Position setzen
        (arr[i + 1], arr[right]) = (arr[right], arr[i + 1]);
        return i + 1; // Pivot-Index zurückgeben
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
    /// Führt den QuickSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static void RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        Sort(arr, out int comparisonCount);
        sw.Stop();

        Console.WriteLine($"✔ Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Vergleiche: {comparisonCount}");
    }
}