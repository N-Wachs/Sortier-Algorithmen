using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Diagnostics;

public class VibeSort
{
    // Ollama läuft standardmäßig auf Port 11434
    private static readonly HttpClient _http = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:11434"),
        Timeout = TimeSpan.FromSeconds(60) // LLM kann etwas brauchen
    };

    private const string Model = "gpt-oss:20b-cloud";

    /// <summary>
    /// Sortiert ein Array via VibeSort – das LLM entscheidet die Reihenfolge.
    /// Gibt null zurück wenn das LLM keine verwertbare Antwort liefert.
    /// </summary>
    public static async Task<int[]?> Sort(int[] arr)
    {
        // Prompt: LLM bekommt das Array und soll NUR die sortierte Reihenfolge zurückgeben
        string prompt = $"""
            Du bist ein Sorting-Algorithmus der nach "Vibe" sortiert.
            Sortiere folgendes Array nach deinem Gefühl – nicht zwingend numerisch.
            Gib NUR die Zahlen zurück, kommagetrennt, keine Erklärung, kein Text drumherum.
            
            Array: {string.Join(", ", arr)}
            """;

        // Ollama API Request Body
        var requestBody = new
        {
            model = Model,
            prompt = prompt,
            stream = false // Komplette Antwort auf einmal, kein Streaming
        };

        string json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _http.PostAsync("/api/generate", content);
        response.EnsureSuccessStatusCode();

        string responseJson = await response.Content.ReadAsStringAsync();

        // Ollama gibt { "response": "...", ... } zurück
        var parsed = JsonSerializer.Deserialize<OllamaResponse>(responseJson);
        string? rawText = parsed?.Response?.Trim();

        if (string.IsNullOrEmpty(rawText))
            return null;

        // Antwort parsen: "3, 1, 5, 2" → int[]
        return ParseIntArray(rawText);
    }

    private static bool IsNumericallyCorrect(int[] original, int[] sorted)
    {
        // Prüft: gleiche Elemente + aufsteigend sortiert
        int[] expected = (int[])original.Clone();
        Array.Sort(expected);
        return expected.SequenceEqual(sorted);
    }

    /// <summary>
    /// Parst eine kommagetrennte Zahlenfolge zu int[].
    /// Gibt null zurück wenn Parsing fehlschlägt.
    /// </summary>
    private static int[]? ParseIntArray(string input)
    {
        try
        {
            string[] parts = input.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            int[] result = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
                result[i] = int.Parse(parts[i]);

            return result;
        }
        catch
        {
            // LLM hat sich nicht an das Format gehalten
            return null;
        }
    }

    /// <summary>
    /// Führt den VibeSort-Test für eine bestimmte Array-Größe durch.
    /// </summary>
    public static async Task RunTest(int size)
    {
        int[] arr = GenerateRandomArray(size);

        Console.WriteLine($"\n--- Test: {size} Elemente ---");

        Stopwatch sw = Stopwatch.StartNew();
        int[]? result = await Sort(arr);
        sw.Stop();

        string correctness = IsNumericallyCorrect(arr, result ?? [0]) ? "Korrekt:" : "Falsch:";

        if (result != null)
            Console.WriteLine($"Output: {correctness}");
        else
            Console.WriteLine("LLM hat kein verwertbares Format geliefert");

        Console.WriteLine($"Dauer:  {sw.Elapsed.TotalMilliseconds:F2} ms");
    }

    private static int[] GenerateRandomArray(int size)
    {
        Random rng = new Random();
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rng.Next(1, 100);
        return arr;
    }

    // DTO für die Ollama API Antwort
    private class OllamaResponse
    {
        [JsonPropertyName("response")]
        public string? Response { get; set; }
    }
}