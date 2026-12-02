using System.Diagnostics;
using System.Net.Http.Json;
using DroneDash.Shared;

namespace DroneDash.App.Services;

public class ControlTowerClient
{
    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5050"),
        Timeout = TimeSpan.FromMilliseconds(2500)
    };

    public async Task RunAsync()
    {
        Console.WriteLine("\n--- Starter Del C: Control Tower API (Trykk 'C' når som helst for å avbryte) ---\n");

        using var cts = new CancellationTokenSource();

        _ = Task.Run(() =>
        {
            while (!cts.IsCancellationRequested)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.C)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("\n[AVBRUDD] Operatør avbrøt oppdraget!");
                    Console.ResetColor();
                    cts.Cancel();
                }
                Thread.Sleep(50);
            }
        });

        string[] droneNames = ["Alpha-1", "Beta-2", "Gamma-3"];

        try
        {
            var sw = Stopwatch.StartNew();
            Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | Kontakter kontrolltårnet parallelt...");

            Task<WeatherResponse?> weatherTask = FetchWithLoggingAsync<WeatherResponse>("/weather", cts.Token);
            List<Task<RouteResponse?>> routeTasks = droneNames
                .Select(name => FetchWithLoggingAsync<RouteResponse>($"/route?drone={Uri.EscapeDataString(name)}", cts.Token))
                .ToList();

            await Task.WhenAll(routeTasks.Cast<Task>().Append(weatherTask));
            sw.Stop();

            WeatherResponse weather = await weatherTask ?? throw new InvalidOperationException("Tomt værsvar fra tårnet.");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nAll telemetri mottatt på {sw.ElapsedMilliseconds} ms!");
            Console.WriteLine($"Værmelding: {weather.Condition.ToUpper()} ({weather.Advisory})\n");
            Console.ResetColor();

            int baseDelayMs = 350;
            int adjustedDelay = (int)(baseDelayMs * weather.DelayMultiplier);

            var activeDrones = new List<(DroneModel Drone, string Sector)>();
            foreach (var task in routeTasks)
            {
                RouteResponse route = await task ?? throw new InvalidOperationException("Tom rutedata fra tårnet.");
                var drone = new DroneModel(route.Drone, route.Checkpoints, adjustedDelay);
                activeDrones.Add((drone, route.Sector));
            }

            await Task.WhenAll(activeDrones.Select(d => FlyDroneAsync(d.Drone, d.Sector, cts.Token)));

            Console.WriteLine("\n--- Alle droner har fullført oppdraget under kontrolltårnets ledelse! ---");
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            Console.WriteLine("Oppdraget ble trygt avbrutt av bruker.");
        }
        catch (TaskCanceledException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[TIMEOUT] Kontrolltårnet brukte for lang tid på å svare (> 2.5s).");
            Console.ResetColor();
        }
        catch (HttpRequestException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[NETTVERKSFEIL] Fikk ikke kontakt med kontrolltårnet. Husk å starte DroneDash.ControlTower først! ({ex.Message})");
            Console.ResetColor();
        }
        finally
        {
            if (!cts.IsCancellationRequested) cts.Cancel();
        }
    }

    private async Task<T?> FetchWithLoggingAsync<T>(string endpoint, CancellationToken token)
    {
        Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | [HTTP START] GET {endpoint}");
        T? result = await _httpClient.GetFromJsonAsync<T>(endpoint, token);
        Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | [HTTP FERDIG] GET {endpoint}");
        return result;
    }

    private async Task FlyDroneAsync(DroneModel drone, string sector, CancellationToken token)
    {
        Console.WriteLine($"[{drone.Name}] Tar av mot {sector} ({drone.MaxCheckpoints} checkpoints, {drone.DelayMs}ms/steg)");

        for (int cp = 1; cp <= drone.MaxCheckpoints; cp++)
        {
            await Task.Delay(drone.DelayMs, token);
            Console.WriteLine($"[{drone.Name}] ({sector}) passerte checkpoint {cp}/{drone.MaxCheckpoints}");
        }

        Console.WriteLine($"[{drone.Name}] Landet trygt!");
    }
}