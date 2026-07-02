using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace TrainSchedule
{
    public static class DatabaseHelper
    {
        public static void ExecuteWithConnection(string connectionString, Action<SQLiteConnection> action)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                action(conn);
            }
        }

        public static void ExecuteInTransaction(string connectionString, Action<SQLiteConnection> action)
        {
            ExecuteWithConnection(connectionString, conn =>
            {
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        action(conn);
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            });
        }

        public static void ExecuteNonQuery(SQLiteConnection conn, string sql,
            params (string name, object value)[] parameters)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                foreach (var (name, value) in parameters)
                    cmd.Parameters.AddWithValue(name, value);
                cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(SQLiteConnection conn, string sql,
            params (string name, object value)[] parameters)
        {
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                foreach (var (name, value) in parameters)
                    cmd.Parameters.AddWithValue(name, value);
                return cmd.ExecuteScalar();
            }
        }

        public static List<T> ExecuteReader<T>(SQLiteConnection conn, string sql,
            Func<SQLiteDataReader, T> mapper,
            params (string name, object value)[] parameters)
        {
            var results = new List<T>();
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                foreach (var (name, value) in parameters)
                    cmd.Parameters.AddWithValue(name, value);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        results.Add(mapper(reader));
                }
            }
            return results;
        }

        public static long ExecuteInsertAndGetId(SQLiteConnection conn, string sql,
            params (string name, object value)[] parameters)
        {
            ExecuteNonQuery(conn, sql, parameters);
            return conn.LastInsertRowId;
        }

        public static void DeleteStationsByRouteId(SQLiteConnection conn, int routeId)
        {
            ExecuteNonQuery(conn,
                "DELETE FROM stations WHERE route_id=@routeId",
                ("@routeId", routeId));
        }
    }
}
