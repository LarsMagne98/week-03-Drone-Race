namespace DroneDash.Shared;

public record DroneModel
{
    public string Name { get; init; }
    public int MaxCheckpoints { get; init; }
    public int DelayMs { get; init; }

    public DroneModel(string name, int maxCheckpoints, int delayMs)
    {
        Name = name;
        MaxCheckpoints = maxCheckpoints;
        DelayMs = delayMs;
    }
}