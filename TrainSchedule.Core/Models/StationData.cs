namespace TrainSchedule.Core.Models;

public class StationData
{
    public string Name { get; set; } = string.Empty;
    public string? DepartureTime { get; set; }
    public int? TravelTime { get; set; }
}
