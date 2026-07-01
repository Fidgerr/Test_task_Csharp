using System;
using System.Windows.Forms;

namespace TrainSchedule
{
    public partial class StationDialog : Form
    {
        public string StationName { get; private set; }
        public string DepartureTime { get; private set; }
        public int? TravelTime { get; private set; }

        public StationDialog(bool isFirstStation)
        {
            InitializeComponent();
            if (isFirstStation)
            {
                labelTimeOrTravel.Text = "Время прибытия (ЧЧ:ММ):";
                textBoxTimeOrTravel.Text = "00:00";
                textBoxTimeOrTravel.Visible = true;
            }
            else
            {
                labelTimeOrTravel.Text = "Время в пути (минуты):";
                textBoxTimeOrTravel.Text = "60";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = textBoxStationName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название станции", "Ошибка");
                return;
            }

            StationName = name;

            string timeOrTravel = textBoxTimeOrTravel.Text.Trim();
            if (string.IsNullOrEmpty(timeOrTravel))
            {
                MessageBox.Show("Заполните поле", "Ошибка");
                return;
            }

            if (labelTimeOrTravel.Text.Contains("Время прибытия"))
            {
                if (!DateTime.TryParseExact(timeOrTravel, "HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out _))
                {
                    MessageBox.Show("Неверный формат времени. Используйте ЧЧ:ММ", "Ошибка");
                    return;
                }
                DepartureTime = timeOrTravel;
                TravelTime = null;
            }
            else
            {
                if (!int.TryParse(timeOrTravel, out int travelTime) || travelTime <= 0)
                {
                    MessageBox.Show("Время в пути должно быть положительным целым числом", "Ошибка");
                    return;
                }
                TravelTime = travelTime;
                DepartureTime = null;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
