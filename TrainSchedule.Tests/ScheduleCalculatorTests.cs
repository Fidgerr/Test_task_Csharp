using TrainSchedule.Core.Models;
using TrainSchedule.Core.Services;

namespace TrainSchedule.Tests;

public class ScheduleCalculatorTests
{
    private readonly ScheduleCalculator _calculator = new();

    [Fact]
    public void Calculate_WithNullStations_ReturnsError()
    {
        var result = _calculator.Calculate(null!);

        Assert.False(result.Success);
        Assert.Equal("At least 2 stations are required for schedule calculation.", result.ErrorMessage);
        Assert.Empty(result.Entries);
    }

    [Fact]
    public void Calculate_WithEmptyList_ReturnsError()
    {
        var result = _calculator.Calculate(new List<StationData>());

        Assert.False(result.Success);
        Assert.Equal("At least 2 stations are required for schedule calculation.", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_WithOneStation_ReturnsError()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Station A", DepartureTime = "08:00" }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
        Assert.Equal("At least 2 stations are required for schedule calculation.", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_WithInvalidFirstStationTime_ReturnsError()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Station A", DepartureTime = "invalid" },
            new() { Name = "Station B", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
        Assert.Contains("Invalid time format at station 'Station A'", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_WithNullDepartureTimeOnFirstStation_ReturnsError()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Station A", DepartureTime = null },
            new() { Name = "Station B", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
        Assert.Contains("Invalid time format at station 'Station A'", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_WithMissingTravelTimeOnMiddleStation_ReturnsError()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Station A", DepartureTime = "08:00" },
            new() { Name = "Station B", TravelTime = null },
            new() { Name = "Station C", TravelTime = 30 }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
        Assert.Contains("Travel time not specified for station 'Station B'", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_TwoStations_Success()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Moscow", DepartureTime = "08:00" },
            new() { Name = "Saint Petersburg", TravelTime = 240 }
        };

        var result = _calculator.Calculate(stations);

        Assert.True(result.Success);
        Assert.Null(result.ErrorMessage);
        Assert.Equal(2, result.Entries.Count);

        // First station: arrival 08:00, departure 08:30 (30 min stop)
        Assert.Equal("Moscow", result.Entries[0].StationName);
        Assert.Equal("08:00", result.Entries[0].ArrivalTime);
        Assert.Equal("08:30", result.Entries[0].DepartureTime);
        Assert.Equal("-", result.Entries[0].TravelTimeDisplay);
        Assert.Equal("30 мин", result.Entries[0].StopTimeDisplay);

        // Last station: arrival 12:30 (08:30 + 240 min), terminal
        Assert.Equal("Saint Petersburg", result.Entries[1].StationName);
        Assert.Equal("12:30", result.Entries[1].ArrivalTime);
        Assert.Equal("Конечная", result.Entries[1].DepartureTime);
        Assert.Equal("240 мин", result.Entries[1].TravelTimeDisplay);
        Assert.Equal("-", result.Entries[1].StopTimeDisplay);
    }

    [Fact]
    public void Calculate_ThreeStations_MiddleStationHasStopTime()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "10:00" },
            new() { Name = "B", TravelTime = 60 },
            new() { Name = "C", TravelTime = 45 }
        };

        var result = _calculator.Calculate(stations);

        Assert.True(result.Success);
        Assert.Equal(3, result.Entries.Count);

        // Station A: arrival 10:00, departure 10:30
        Assert.Equal("A", result.Entries[0].StationName);
        Assert.Equal("10:00", result.Entries[0].ArrivalTime);
        Assert.Equal("10:30", result.Entries[0].DepartureTime);
        Assert.Equal(1, result.Entries[0].Order);

        // Station B: arrival 11:30 (10:30 + 60), departure 12:00 (11:30 + 30)
        Assert.Equal("B", result.Entries[1].StationName);
        Assert.Equal("11:30", result.Entries[1].ArrivalTime);
        Assert.Equal("12:00", result.Entries[1].DepartureTime);
        Assert.Equal("60 мин", result.Entries[1].TravelTimeDisplay);
        Assert.Equal("30 мин", result.Entries[1].StopTimeDisplay);
        Assert.Equal(2, result.Entries[1].Order);

        // Station C: arrival 12:45 (12:00 + 45), terminal
        Assert.Equal("C", result.Entries[2].StationName);
        Assert.Equal("12:45", result.Entries[2].ArrivalTime);
        Assert.Equal("Конечная", result.Entries[2].DepartureTime);
        Assert.Equal("45 мин", result.Entries[2].TravelTimeDisplay);
        Assert.Equal("-", result.Entries[2].StopTimeDisplay);
        Assert.Equal(3, result.Entries[2].Order);
    }

    [Fact]
    public void Calculate_WithCustomStopTime_UsesCustomValue()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations, stopTimeMinutes: 15);

        Assert.True(result.Success);
        // Station A: departure = 08:00 + 15 = 08:15
        Assert.Equal("08:15", result.Entries[0].DepartureTime);
        Assert.Equal("15 мин", result.Entries[0].StopTimeDisplay);

        // Station B: arrival = 08:15 + 60 = 09:15
        Assert.Equal("09:15", result.Entries[1].ArrivalTime);
    }

    [Fact]
    public void Calculate_MidnightCrossover_HandlesCorrectly()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "23:00" },
            new() { Name = "B", TravelTime = 120 }
        };

        var result = _calculator.Calculate(stations);

        Assert.True(result.Success);
        // Station A: departure = 23:30
        Assert.Equal("23:30", result.Entries[0].DepartureTime);
        // Station B: arrival = 23:30 + 120 min = 01:30 next day
        Assert.Equal("01:30", result.Entries[1].ArrivalTime);
    }

    [Fact]
    public void Calculate_FiveStations_AllEntriesCorrect()
    {
        var stations = new List<StationData>
        {
            new() { Name = "S1", DepartureTime = "06:00" },
            new() { Name = "S2", TravelTime = 30 },
            new() { Name = "S3", TravelTime = 45 },
            new() { Name = "S4", TravelTime = 20 },
            new() { Name = "S5", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations);

        Assert.True(result.Success);
        Assert.Equal(5, result.Entries.Count);

        // Verify all orders are sequential
        for (int i = 0; i < result.Entries.Count; i++)
        {
            Assert.Equal(i + 1, result.Entries[i].Order);
        }

        // Only last station should be "Конечная"
        for (int i = 0; i < result.Entries.Count - 1; i++)
        {
            Assert.NotEqual("Конечная", result.Entries[i].DepartureTime);
        }
        Assert.Equal("Конечная", result.Entries[4].DepartureTime);

        // First station has "-" travel time
        Assert.Equal("-", result.Entries[0].TravelTimeDisplay);

        // Last station has "-" stop time
        Assert.Equal("-", result.Entries[4].StopTimeDisplay);
    }

    [Fact]
    public void Calculate_InvalidTimeFormat_24Hour_ReturnsError()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "25:00" },
            new() { Name = "B", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
        Assert.Contains("Invalid time format", result.ErrorMessage);
    }

    [Fact]
    public void Calculate_TimeFormat_12HourNotAccepted()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "8:00 AM" },
            new() { Name = "B", TravelTime = 60 }
        };

        var result = _calculator.Calculate(stations);

        Assert.False(result.Success);
    }

    [Fact]
    public void Calculate_ZeroStopTime_NoDepartureDelay()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "10:00" },
            new() { Name = "B", TravelTime = 30 },
            new() { Name = "C", TravelTime = 20 }
        };

        var result = _calculator.Calculate(stations, stopTimeMinutes: 0);

        Assert.True(result.Success);
        // A: arrival 10:00, departure 10:00 (0 stop)
        Assert.Equal("10:00", result.Entries[0].ArrivalTime);
        Assert.Equal("10:00", result.Entries[0].DepartureTime);

        // B: arrival 10:30 (10:00 + 30), departure 10:30 (0 stop)
        Assert.Equal("10:30", result.Entries[1].ArrivalTime);
        Assert.Equal("10:30", result.Entries[1].DepartureTime);

        // C: arrival 10:50 (10:30 + 20)
        Assert.Equal("10:50", result.Entries[2].ArrivalTime);
    }

    [Fact]
    public void DefaultStopTimeMinutes_Is30()
    {
        Assert.Equal(30, ScheduleCalculator.DefaultStopTimeMinutes);
    }
}
