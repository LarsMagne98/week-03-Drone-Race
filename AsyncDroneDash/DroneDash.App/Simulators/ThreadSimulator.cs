using DroneDash.Shared;

namespace DroneDash.App.Simulators;

public class ThreadSimulator
{
    public void Run()
    {
        int mainThreadId = Environment.CurrentManagedThreadId;
        Console.WriteLine($"--- Starter Del A: Thread Race (Hovedtråd #{mainThreadId}) ---\n");

        var drones = new List<(DroneModel Drone, ConsoleColor Color)>
        {
            (new DroneModel("Alpha-1", maxCheckpoints: 5, delayMs: 400), ConsoleColor.Blue),
            (new DroneModel("Beta-2",  maxCheckpoints: 5, delayMs: 250), ConsoleColor.Yellow),
            (new DroneModel("Gamma-3", maxCheckpoints: 5, delayMs: 600), ConsoleColor.Green)
        };

        var threads = new List<Thread>();
        foreach (var item in drones)
        {
            var thread = new Thread(() => FlyDroneSync(item.Drone, item.Color));
            threads.Add(thread);
        }

        foreach (var thread in threads)
        {
            thread.Start();
        }

        foreach (var thread in threads)
        {
            thread.Join();
        }

        Console.ResetColor();
        Console.WriteLine($"\n--- Alle droner ferdige! (Hovedtråd #{mainThreadId} avslutter Del A) ---");
    }

    private void FlyDroneSync(DroneModel drone, ConsoleColor color)
    {
        int threadId = Environment.CurrentManagedThreadId;
        LogWithColor($"[{drone.Name}] (Tråd #{threadId}) TAR AV! Mål: {drone.MaxCheckpoints} checkpoints.", color);

        for (int checkpoint = 1; checkpoint <= drone.MaxCheckpoints; checkpoint++)
        {
            Thread.Sleep(drone.DelayMs);
            LogWithColor($"[{drone.Name}] (Tråd #{threadId}) passerte checkpoint {checkpoint}/{drone.MaxCheckpoints}", color);
        }

        LogWithColor($"[{drone.Name}] (Tråd #{threadId}) LANDET! Oppdrag fullført.", color);
    }

    private void LogWithColor(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {message}");
        Console.ResetColor();
    }
}