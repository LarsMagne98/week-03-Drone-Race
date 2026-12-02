using System.Net;
using System.Text;
using System.Text.Json;
using DroneDash.Shared;

const string url = "http://localhost:5050/";
using var listener = new HttpListener();
listener.Prefixes.Add(url);
listener.Start();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"=== KONTROLLTÅRN AKTIVT på {url} ===");
Console.WriteLine("Endepunkter: /weather og /route?drone=<Navn>");
Console.WriteLine("Trykk Ctrl+C for å stoppe tårnet.\n");
Console.ResetColor();

while (listener.IsListening)
{
    try
    {
        var context = await listener.GetContextAsync();

        _ = HandleRequestAsync(context);
    }
    catch (HttpListenerException)
    {
        break;
    }
}

static async Task HandleRequestAsync(HttpListenerContext context)
{
    string rawUrl = context.Request.RawUrl ?? "/";
    string path = context.Request.Url?.AbsolutePath.ToLowerInvariant() ?? "";
    int simulatedLatency = Random.Shared.Next(300, 1000);

    Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | [INN] {context.Request.HttpMethod} {rawUrl} (simulerer {simulatedLatency}ms latens)");

    await Task.Delay(simulatedLatency);

    int statusCode = 200;
    object responsePayload;

    switch (path)
    {
        case "/weather":
            var conditions = new[]
            {
                new WeatherResponse("clear", 1.0, "Sikt god, normal hastighet."),
                new WeatherResponse("wind",  1.5, "Kraftig sidevind, +50% flytid."),
                new WeatherResponse("storm", 2.2, "Uvær i sektoren! +120% forsinkelse.")
            };
            responsePayload = conditions[Random.Shared.Next(conditions.Length)];
            break;

        case "/route":
            string? droneName = context.Request.QueryString["drone"];
            if (string.IsNullOrWhiteSpace(droneName))
            {
                statusCode = 400;
                responsePayload = new { error = "Mangler query-parameter: ?drone=<Navn>" };
            }
            else
            {
                int checkpoints = droneName.StartsWith("Alpha", StringComparison.OrdinalIgnoreCase) ? 4 : 6;
                string sector = droneName.StartsWith("Alpha", StringComparison.OrdinalIgnoreCase) ? "Nord-Sektor" : "Havne-Sektor";
                responsePayload = new RouteResponse(droneName, checkpoints, sector);
            }
            break;

        default:
            statusCode = 404;
            responsePayload = new { error = $"Ukjent endepunkt: {path}" };
            break;
    }

    string json = JsonSerializer.Serialize(responsePayload);
    byte[] buffer = Encoding.UTF8.GetBytes(json);

    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/json; charset=utf-8";
    context.Response.ContentLength64 = buffer.Length;

    await context.Response.OutputStream.WriteAsync(buffer);
    context.Response.Close();

    Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | [UT]  {statusCode} for {rawUrl}");
}