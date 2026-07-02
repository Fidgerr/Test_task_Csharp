using System.Globalization;
using TrainSchedule.Core.Models;

namespace TrainSchedule.Core.Services;

public class ScheduleCalculationResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public List<ScheduleEntry> Entries { get; set; } = new();
}

public class ScheduleCalculator
{
    public const int DefaultStopTimeMinutes = 30;

    public ScheduleCalculationResult Calculate(List<StationData> stations, int stopTimeMinutes = DefaultStopTimeMinutes)
    {
        var result = new ScheduleCalculationResult();

        if (stations == null || stations.Count < 2)
        {
            result.Success = false;
            result.ErrorMessage = "At least 2 stations are required for schedule calculation.";
            return result;
        }

        DateTime? currentTime = null;

        for (int i = 0; i < stations.Count; i++)
        {
            var station = stations[i];

            if (i == 0)
            {
                if (!DateTime.TryParseExact(station.DepartureTime, "HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime arrivalTime))
                {
                    result.Success = false;
                    result.ErrorMessage = $"Invalid time format at station '{station.Name}'. Expected HH:mm.";
                    return result;
                }

                DateTime departureTime = arrivalTime.AddMinutes(stopTimeMinutes);
                currentTime = departureTime;

                result.Entries.Add(new ScheduleEntry
                {
                    Order = i + 1,
                    StationName = station.Name,
                    ArrivalTime = arrivalTime.ToString("HH:mm"),
                    DepartureTime = departureTime.ToString("HH:mm"),
                    TravelTimeDisplay = "-",
                    StopTimeDisplay = $"{stopTimeMinutes} мин"
                });
            }
            else
            {
                if (!station.TravelTime.HasValue)
                {
                    result.Success = false;
                    result.ErrorMessage = $"Travel time not specified for station '{station.Name}'.";
                    return result;
                }

                DateTime arrivalTime = currentTime!.Value.AddMinutes(station.TravelTime.Value);

                if (i < stations.Count - 1)
                {
                    DateTime departureTime = arrivalTime.AddMinutes(stopTimeMinutes);
                    currentTime = departureTime;

                    result.Entries.Add(new ScheduleEntry
                    {
                        Order = i + 1,
                        StationName = station.Name,
                        ArrivalTime = arrivalTime.ToString("HH:mm"),
                        DepartureTime = departureTime.ToString("HH:mm"),
                        TravelTimeDisplay = $"{station.TravelTime} мин",
                        StopTimeDisplay = $"{stopTimeMinutes} мин"
                    });
                }
                else
                {
                    result.Entries.Add(new ScheduleEntry
                    {
                        Order = i + 1,
                        StationName = station.Name,
                        ArrivalTime = arrivalTime.ToString("HH:mm"),
                        DepartureTime = "Конечная",
                        TravelTimeDisplay = $"{station.TravelTime} мин",
                        StopTimeDisplay = "-"
                    });
                }
            }
        }

        result.Success = true;
        return result;
    }
}
