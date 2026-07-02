namespace TrainSchedule.Core.Models;

public class RouteData
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<StationData> Stations { get; set; } = new();
}
