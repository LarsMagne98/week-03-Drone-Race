namespace DroneDash.Shared;

public record RouteResponse(string Drone, int Checkpoints, string Sector);
public record WeatherResponse(string Condition, double DelayMultiplier, string Advisory);