using TrainSchedule.Core.Models;
using TrainSchedule.Core.Services;

namespace TrainSchedule.Tests;

public class RouteValidatorTests
{
    private readonly RouteValidator _validator = new();

    #region ValidateRouteName

    [Fact]
    public void ValidateRouteName_Null_ReturnsInvalid()
    {
        var result = _validator.ValidateRouteName(null);

        Assert.False(result.IsValid);
        Assert.Equal("Route name cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteName_Empty_ReturnsInvalid()
    {
        var result = _validator.ValidateRouteName("");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateRouteName_WhitespaceOnly_ReturnsInvalid()
    {
        var result = _validator.ValidateRouteName("   ");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidateRouteName_ValidName_ReturnsValid()
    {
        var result = _validator.ValidateRouteName("Moscow - SPb Express");

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteName_CyrillicName_ReturnsValid()
    {
        var result = _validator.ValidateRouteName("Москва - Санкт-Петербург");

        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateRouteForSave

    [Fact]
    public void ValidateRouteForSave_EmptyName_ReturnsInvalid()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };

        var result = _validator.ValidateRouteForSave("", stations);

        Assert.False(result.IsValid);
        Assert.Equal("Route name cannot be empty.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteForSave_NullStations_ReturnsInvalid()
    {
        var result = _validator.ValidateRouteForSave("Test Route", null);

        Assert.False(result.IsValid);
        Assert.Equal("A route must have at least 2 stations.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteForSave_EmptyStations_ReturnsInvalid()
    {
        var result = _validator.ValidateRouteForSave("Test Route", new List<StationData>());

        Assert.False(result.IsValid);
        Assert.Equal("A route must have at least 2 stations.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteForSave_OneStation_ReturnsInvalid()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" }
        };

        var result = _validator.ValidateRouteForSave("Test Route", stations);

        Assert.False(result.IsValid);
        Assert.Equal("A route must have at least 2 stations.", result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteForSave_ValidRouteAndStations_ReturnsValid()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };

        var result = _validator.ValidateRouteForSave("Moscow Express", stations);

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void ValidateRouteForSave_ManyStations_ReturnsValid()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "06:00" },
            new() { Name = "B", TravelTime = 30 },
            new() { Name = "C", TravelTime = 45 },
            new() { Name = "D", TravelTime = 20 },
            new() { Name = "E", TravelTime = 60 }
        };

        var result = _validator.ValidateRouteForSave("Long Route", stations);

        Assert.True(result.IsValid);
    }

    #endregion
}
