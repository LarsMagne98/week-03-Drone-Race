using DroneDash.App.Services;
using DroneDash.App.Simulators;

var threadSimulator = new ThreadSimulator();
var asyncSimulator = new AsyncSimulator();
var controlTowerClient = new ControlTowerClient();

while (true)
{
    Console.WriteLine("\n=== ASYNC DRONE DASH ===");
    Console.WriteLine("1. Del A - Thread Race (Thread + Join)");
    Console.WriteLine("2. Del B - Async Orchestration (Normal)");
    Console.WriteLine("3. Del B - Async Orchestration (Simuler motorfeil)");
    Console.WriteLine("4. Del C - Control Tower API (HttpClient + HttpListener)");
    Console.WriteLine("0. Avslutt");
    Console.Write("Velg alternativ: ");

    switch (Console.ReadLine())
    {
        case "1":
            threadSimulator.Run();
            break;
        case "2":
            await asyncSimulator.RunAsync(simulateError: false);
            break;
        case "3":
            await asyncSimulator.RunAsync(simulateError: true);
            break;
        case "4":
            await controlTowerClient.RunAsync();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Ugyldig valg, prøv igjen.");
            break;
    }
}