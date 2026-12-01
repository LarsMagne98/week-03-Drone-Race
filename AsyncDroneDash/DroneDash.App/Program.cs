using DroneDash.App.Simulators;

var threadSimulator = new ThreadSimulator();
var asyncSimulator = new AsyncSimulator();

while (true)
{
    Console.WriteLine("\n=== ASYNC DRONE DASH ===");
    Console.WriteLine("1. Del A - Thread Race (Thread + Join)");
    Console.WriteLine("2. Del B - Async Orchestration (Normal flyvning)");
    Console.WriteLine("3. Del B - Async Orchestration (Simuler motorfeil)");
    Console.WriteLine("0. Avslutt");
    Console.Write("Velg alternativ: ");

    string? choice = Console.ReadLine();

    switch (choice)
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
        case "0":
            return;
        default:
            Console.WriteLine("Ugyldig valg, prøv igjen.");
            break;
    }
}