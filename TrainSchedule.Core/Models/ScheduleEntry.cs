namespace TrainSchedule.Core.Models;

public class ScheduleEntry
{
    public int Order { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string ArrivalTime { get; set; } = string.Empty;
    public string DepartureTime { get; set; } = string.Empty;
    public string TravelTimeDisplay { get; set; } = string.Empty;
    public string StopTimeDisplay { get; set; } = string.Empty;
}
