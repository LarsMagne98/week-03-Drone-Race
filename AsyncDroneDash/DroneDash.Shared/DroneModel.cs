namespace DroneDash.Shared;

public record DroneModel
{
    public string Name { get; init; }
    public int MaxCheckpoints { get; init; }
    public int DelayMs { get; init; }

    public DroneModel(string name, int maxCheckpoints, int delayMs)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Drone må ha et navn.", nameof(name));
        if (maxCheckpoints <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCheckpoints), "MaxCheckpoints må være større enn 0.");
        if (delayMs < 0)
            throw new ArgumentOutOfRangeException(nameof(delayMs), "DelayMs kan ikke være negativ.");

        Name = name;
        MaxCheckpoints = maxCheckpoints;
        DelayMs = delayMs;
    }
}