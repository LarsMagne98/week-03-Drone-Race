using DroneDash.Shared;

namespace DroneDash.App.Simulators;

public class AsyncSimulator
{
    public async Task RunAsync(bool simulateError = false)
    {
        Console.WriteLine($"\n--- Starter Del B: Async Orchestration (Feilsimulering: {(simulateError ? "PÅ" : "AV")}) ---\n");

        var drones = new List<(DroneModel Drone, ConsoleColor Color, int? FailAt)>
        {
           (new DroneModel("Alpha-1", maxCheckpoints: 5, delayMs: 400), ConsoleColor.Green, null),
           (new DroneModel("Beta-2", maxCheckpoints: 5, delayMs: 250), ConsoleColor.Yellow, simulateError ? 3 : null),
           (new DroneModel("Charlie-3", maxCheckpoints: 5, delayMs: 600), ConsoleColor.Blue, null)
        };

        List<Task> flightTasks = drones.Select(d => FlyDroneAsync(d.Drone, d.Color, d.FailAt)).ToList();

        Task allFlights = Task.WhenAll(flightTasks);

        try
        {
            await allFlights;

            Console.ResetColor();
            Console.WriteLine("\n--- Alle droner ferdige uten feil! ---");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ORKESTRATOR FEILMELDING]: En drone krasjet -> {ex.Message}");

            if (allFlights.Exception is { InnerExceptions.Count: > 1 })
            {
                Console.WriteLine($"Totalt antall feil: {allFlights.Exception.InnerExceptions.Count}");
            }
            Console.ResetColor();
        }
    }

    private async Task FlyDroneAsync(DroneModel drone, ConsoleColor color, int? failAtCheckpoint = null)
    {
        LogWithColor($"[{drone.Name}] (Tråd #{Environment.CurrentManagedThreadId}) TAR AV! Mål: {drone.MaxCheckpoints} checkpoints.", color);

        for (int checkpoint = 1; checkpoint <= drone.MaxCheckpoints; checkpoint++)
        {
            await Task.Delay(drone.DelayMs);

            if (failAtCheckpoint.HasValue && checkpoint == failAtCheckpoint.Value)
            {
                throw new InvalidOperationException($"KRITISK MOTORFEIL på {drone.Name} ved checkpoint {checkpoint}!");
            }

            LogWithColor($"[{drone.Name}] (Tråd #{Environment.CurrentManagedThreadId}) passerte checkpoint {checkpoint}/{drone.MaxCheckpoints}", color);
        }
        LogWithColor($"[{drone.Name}] (Tråd #{Environment.CurrentManagedThreadId}) LANDET! Oppdrag fullført.", color);
    }

    private void LogWithColor(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {message}");
        Console.ResetColor();
    }
}