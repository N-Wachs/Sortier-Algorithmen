using System.Diagnostics;

public class BozoSort
{
    private static Random _rng = new Random();

    /// <summary>
    /// Sortiert ein Array via BozoSort, zählt dabei die Swaps.
    /// </summary>
    public static bool Sort(int[] arr, out int swapCount, CancellationToken ct = default)
    {
        swapCount = 0;

        while (!IsSorted(arr))
        {
            if (ct.IsCancellationRequested)
                return false;

            SwapRandom(arr);
            swapCount++; // Jeden Swap mitzählen
        }
        return true;
    }

    /// <summary>
    /// Tauscht zwei zufällig gewählte Elemente im Array.
    /// Kernunterschied zu BogoSort: kein kompletter Shuffle, nur 1 Swap pro Iteration.
    /// </summary>
    private static void SwapRandom(int[] arr)
    {
        int i = _rng.Next(0, arr.Length);
        int j = _rng.Next(0, arr.Length);

        // i == j ist erlaubt (kein-op), schadet aber nicht
        (arr[i], arr[j]) = (arr[j], arr[i]);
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
        for (int i = 0; i < arr.Length; i++)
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
        bool success = Sort(arr, out int swapCount, cts.Token); // out-Parameter empfangen
        sw.Stop();

        if (success)
            Console.WriteLine($"✔ Sortiert in: {sw.Elapsed.TotalMilliseconds:F2} ms | Swaps: {swapCount}");
        else
            Console.WriteLine($"✘ Timeout nach {sw.Elapsed.TotalSeconds:F2}s | Swaps: {swapCount}");
    }
}