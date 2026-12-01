using DroneDash.App.Simulators;

var threadSimulator = new ThreadSimulator();

while (true)
{
    Console.WriteLine("\n=== ASYNC DRONE DASH ===");
    Console.WriteLine("1. Del A - Thread Race (Thread + Join)");
    Console.WriteLine("0. Avslutt");
    Console.Write("Velg alternativ: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            threadSimulator.Run();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Ugyldig valg, prøv igjen.");
            break;
    }
}