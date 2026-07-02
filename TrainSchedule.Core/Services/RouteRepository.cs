using Microsoft.Data.Sqlite;
using TrainSchedule.Core.Models;

namespace TrainSchedule.Core.Services;

public class RouteRepository : IDisposable
{
    private readonly string _connectionString;

    public RouteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void CreateTables()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string createRoutesTable = @"
            CREATE TABLE IF NOT EXISTS routes (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL
            )";

        string createStationsTable = @"
            CREATE TABLE IF NOT EXISTS stations (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                route_id INTEGER,
                station_name TEXT,
                order_num INTEGER,
                departure_time TEXT,
                travel_time INTEGER,
                FOREIGN KEY (route_id) REFERENCES routes(id)
            )";

        using (var cmd = new SqliteCommand(createRoutesTable, conn))
            cmd.ExecuteNonQuery();

        using (var cmd = new SqliteCommand(createStationsTable, conn))
            cmd.ExecuteNonQuery();
    }

    public List<RouteData> GetAllRoutes()
    {
        var routes = new List<RouteData>();

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string query = "SELECT id, name FROM routes ORDER BY id DESC";
        using var cmd = new SqliteCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            routes.Add(new RouteData
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return routes;
    }

    public RouteData? GetRouteById(int routeId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        string queryRoute = "SELECT id, name FROM routes WHERE id=@id";
        using var cmdRoute = new SqliteCommand(queryRoute, conn);
        cmdRoute.Parameters.AddWithValue("@id", routeId);

        using var readerRoute = cmdRoute.ExecuteReader();
        if (!readerRoute.Read())
            return null;

        var route = new RouteData
        {
            Id = readerRoute.GetInt32(0),
            Name = readerRoute.GetString(1)
        };
        readerRoute.Close();

        string queryStations = @"
            SELECT station_name, departure_time, travel_time 
            FROM stations 
            WHERE route_id=@routeId 
            ORDER BY order_num";

        using var cmdStations = new SqliteCommand(queryStations, conn);
        cmdStations.Parameters.AddWithValue("@routeId", routeId);

        using var readerStations = cmdStations.ExecuteReader();
        while (readerStations.Read())
        {
            route.Stations.Add(new StationData
            {
                Name = readerStations.GetString(0),
                DepartureTime = readerStations.IsDBNull(1) ? null : readerStations.GetString(1),
                TravelTime = readerStations.IsDBNull(2) ? null : readerStations.GetInt32(2)
            });
        }

        return route;
    }

    public int SaveRoute(string routeName, List<StationData> stations, int? existingRouteId = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var transaction = conn.BeginTransaction();
        try
        {
            int routeId;

            if (existingRouteId.HasValue)
            {
                string updateRoute = "UPDATE routes SET name=@name WHERE id=@id";
                using (var cmd = new SqliteCommand(updateRoute, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@name", routeName);
                    cmd.Parameters.AddWithValue("@id", existingRouteId.Value);
                    cmd.ExecuteNonQuery();
                }

                string deleteStations = "DELETE FROM stations WHERE route_id=@routeId";
                using (var cmd = new SqliteCommand(deleteStations, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@routeId", existingRouteId.Value);
                    cmd.ExecuteNonQuery();
                }

                routeId = existingRouteId.Value;
            }
            else
            {
                string insertRoute = "INSERT INTO routes (name) VALUES (@name); SELECT last_insert_rowid();";
                using var cmd = new SqliteCommand(insertRoute, conn, transaction);
                cmd.Parameters.AddWithValue("@name", routeName);
                routeId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            for (int i = 0; i < stations.Count; i++)
            {
                var station = stations[i];
                string insertStation = @"
                    INSERT INTO stations (route_id, station_name, order_num, departure_time, travel_time)
                    VALUES (@routeId, @name, @order, @depTime, @travelTime)";

                using var cmdStation = new SqliteCommand(insertStation, conn, transaction);
                cmdStation.Parameters.AddWithValue("@routeId", routeId);
                cmdStation.Parameters.AddWithValue("@name", station.Name);
                cmdStation.Parameters.AddWithValue("@order", i);
                cmdStation.Parameters.AddWithValue("@depTime",
                    (object?)station.DepartureTime ?? DBNull.Value);
                cmdStation.Parameters.AddWithValue("@travelTime",
                    (object?)station.TravelTime ?? DBNull.Value);
                cmdStation.ExecuteNonQuery();
            }

            transaction.Commit();
            return routeId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool DeleteRoute(int routeId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var transaction = conn.BeginTransaction();
        try
        {
            string deleteStations = "DELETE FROM stations WHERE route_id=@routeId";
            using (var cmd = new SqliteCommand(deleteStations, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@routeId", routeId);
                cmd.ExecuteNonQuery();
            }

            string deleteRoute = "DELETE FROM routes WHERE id=@routeId";
            using (var cmd = new SqliteCommand(deleteRoute, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@routeId", routeId);
                var rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    return false;
                }
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Dispose()
    {
        // Connection is created and disposed per-operation, nothing to dispose here
    }
}
