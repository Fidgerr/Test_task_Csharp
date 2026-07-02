using System.Windows.Forms;

namespace TrainSchedule
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox listBoxRoutes;
        private TextBox textBoxRouteName;
        private DataGridView dataGridViewStations;
        private Button btnNewRoute;
        private Button btnSaveRoute;
        private Button btnDeleteRoute;
        private Button btnAddStation;
        private Button btnDeleteStation;
        private Button btnCalculateSchedule;
        private GroupBox groupBoxRoutes;
        private GroupBox groupBoxEdit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxRoutes = new System.Windows.Forms.GroupBox();
            this.listBoxRoutes = new System.Windows.Forms.ListBox();
            this.btnNewRoute = new System.Windows.Forms.Button();
            this.btnSaveRoute = new System.Windows.Forms.Button();
            this.btnDeleteRoute = new System.Windows.Forms.Button();
            this.groupBoxEdit = new System.Windows.Forms.GroupBox();
            this.textBoxRouteName = new System.Windows.Forms.TextBox();
            this.dataGridViewStations = new System.Windows.Forms.DataGridView();
            this.btnAddStation = new System.Windows.Forms.Button();
            this.btnDeleteStation = new System.Windows.Forms.Button();
            this.btnCalculateSchedule = new System.Windows.Forms.Button();

            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.groupBoxRoutes.SuspendLayout();
            this.groupBoxEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStations)).BeginInit();
            this.SuspendLayout();


            var gBRLength = 200;
            var gBRWidth = 540;
            // groupBoxRoutes
            this.groupBoxRoutes.Controls.Add(this.listBoxRoutes);
            this.groupBoxRoutes.Controls.Add(this.btnNewRoute);
            this.groupBoxRoutes.Controls.Add(this.btnSaveRoute);
            this.groupBoxRoutes.Controls.Add(this.btnDeleteRoute);
            this.groupBoxRoutes.Location = new System.Drawing.Point(12, 12);
            this.groupBoxRoutes.Name = "groupBoxRoutes";
            this.groupBoxRoutes.Size = new System.Drawing.Size(gBRLength, gBRWidth);
            this.groupBoxRoutes.TabIndex = 0;
            this.groupBoxRoutes.TabStop = false;
            this.groupBoxRoutes.Text = "Маршруты";


            var lBRLength = 188;
            var lBRWidth = 420;
            // listBoxRoutes
            this.listBoxRoutes.ItemHeight = 16;
            this.listBoxRoutes.Location = new System.Drawing.Point(6, 19);
            this.listBoxRoutes.Name = "listBoxRoutes";
            this.listBoxRoutes.Size = new System.Drawing.Size(lBRLength, lBRWidth);
            this.listBoxRoutes.TabIndex = 0;
            this.listBoxRoutes.SelectedIndexChanged += new System.EventHandler(this.listBoxRoutes_SelectedIndexChanged);


            var NSDRLength = 188;
            var NSDRWidth = 30;
            // btnNewRoute
            this.btnNewRoute.Location = new System.Drawing.Point(6, 445);
            this.btnNewRoute.Name = "btnNewRoute";
            this.btnNewRoute.Size = new System.Drawing.Size(NSDRLength, NSDRWidth);
            this.btnNewRoute.TabIndex = 1;
            this.btnNewRoute.Text = "Новый маршрут";
            this.btnNewRoute.Click += new System.EventHandler(this.btnNewRoute_Click);

            // btnSaveRoute
            this.btnSaveRoute.Location = new System.Drawing.Point(6, 474);
            this.btnSaveRoute.Name = "btnSaveRoute";
            this.btnSaveRoute.Size = new System.Drawing.Size(NSDRLength, NSDRWidth);
            this.btnSaveRoute.TabIndex = 2;
            this.btnSaveRoute.Text = "Сохранить маршрут";
            this.btnSaveRoute.Click += new System.EventHandler(this.btnSaveRoute_Click);

            // btnDeleteRoute
            this.btnDeleteRoute.Location = new System.Drawing.Point(6, 503);
            this.btnDeleteRoute.Name = "btnDeleteRoute";
            this.btnDeleteRoute.Size = new System.Drawing.Size(NSDRLength, NSDRWidth);
            this.btnDeleteRoute.TabIndex = 3;
            this.btnDeleteRoute.Text = "Удалить маршрут";
            this.btnDeleteRoute.Click += new System.EventHandler(this.btnDeleteRoute_Click);


            var gBELength = 650;
            var gBEWidth = 540;
            // groupBoxEdit
            this.groupBoxEdit.Controls.Add(this.textBoxRouteName);
            this.groupBoxEdit.Controls.Add(this.dataGridViewStations);
            this.groupBoxEdit.Controls.Add(this.btnAddStation);
            this.groupBoxEdit.Controls.Add(this.btnDeleteStation);
            this.groupBoxEdit.Controls.Add(this.btnCalculateSchedule);
            this.groupBoxEdit.Location = new System.Drawing.Point(218, 12);
            this.groupBoxEdit.Name = "groupBoxEdit";
            this.groupBoxEdit.Size = new System.Drawing.Size(gBELength, gBEWidth);
            this.groupBoxEdit.TabIndex = 1;
            this.groupBoxEdit.TabStop = false;
            this.groupBoxEdit.Text = "Редактирование маршрута";

            var tBRNLength = 620;
            var tBRNWidth = 22;
            // textBoxRouteName
            this.textBoxRouteName.Location = new System.Drawing.Point(15, 25);
            this.textBoxRouteName.Name = "textBoxRouteName";
            this.textBoxRouteName.MaxLength = 200;
            this.textBoxRouteName.Size = new System.Drawing.Size(tBRNLength, tBRNWidth);
            this.textBoxRouteName.TabIndex = 0;

            // dataGridViewStations
            this.dataGridViewStations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dataGridViewStations.Columns.AddRange(
                new System.Windows.Forms.DataGridViewColumn[] {
                    this.dataGridViewTextBoxColumn1,
                    this.dataGridViewTextBoxColumn2,
                    this.dataGridViewTextBoxColumn3,
                    this.dataGridViewTextBoxColumn4,
                    this.dataGridViewTextBoxColumn5,
                    this.dataGridViewTextBoxColumn6
                    }
                );

            var dGVSLength = 620;
            var dGVSWidth = 380;
            this.dataGridViewStations.Location = new System.Drawing.Point(15, 60);
            this.dataGridViewStations.MultiSelect = false;
            this.dataGridViewStations.Name = "dataGridViewStations";
            this.dataGridViewStations.RowHeadersWidth = 51;
            this.dataGridViewStations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStations.Size = new System.Drawing.Size(dGVSLength, dGVSWidth);
            this.dataGridViewStations.TabIndex = 1;


            var ADCLeftMargin = 15;
            var ADCBetweenMargin = 6;
            var ADCWidth = 23;
            var ADCLength = 150;
            var ADCY = 446;
            // btnAddStation
            this.btnAddStation.Location = new System.Drawing.Point(ADCLeftMargin, ADCY);
            this.btnAddStation.Name = "btnAddStation";
            this.btnAddStation.Size = new System.Drawing.Size(ADCLength, ADCWidth);
            this.btnAddStation.TabIndex = 2;
            this.btnAddStation.Text = "Добавить станцию";
            this.btnAddStation.Click += new System.EventHandler(this.btnAddStation_Click);

            // btnDeleteStation
            this.btnDeleteStation.Location = new System.Drawing.Point(ADCLeftMargin + 1*(ADCLength + ADCBetweenMargin), ADCY);
            this.btnDeleteStation.Name = "btnDeleteStation";
            this.btnDeleteStation.Size = new System.Drawing.Size(ADCLength, ADCWidth);
            this.btnDeleteStation.TabIndex = 3;
            this.btnDeleteStation.Text = "Удалить станцию";
            this.btnDeleteStation.Click += new System.EventHandler(this.btnDeleteStation_Click);

            // btnCalculateSchedule
            this.btnCalculateSchedule.Location = new System.Drawing.Point(ADCLeftMargin + 2*(ADCLength + ADCBetweenMargin), ADCY);
            this.btnCalculateSchedule.Name = "btnCalculateSchedule";
            this.btnCalculateSchedule.Size = new System.Drawing.Size(ADCLength, ADCWidth);
            this.btnCalculateSchedule.TabIndex = 4;
            this.btnCalculateSchedule.Text = "Рассчитать расписание";
            this.btnCalculateSchedule.Click += new System.EventHandler(this.btnCalculateSchedule_Click);


            var dGVTBC_min_width = 6;
            // dataGridViewTextBoxColumn1
            this.dataGridViewTextBoxColumn1.HeaderText = "№";
            this.dataGridViewTextBoxColumn1.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 30;
            
            // dataGridViewTextBoxColumn2
            this.dataGridViewTextBoxColumn2.HeaderText = "Станция";
            this.dataGridViewTextBoxColumn2.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            // dataGridViewTextBoxColumn3
            this.dataGridViewTextBoxColumn3.HeaderText = "Прибытие";
            this.dataGridViewTextBoxColumn3.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 70;

            // dataGridViewTextBoxColumn4
            this.dataGridViewTextBoxColumn4.HeaderText = "Отправление";
            this.dataGridViewTextBoxColumn4.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 90;

            // dataGridViewTextBoxColumn5
            this.dataGridViewTextBoxColumn5.HeaderText = "Время в пути";
            this.dataGridViewTextBoxColumn5.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            // dataGridViewTextBoxColumn6
            this.dataGridViewTextBoxColumn6.HeaderText = "Стоянка";
            this.dataGridViewTextBoxColumn6.MinimumWidth = dGVTBC_min_width;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 50;


            var CSLength = 885;
            var CSWidth = 570;
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(CSLength, CSWidth);
            this.Controls.Add(this.groupBoxRoutes);
            this.Controls.Add(this.groupBoxEdit);
            this.Name = "Form1";
            this.Text = "Расписание поездов";
            this.groupBoxRoutes.ResumeLayout(false);
            this.groupBoxEdit.ResumeLayout(false);
            this.groupBoxEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStations)).EndInit();
            this.ResumeLayout(false);

        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}

