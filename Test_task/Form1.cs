using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;

namespace TrainSchedule
{
    public partial class Form1 : Form
    {
        private SQLiteConnection connection;
        private int? currentRouteId = null;
        private List<StationData> stations = new List<StationData>();
        private string connectionString = "Data Source=trains_main.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
            CreateTables();
            LoadRoutesList();
        }

        // Создание таблиц
        private void CreateTables()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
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

                    using (var cmd = new SQLiteCommand(createRoutesTable, conn))
                        cmd.ExecuteNonQuery();

                    using (var cmd = new SQLiteCommand(createStationsTable, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    $"Не удалось создать таблицы базы данных: {ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Загрузка списка маршрутов
        private void LoadRoutesList()
        {
            listBoxRoutes.Items.Clear();

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, name FROM routes ORDER BY id DESC";
                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listBoxRoutes.Items.Add($"{reader["id"]}: {reader["name"]}");
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить список маршрутов: {ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Обработчик выбора маршрута
        private void listBoxRoutes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRoutes.SelectedItem == null) return;

            string routeText = listBoxRoutes.SelectedItem.ToString();
            string[] parts = routeText.Split(':');
            if (parts.Length == 0 || !int.TryParse(parts[0], out int routeId))
            {
                MessageBox.Show("Не удалось определить ID маршрута", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            currentRouteId = routeId;

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // Загрузка названия маршрута
                    string queryRoute = "SELECT name FROM routes WHERE id=@id";
                    using (var cmd = new SQLiteCommand(queryRoute, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", routeId);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            textBoxRouteName.Text = result.ToString();
                        }
                    }

                    // Загрузка станций
                    string queryStations = @"
                        SELECT station_name, departure_time, travel_time 
                        FROM stations 
                        WHERE route_id=@routeId 
                        ORDER BY order_num";

                    stations.Clear();
                    using (var cmd = new SQLiteCommand(queryStations, conn))
                    {
                        cmd.Parameters.AddWithValue("@routeId", routeId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                stations.Add(new StationData
                                {
                                    Name = reader["station_name"].ToString(),
                                    DepartureTime = reader["departure_time"]?.ToString(),
                                    TravelTime = reader["travel_time"] != DBNull.Value ?
                                        Convert.ToInt32(reader["travel_time"]) : (int?)null
                                });
                            }
                        }
                    }

                    UpdateStationsTable();
                    if (stations.Count >= 2)
                    {
                        CalculateSchedule();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить данные маршрута: {ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Обновление таблицы станций
        private void UpdateStationsTable()
        {
            dataGridViewStations.Rows.Clear();
            for (int i = 0; i < stations.Count; i++)
            {
                var station = stations[i];
                dataGridViewStations.Rows.Add(
                    i + 1,
                    station.Name,
                    i == 0 ? station.DepartureTime : "",
                    i == 0 ? "" : station.TravelTime?.ToString() ?? "",
                    "",
                    ""
                );
            }
        }

        // Расчет расписания
        private void CalculateSchedule()
        {
            if (stations.Count < 2)
            {
                MessageBox.Show("Добавьте хотя бы 2 станции для расчёта", "Информация");
                return;
            }

            try
            {
                dataGridViewStations.Rows.Clear();
                const int STOP_TIME = 30;
                DateTime? currentTime = null;

                for (int i = 0; i < stations.Count; i++)
                {
                    var station = stations[i];

                    if (i == 0)
                    {
                        if (!DateTime.TryParseExact(station.DepartureTime, "HH:mm",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime arrivalTime))
                        {
                            MessageBox.Show($"Неверный формат времени на станции '{station.Name}'", "Ошибка");
                            return;
                        }

                        DateTime departureTime = arrivalTime.AddMinutes(STOP_TIME);
                        currentTime = departureTime;

                        dataGridViewStations.Rows.Add(
                            i + 1,
                            station.Name,
                            arrivalTime.ToString("HH:mm"),
                            departureTime.ToString("HH:mm"),
                            "-",
                            $"{STOP_TIME} мин"
                        );
                    }
                    else
                    {
                        if (!station.TravelTime.HasValue)
                        {
                            MessageBox.Show($"Не указано время в пути до станции '{station.Name}'", "Ошибка");
                            return;
                        }

                        if (!currentTime.HasValue)
                        {
                            MessageBox.Show("Ошибка расчёта: не определено текущее время", "Ошибка");
                            return;
                        }

                        DateTime arrivalTime = currentTime.Value.AddMinutes(station.TravelTime.Value);

                        if (i < stations.Count - 1)
                        {
                            DateTime departureTime = arrivalTime.AddMinutes(STOP_TIME);
                            currentTime = departureTime;

                            dataGridViewStations.Rows.Add(
                                i + 1,
                                station.Name,
                                arrivalTime.ToString("HH:mm"),
                                departureTime.ToString("HH:mm"),
                                $"{station.TravelTime} мин",
                                $"{STOP_TIME} мин"
                            );
                        }
                        else
                        {
                            dataGridViewStations.Rows.Add(
                                i + 1,
                                station.Name,
                                arrivalTime.ToString("HH:mm"),
                                "Конечная",
                                $"{station.TravelTime} мин",
                                "-"
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при расчёте расписания: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Новая кнопка
        private void btnNewRoute_Click(object sender, EventArgs e)
        {
            currentRouteId = null;
            textBoxRouteName.Text = "";
            stations.Clear();   
            UpdateStationsTable();
        }

        // Сохранение маршрута
        private void btnSaveRoute_Click(object sender, EventArgs e)
        {
            string routeName = textBoxRouteName.Text.Trim();

            if (string.IsNullOrEmpty(routeName))
            {
                MessageBox.Show("Введите название маршрута", "Ошибка");
                return;
            }

            if (stations.Count < 2)
            {
                MessageBox.Show("Добавьте хотя бы 2 станции", "Ошибка");
                return;
            }

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        if (currentRouteId.HasValue)
                        {
                            // Обновление существующего маршрута
                            string updateRoute = "UPDATE routes SET name=@name WHERE id=@id";
                            using (var cmd = new SQLiteCommand(updateRoute, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", routeName);
                                cmd.Parameters.AddWithValue("@id", currentRouteId.Value);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteStations = "DELETE FROM stations WHERE route_id=@routeId";
                            using (var cmd = new SQLiteCommand(deleteStations, conn))
                            {
                                cmd.Parameters.AddWithValue("@routeId", currentRouteId.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Создание нового маршрута
                            string insertRoute = "INSERT INTO routes (name) VALUES (@name)";
                            using (var cmd = new SQLiteCommand(insertRoute, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", routeName);
                                cmd.ExecuteNonQuery();
                                currentRouteId = (int)conn.LastInsertRowId;
                            }
                        }

                        // Вставка станций
                        for (int i = 0; i < stations.Count; i++)
                        {
                            var station = stations[i];
                            string insertStation = @"
                                INSERT INTO stations (route_id, station_name, order_num, departure_time, travel_time)
                                VALUES (@routeId, @name, @order, @depTime, @travelTime)";

                            using (var cmd = new SQLiteCommand(insertStation, conn))
                            {
                                cmd.Parameters.AddWithValue("@routeId", currentRouteId.Value);
                                cmd.Parameters.AddWithValue("@name", station.Name);
                                cmd.Parameters.AddWithValue("@order", i);
                                cmd.Parameters.AddWithValue("@depTime",
                                    station.DepartureTime ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@travelTime",
                                    station.TravelTime ?? (object)DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Маршрут сохранён", "Успех");
                        LoadRoutesList();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Не удалось сохранить маршрут: {ex.Message}", "Ошибка");
                    }
                }
            }
        }

        // Удаление маршрута
        private void btnDeleteRoute_Click(object sender, EventArgs e)
        {
            if (!currentRouteId.HasValue)
            {
                MessageBox.Show("Выберите маршрут для удаления", "Ошибка");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот маршрут?",
                "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string deleteStations = "DELETE FROM stations WHERE route_id=@routeId";
                            using (var cmd = new SQLiteCommand(deleteStations, conn))
                            {
                                cmd.Parameters.AddWithValue("@routeId", currentRouteId.Value);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteRoute = "DELETE FROM routes WHERE id=@routeId";
                            using (var cmd = new SQLiteCommand(deleteRoute, conn))
                            {
                                cmd.Parameters.AddWithValue("@routeId", currentRouteId.Value);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            btnNewRoute_Click(sender, e);
                            LoadRoutesList();
                            MessageBox.Show("Маршрут удалён", "Успех");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка");
                        }
                    }
                }
            }
        }

        // Добавление станции
        private void btnAddStation_Click(object sender, EventArgs e)
        {
            using (var dialog = new StationDialog(stations.Count == 0))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    stations.Add(new StationData
                    {
                        Name = dialog.StationName,
                        DepartureTime = dialog.DepartureTime,
                        TravelTime = dialog.TravelTime
                    });
                    UpdateStationsTable();
                }
            }
        }

        // Удаление станции
        private void btnDeleteStation_Click(object sender, EventArgs e)
        {
            if (dataGridViewStations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите станцию для удаления", "Предупреждение");
                return;
            }

            int index = dataGridViewStations.SelectedRows[0].Index;
            if (index >= 0 && index < stations.Count)
            {
                stations.RemoveAt(index);
                UpdateStationsTable();
            }
        }

        // Расчет расписания
        private void btnCalculateSchedule_Click(object sender, EventArgs e)
        {
            CalculateSchedule();
        }
    }

    // Класс для хранения данных станции
    public class StationData
    {
        public string Name { get; set; }
        public string DepartureTime { get; set; }
        public int? TravelTime { get; set; }
    }
}
