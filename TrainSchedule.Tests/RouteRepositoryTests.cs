using TrainSchedule.Core.Models;
using TrainSchedule.Core.Services;

namespace TrainSchedule.Tests;

public class RouteRepositoryTests : IDisposable
{
    private readonly RouteRepository _repository;
    private const string ConnectionString = "Data Source=:memory:";

    public RouteRepositoryTests()
    {
        // Use a file-based DB for tests because in-memory DBs are per-connection
        var dbPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.db");
        _repository = new RouteRepository($"Data Source={dbPath}");
        _repository.CreateTables();
    }

    public void Dispose()
    {
        _repository.Dispose();
    }

    #region CreateTables

    [Fact]
    public void CreateTables_DoesNotThrow()
    {
        // CreateTables is called in constructor, calling again should not fail (IF NOT EXISTS)
        _repository.CreateTables();
    }

    #endregion

    #region GetAllRoutes

    [Fact]
    public void GetAllRoutes_EmptyDatabase_ReturnsEmptyList()
    {
        var routes = _repository.GetAllRoutes();

        Assert.NotNull(routes);
        Assert.Empty(routes);
    }

    [Fact]
    public void GetAllRoutes_AfterInsert_ReturnsRoutes()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        _repository.SaveRoute("Test Route", stations);

        var routes = _repository.GetAllRoutes();

        Assert.Single(routes);
        Assert.Equal("Test Route", routes[0].Name);
    }

    [Fact]
    public void GetAllRoutes_MultipleRoutes_ReturnsAllOrderedByIdDesc()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };

        _repository.SaveRoute("Route 1", stations);
        _repository.SaveRoute("Route 2", stations);
        _repository.SaveRoute("Route 3", stations);

        var routes = _repository.GetAllRoutes();

        Assert.Equal(3, routes.Count);
        Assert.Equal("Route 3", routes[0].Name); // Most recent first
        Assert.Equal("Route 2", routes[1].Name);
        Assert.Equal("Route 1", routes[2].Name);
    }

    #endregion

    #region GetRouteById

    [Fact]
    public void GetRouteById_NonExistent_ReturnsNull()
    {
        var route = _repository.GetRouteById(999);

        Assert.Null(route);
    }

    [Fact]
    public void GetRouteById_ExistingRoute_ReturnsRouteWithStations()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Moscow", DepartureTime = "08:00" },
            new() { Name = "Tver", TravelTime = 90 },
            new() { Name = "Saint Petersburg", TravelTime = 180 }
        };
        int routeId = _repository.SaveRoute("Express", stations);

        var route = _repository.GetRouteById(routeId);

        Assert.NotNull(route);
        Assert.Equal("Express", route.Name);
        Assert.Equal(routeId, route.Id);
        Assert.Equal(3, route.Stations.Count);
        Assert.Equal("Moscow", route.Stations[0].Name);
        Assert.Equal("08:00", route.Stations[0].DepartureTime);
        Assert.Null(route.Stations[0].TravelTime);
        Assert.Equal("Tver", route.Stations[1].Name);
        Assert.Equal(90, route.Stations[1].TravelTime);
        Assert.Equal("Saint Petersburg", route.Stations[2].Name);
        Assert.Equal(180, route.Stations[2].TravelTime);
    }

    #endregion

    #region SaveRoute (create)

    [Fact]
    public void SaveRoute_NewRoute_ReturnsNewId()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "10:00" },
            new() { Name = "B", TravelTime = 45 }
        };

        int routeId = _repository.SaveRoute("New Route", stations);

        Assert.True(routeId > 0);
    }

    [Fact]
    public void SaveRoute_NewRoute_StationsArePersisted()
    {
        var stations = new List<StationData>
        {
            new() { Name = "First", DepartureTime = "06:30" },
            new() { Name = "Second", TravelTime = 120 }
        };

        int routeId = _repository.SaveRoute("My Route", stations);
        var retrieved = _repository.GetRouteById(routeId);

        Assert.NotNull(retrieved);
        Assert.Equal(2, retrieved.Stations.Count);
        Assert.Equal("First", retrieved.Stations[0].Name);
        Assert.Equal("06:30", retrieved.Stations[0].DepartureTime);
        Assert.Equal("Second", retrieved.Stations[1].Name);
        Assert.Equal(120, retrieved.Stations[1].TravelTime);
    }

    [Fact]
    public void SaveRoute_MultipleNewRoutes_GeneratesDifferentIds()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 30 }
        };

        int id1 = _repository.SaveRoute("Route 1", stations);
        int id2 = _repository.SaveRoute("Route 2", stations);

        Assert.NotEqual(id1, id2);
    }

    #endregion

    #region SaveRoute (update)

    [Fact]
    public void SaveRoute_UpdateExisting_UpdatesNameAndStations()
    {
        var originalStations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        int routeId = _repository.SaveRoute("Original", originalStations);

        var newStations = new List<StationData>
        {
            new() { Name = "X", DepartureTime = "10:00" },
            new() { Name = "Y", TravelTime = 30 },
            new() { Name = "Z", TravelTime = 45 }
        };
        _repository.SaveRoute("Updated", newStations, routeId);

        var route = _repository.GetRouteById(routeId);

        Assert.NotNull(route);
        Assert.Equal("Updated", route.Name);
        Assert.Equal(3, route.Stations.Count);
        Assert.Equal("X", route.Stations[0].Name);
        Assert.Equal("Y", route.Stations[1].Name);
        Assert.Equal("Z", route.Stations[2].Name);
    }

    [Fact]
    public void SaveRoute_UpdateExisting_ReturnsExistingId()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        int originalId = _repository.SaveRoute("Test", stations);

        int updatedId = _repository.SaveRoute("Updated Test", stations, originalId);

        Assert.Equal(originalId, updatedId);
    }

    #endregion

    #region DeleteRoute

    [Fact]
    public void DeleteRoute_ExistingRoute_ReturnsTrue()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        int routeId = _repository.SaveRoute("To Delete", stations);

        bool deleted = _repository.DeleteRoute(routeId);

        Assert.True(deleted);
    }

    [Fact]
    public void DeleteRoute_ExistingRoute_RemovesFromDatabase()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        int routeId = _repository.SaveRoute("To Delete", stations);

        _repository.DeleteRoute(routeId);

        var route = _repository.GetRouteById(routeId);
        Assert.Null(route);
    }

    [Fact]
    public void DeleteRoute_NonExistent_ReturnsFalse()
    {
        bool deleted = _repository.DeleteRoute(999);

        Assert.False(deleted);
    }

    [Fact]
    public void DeleteRoute_DoesNotAffectOtherRoutes()
    {
        var stations = new List<StationData>
        {
            new() { Name = "A", DepartureTime = "08:00" },
            new() { Name = "B", TravelTime = 60 }
        };
        int id1 = _repository.SaveRoute("Route 1", stations);
        int id2 = _repository.SaveRoute("Route 2", stations);

        _repository.DeleteRoute(id1);

        var route2 = _repository.GetRouteById(id2);
        Assert.NotNull(route2);
        Assert.Equal("Route 2", route2.Name);
    }

    #endregion

    #region Station ordering

    [Fact]
    public void SaveRoute_StationsPreserveOrder()
    {
        var stations = new List<StationData>
        {
            new() { Name = "First", DepartureTime = "06:00" },
            new() { Name = "Second", TravelTime = 30 },
            new() { Name = "Third", TravelTime = 45 },
            new() { Name = "Fourth", TravelTime = 20 }
        };

        int routeId = _repository.SaveRoute("Ordered Route", stations);
        var route = _repository.GetRouteById(routeId);

        Assert.NotNull(route);
        Assert.Equal("First", route.Stations[0].Name);
        Assert.Equal("Second", route.Stations[1].Name);
        Assert.Equal("Third", route.Stations[2].Name);
        Assert.Equal("Fourth", route.Stations[3].Name);
    }

    #endregion

    #region Null handling for station fields

    [Fact]
    public void SaveRoute_NullDepartureTime_PersistsAsNull()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Start", DepartureTime = "08:00" },
            new() { Name = "End", DepartureTime = null, TravelTime = 60 }
        };

        int routeId = _repository.SaveRoute("Test", stations);
        var route = _repository.GetRouteById(routeId);

        Assert.NotNull(route);
        Assert.Null(route.Stations[1].DepartureTime);
        Assert.Equal(60, route.Stations[1].TravelTime);
    }

    [Fact]
    public void SaveRoute_NullTravelTime_PersistsAsNull()
    {
        var stations = new List<StationData>
        {
            new() { Name = "Start", DepartureTime = "08:00", TravelTime = null },
            new() { Name = "End", TravelTime = 60 }
        };

        int routeId = _repository.SaveRoute("Test", stations);
        var route = _repository.GetRouteById(routeId);

        Assert.NotNull(route);
        Assert.Null(route.Stations[0].TravelTime);
    }

    #endregion
}
