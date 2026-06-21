using System.Diagnostics;
using System.Net.Http.Headers;

string baseUrl = GetArgumentValue(args, "--base-url") ?? "http://localhost:5194/";
string[] endpoints =
{
    "api/Health",
    "api/Categories",
    "api/Products?categoryId=1",
    "api/Products?categoryId=2",
    "api/Products?categoryId=3"
};

if (!baseUrl.EndsWith("/", StringComparison.Ordinal))
    baseUrl += "/";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl),
    Timeout = TimeSpan.FromSeconds(30)
};

httpClient.DefaultRequestHeaders.Accept.Clear();
httpClient.DefaultRequestHeaders.Accept.Add(
    new MediaTypeWithQualityHeaderValue("application/json"));

Console.WriteLine($"Base URL: {baseUrl}");
Console.WriteLine();

foreach (string endpoint in endpoints)
{
    await CheckEndpointAsync(httpClient, endpoint);
}

static async Task CheckEndpointAsync(HttpClient httpClient, string endpoint)
{
    var stopwatch = Stopwatch.StartNew();

    try
    {
        using HttpResponseMessage response =
            await httpClient.GetAsync(
                endpoint,
                HttpCompletionOption.ResponseHeadersRead);

        string content =
            await response.Content.ReadAsStringAsync();

        stopwatch.Stop();

        Console.WriteLine($"{endpoint}");
        Console.WriteLine($"  Status: {(int)response.StatusCode} {response.ReasonPhrase}");
        Console.WriteLine($"  Time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"  Length: {content.Length} chars");
        Console.WriteLine($"  Preview: {Preview(content)}");
    }
    catch (Exception ex)
    {
        stopwatch.Stop();

        Console.WriteLine($"{endpoint}");
        Console.WriteLine($"  Error: {ex.GetType().Name}: {ex.Message}");
        Console.WriteLine($"  Time: {stopwatch.ElapsedMilliseconds} ms");
    }

    Console.WriteLine();
}

static string Preview(string content)
{
    if (string.IsNullOrWhiteSpace(content))
        return "<empty>";

    string normalized =
        content
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();

    return normalized.Length <= 220
        ? normalized
        : normalized.Substring(0, 220) + "...";
}

static string? GetArgumentValue(string[] args, string name)
{
    for (int index = 0; index < args.Length - 1; index++)
    {
        if (string.Equals(args[index], name, StringComparison.OrdinalIgnoreCase))
            return args[index + 1];
    }

    return null;
}
