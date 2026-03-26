using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

public class MAIN
{
    public static async Task Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Sorting Algorithm Battle ===");

            Console.Write("Gib die Anzahl der Array-Elemente ein (z.B. 100): ");
            if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0) size = 100;

            Console.Write("Gib die groesste generierbare Zahl (Maximum) im Array ein (z.B. 1000): ");
            if (!int.TryParse(Console.ReadLine(), out int maxNum) || maxNum <= 0) maxNum = 1000;

            Console.WriteLine("\nVerfuegbare Algorithmen:");
            string[] algos = {
                "ThanosSort", "RadixSort", "QuickSort", "PancakeSort", "BozoSort",
                "BogoSort", "VibeSort", "SleepSort", "MergeSort", "GnomeSort",
                "CocktailShakerSort", "BubbleSort"
            };

            for (int i = 0; i < algos.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {algos[i]}");
            }

            Console.Write("\nWaehle Algorithmus 1 (Nummer): ");
            int.TryParse(Console.ReadLine(), out int a1);
            Console.Write("Waehle Algorithmus 2 (Nummer): ");
            int.TryParse(Console.ReadLine(), out int a2);

            if (a1 < 1 || a1 > algos.Length || a2 < 1 || a2 > algos.Length)
            {
                Console.WriteLine("Ungueltige Auswahl!");
                await Task.Delay(2000);
                continue;
            }

            int[] baseArray = GenerateArray(size, maxNum);

            Console.WriteLine($"\nStarte Battle: {algos[a1-1]} vs {algos[a2-1]} mit {size} Elementen (Max: {maxNum})...");

            var result1 = await RunAlgorithm(algos[a1-1], (int[])baseArray.Clone());
            var result2 = await RunAlgorithm(algos[a2-1], (int[])baseArray.Clone());

            Console.WriteLine("\n=== ERGEBNISSE ===");
            Console.WriteLine($"{algos[a1-1]}: {result1.duration:F2} ms | Sortiert: {(result1.isSorted ? "Ja" : "Nein")} | Metriken: {result1.metrics}");
            Console.WriteLine($"{algos[a2-1]}: {result2.duration:F2} ms | Sortiert: {(result2.isSorted ? "Ja" : "Nein")} | Metriken: {result2.metrics}");

            if (result1.isSorted && !result2.isSorted)
                Console.WriteLine($"\nGewinner: {algos[a1-1]} (Gegner hat falsch sortiert)!");
            else if (!result1.isSorted && result2.isSorted)
                Console.WriteLine($"\nGewinner: {algos[a2-1]} (Gegner hat falsch sortiert)!");
            else if (!result1.isSorted && !result2.isSorted)
                Console.WriteLine("\nUnentschieden! (Beide haben falsch sortiert)");
            else if (result1.duration < result2.duration)
                Console.WriteLine($"\nGewinner: {algos[a1-1]}!");
            else if (result2.duration < result1.duration)
                Console.WriteLine($"\nGewinner: {algos[a2-1]}!");
            else
                Console.WriteLine("\nUnentschieden!");

            Console.WriteLine("\nDruecke Enter fuer einen neuen Battle oder 'q' zum Beenden.");
            if (Console.ReadLine()?.ToLower() == "q") break;
        }
    }

    private static int[] GenerateArray(int size, int maxNum)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
        {
            arr[i] = rng.Next(1, maxNum + 1);
        }
        return arr;
    }

    private static async Task<(double duration, string metrics, bool isSorted)> RunAlgorithm(string name, int[] arr)
    {
        Stopwatch sw = Stopwatch.StartNew();
        string metrics = "";
        bool isSorted = false;

        switch (name)
        {
            case "ThanosSort":
                int[] finalThanos = ThanosSort.Sort(arr, out int snapCount);
                sw.Stop();
                metrics = $"Snaps: {snapCount}, Ueberlebt: {finalThanos.Length}/{arr.Length}";
                isSorted = IsSorted(finalThanos);
                break;
            case "RadixSort":
                RadixSort.Sort(arr, out int passCount);
                sw.Stop();
                metrics = $"Passes: {passCount}";
                isSorted = IsSorted(arr);
                break;
            case "QuickSort":
                QuickSort.Sort(arr, out int qCmp);
                sw.Stop();
                metrics = $"Vergleiche: {qCmp}";
                isSorted = IsSorted(arr);
                break;
            case "PancakeSort":
                PancakeSort.Sort(arr, out int flips);
                sw.Stop();
                metrics = $"Flips: {flips}";
                isSorted = IsSorted(arr);
                break;
            case "BozoSort":
                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5))) // Timeout falls zu langsam
                {
                    bool bSuccess = BozoSort.Sort(arr, out int bSwaps, cts.Token);
                    sw.Stop();
                    metrics = bSuccess ? $"Swaps: {bSwaps}" : $"TIMEOUT (5s), Swaps: {bSwaps}";
                    isSorted = IsSorted(arr);
                }
                break;
            case "BogoSort":
                using (var cts2 = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    bool bgoSuccess = BogoSort.Sort(arr, out int bgoShuffles, cts2.Token);
                    sw.Stop();
                    metrics = bgoSuccess ? $"Shuffles: {bgoShuffles}" : $"TIMEOUT (5s), Shuffles: {bgoShuffles}";
                    isSorted = IsSorted(arr);
                }
                break;
            case "VibeSort":
                var vResult = await VibeSort.Sort(arr);
                sw.Stop();
                metrics = vResult != null ? "Vibe war gut (Ergebnis vorhanden)" : "LLM Parse Error (kein Output)";
                isSorted = vResult != null && IsSorted(vResult);
                break;
            case "SleepSort":
                int[] sResult = await SleepSort.Sort(arr, 1); // multiplierMs = 1 für Speed
                sw.Stop();
                metrics = "Keine speziellen Metriken";
                isSorted = IsSorted(sResult);
                break;
            case "MergeSort":
                MergeSort.Sort(arr, out int mCmp);
                sw.Stop();
                metrics = $"Vergleiche: {mCmp}";
                isSorted = IsSorted(arr);
                break;
            case "GnomeSort":
                GnomeSort.Sort(arr, out int gCmp, out int gSwaps);
                sw.Stop();
                metrics = $"Vergleiche: {gCmp}, Swaps: {gSwaps}";
                isSorted = IsSorted(arr);
                break;
            case "CocktailShakerSort":
                CocktailShakerSort.Sort(arr, out int cjCmp, out int cjSwaps);
                sw.Stop();
                metrics = $"Vergleiche: {cjCmp}, Swaps: {cjSwaps}";
                isSorted = IsSorted(arr);
                break;
            case "BubbleSort":
                BubbleSort.Sort(arr, out int bbCmp, out int bbSwaps);
                sw.Stop();
                metrics = $"Vergleiche: {bbCmp}, Swaps: {bbSwaps}";
                isSorted = IsSorted(arr);
                break;
        }

        if (sw.IsRunning) sw.Stop();
        return (sw.Elapsed.TotalMilliseconds, metrics, isSorted);
    }

    private static bool IsSorted(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            if (arr[i] > arr[i + 1])
                return false;
        }
        return true;
    }
}