using DroneDash.Shared;

namespace DroneDash.App.Simulators;

public class ThreadSimulator
{
    public void Run()
    {
        int mainThreadId = Environment.CurrentManagedThreadId;
        Console.WriteLine($"--- Starter Del A: Thread Race (Hovedtråd #{mainThreadId}) ---\n");

        var drones = new List<DroneModel>
        {
            new DroneModel("Alpha-1", maxCheckpoints: 5, delayMs: 400),
            new DroneModel("Beta-2",  maxCheckpoints: 5, delayMs: 250),
            new DroneModel("Gamma-3", maxCheckpoints: 5, delayMs: 600),
        };

        var threads = new List<Thread>();
        foreach (var item in drones)
        {
            var thread = new Thread(() => FlyDroneSync(item));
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

        Console.WriteLine($"\n--- Alle droner ferdige! (Hovedtråd #{mainThreadId} avslutter Del A) ---");
    }

    private void FlyDroneSync(DroneModel drone)
    {
        int threadId = Environment.CurrentManagedThreadId;
        LogWithColor($"[{drone.Name}] (Tråd #{threadId}) TAR AV! Mål: {drone.MaxCheckpoints} checkpoints.");

        for (int checkpoint = 1; checkpoint <= drone.MaxCheckpoints; checkpoint++)
        {
            Thread.Sleep(drone.DelayMs);
            LogWithColor($"[{drone.Name}] (Tråd #{threadId}) passerte checkpoint {checkpoint}/{drone.MaxCheckpoints}");
        }

        LogWithColor($"[{drone.Name}] (Tråd #{threadId}) LANDET! Oppdrag fullført.");
    }

    private void LogWithColor(string message)
    {
        Console.WriteLine($"{DateTime.Now:HH:mm:ss.fff} | {message}");
    }
}