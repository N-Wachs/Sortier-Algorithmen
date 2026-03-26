using System.Diagnostics;

public static class BogoSort
{
    private static Random _rng = new Random();

    /// <summary>
    /// Sortiert ein Array via BogoSort, zählt dabei die Shuffles.
    /// </summary>
    public static bool Sort(int[] arr, out int shuffleCount, CancellationToken ct = default)
    {
        shuffleCount = 0;

        while (!IsSorted(arr))
        {
            if (ct.IsCancellationRequested)
                return false;

            Shuffle(arr);
            shuffleCount++; // Jeden Shuffle mitzählen
        }
        return true;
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
    /// Fisher-Yates Shuffle – gleichmäßig zufällige Permutation.
    /// </summary>
    private static void Shuffle(int[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = _rng.Next(0, i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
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

    public static void RunTest(int size, TimeSpan timeout)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");
        Console.WriteLine($"Timeout: {timeout.TotalSeconds}s");

        using var cts = new CancellationTokenSource(timeout);

        Stopwatch sw = Stopwatch.StartNew();
        bool success = Sort(arr, out int shuffleCount, cts.Token); // out-Parameter empfangen
        sw.Stop();

        if (success)
            Console.WriteLine($"✔ Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Shuffles: {shuffleCount}");
        else
            Console.WriteLine($"✘ Timeout nach {sw.Elapsed.TotalSeconds:F2}s | Shuffles: {shuffleCount}");
    }
}
