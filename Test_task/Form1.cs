using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TrainSchedule
{
    public partial class Form1 : Form
    {
        private int? currentRouteId = null;
        private List<StationData> stations = new List<StationData>();
        private readonly string connectionString = "Data Source=trains_main.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
            CreateTables();
            LoadRoutesList();
        }

        private void CreateTables()
        {
            DatabaseHelper.ExecuteWithConnection(connectionString, conn =>
            {
                DatabaseHelper.ExecuteNonQuery(conn, @"
                    CREATE TABLE IF NOT EXISTS routes (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        name TEXT NOT NULL
                    )");

                DatabaseHelper.ExecuteNonQuery(conn, @"
                    CREATE TABLE IF NOT EXISTS stations (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        route_id INTEGER,
                        station_name TEXT,
                        order_num INTEGER,
                        departure_time TEXT,
                        travel_time INTEGER,
                        FOREIGN KEY (route_id) REFERENCES routes(id)
                    )");
            });
        }

        private void LoadRoutesList()
        {
            listBoxRoutes.Items.Clear();

            DatabaseHelper.ExecuteWithConnection(connectionString, conn =>
            {
                var routes = DatabaseHelper.ExecuteReader(conn,
                    "SELECT id, name FROM routes ORDER BY id DESC",
                    reader => $"{reader["id"]}: {reader["name"]}");

                foreach (var route in routes)
                    listBoxRoutes.Items.Add(route);
            });
        }

        private void listBoxRoutes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRoutes.SelectedItem == null) return;

            string routeText = listBoxRoutes.SelectedItem.ToString();
            int routeId = int.Parse(routeText.Split(':')[0]);
            currentRouteId = routeId;

            DatabaseHelper.ExecuteWithConnection(connectionString, conn =>
            {
                var result = DatabaseHelper.ExecuteScalar(conn,
                    "SELECT name FROM routes WHERE id=@id",
                    ("@id", routeId));
                if (result != null)
                    textBoxRouteName.Text = result.ToString();

                stations = DatabaseHelper.ExecuteReader(conn, @"
                    SELECT station_name, departure_time, travel_time 
                    FROM stations 
                    WHERE route_id=@routeId 
                    ORDER BY order_num",
                    reader => new StationData
                    {
                        Name = reader["station_name"].ToString(),
                        DepartureTime = reader["departure_time"]?.ToString(),
                        TravelTime = reader["travel_time"] != DBNull.Value ?
                            Convert.ToInt32(reader["travel_time"]) : (int?)null
                    },
                    ("@routeId", routeId));
            });

            UpdateStationsTable();
            if (stations.Count >= 2)
                CalculateSchedule();
        }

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

        private void CalculateSchedule()
        {
            if (stations.Count < 2)
            {
                MessageBox.Show("Добавьте хотя бы 2 станции для расчёта", "Информация");
                return;
            }

            dataGridViewStations.Rows.Clear();
            const int STOP_TIME = 30;
            DateTime? currentTime = null;

            for (int i = 0; i < stations.Count; i++)
            {
                var station = stations[i];

                if (i == 0)
                {
                    if (!TimeHelper.TryParseTime(station.DepartureTime, out DateTime arrivalTime))
                    {
                        MessageBox.Show($"Неверный формат времени на станции '{station.Name}'", "Ошибка");
                        return;
                    }

                    DateTime departureTime = arrivalTime.AddMinutes(STOP_TIME);
                    currentTime = departureTime;

                    dataGridViewStations.Rows.Add(
                        i + 1,
                        station.Name,
                        TimeHelper.FormatTime(arrivalTime),
                        TimeHelper.FormatTime(departureTime),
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

                    DateTime arrivalTime = currentTime.Value.AddMinutes(station.TravelTime.Value);

                    if (i < stations.Count - 1)
                    {
                        DateTime departureTime = arrivalTime.AddMinutes(STOP_TIME);
                        currentTime = departureTime;

                        dataGridViewStations.Rows.Add(
                            i + 1,
                            station.Name,
                            TimeHelper.FormatTime(arrivalTime),
                            TimeHelper.FormatTime(departureTime),
                            $"{station.TravelTime} мин",
                            $"{STOP_TIME} мин"
                        );
                    }
                    else
                    {
                        dataGridViewStations.Rows.Add(
                            i + 1,
                            station.Name,
                            TimeHelper.FormatTime(arrivalTime),
                            "Конечная",
                            $"{station.TravelTime} мин",
                            "-"
                        );
                    }
                }
            }
        }

        private void btnNewRoute_Click(object sender, EventArgs e)
        {
            currentRouteId = null;
            textBoxRouteName.Text = "";
            stations.Clear();   
            UpdateStationsTable();
        }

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

            try
            {
                DatabaseHelper.ExecuteInTransaction(connectionString, conn =>
                {
                    if (currentRouteId.HasValue)
                    {
                        DatabaseHelper.ExecuteNonQuery(conn,
                            "UPDATE routes SET name=@name WHERE id=@id",
                            ("@name", routeName), ("@id", currentRouteId.Value));

                        DatabaseHelper.DeleteStationsByRouteId(conn, currentRouteId.Value);
                    }
                    else
                    {
                        currentRouteId = (int)DatabaseHelper.ExecuteInsertAndGetId(conn,
                            "INSERT INTO routes (name) VALUES (@name)",
                            ("@name", routeName));
                    }

                    for (int i = 0; i < stations.Count; i++)
                    {
                        var station = stations[i];
                        DatabaseHelper.ExecuteNonQuery(conn, @"
                            INSERT INTO stations (route_id, station_name, order_num, departure_time, travel_time)
                            VALUES (@routeId, @name, @order, @depTime, @travelTime)",
                            ("@routeId", currentRouteId.Value),
                            ("@name", station.Name),
                            ("@order", i),
                            ("@depTime", (object)station.DepartureTime ?? DBNull.Value),
                            ("@travelTime", (object)station.TravelTime ?? DBNull.Value));
                    }
                });

                MessageBox.Show("Маршрут сохранён", "Успех");
                LoadRoutesList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить маршрут: {ex.Message}", "Ошибка");
            }
        }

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
                try
                {
                    DatabaseHelper.ExecuteInTransaction(connectionString, conn =>
                    {
                        DatabaseHelper.DeleteStationsByRouteId(conn, currentRouteId.Value);

                        DatabaseHelper.ExecuteNonQuery(conn,
                            "DELETE FROM routes WHERE id=@routeId",
                            ("@routeId", currentRouteId.Value));
                    });

                    btnNewRoute_Click(sender, e);
                    LoadRoutesList();
                    MessageBox.Show("Маршрут удалён", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка");
                }
            }
        }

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

        private void btnCalculateSchedule_Click(object sender, EventArgs e)
        {
            CalculateSchedule();
        }
    }
}
