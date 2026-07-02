using System;
using System.Windows.Forms;
using System.ComponentModel;

namespace TrainSchedule
{
    partial class StationDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelStationName;
        private System.Windows.Forms.TextBox textBoxStationName;
        private System.Windows.Forms.Label labelTimeOrTravel;
        private System.Windows.Forms.TextBox textBoxTimeOrTravel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            this.labelStationName = new System.Windows.Forms.Label();
            this.textBoxStationName = new System.Windows.Forms.TextBox();
            this.labelTimeOrTravel = new System.Windows.Forms.Label();
            this.textBoxTimeOrTravel = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // labelStationName
            this.labelStationName.AutoSize = true;
            this.labelStationName.Location = new System.Drawing.Point(12, 15);
            this.labelStationName.Name = "labelStationName";
            this.labelStationName.Size = new System.Drawing.Size(133, 16);
            this.labelStationName.TabIndex = 0;
            this.labelStationName.Text = "Название станции:";

            // textBoxStationName
            this.textBoxStationName.Location = new System.Drawing.Point(130, 12);
            this.textBoxStationName.Name = "textBoxStationName";
            this.textBoxStationName.MaxLength = 200;
            this.textBoxStationName.Size = new System.Drawing.Size(150, 22);
            this.textBoxStationName.TabIndex = 1;

            // labelTimeOrTravel
            this.labelTimeOrTravel.AutoSize = true;
            this.labelTimeOrTravel.Location = new System.Drawing.Point(12, 50);
            this.labelTimeOrTravel.Name = "labelTimeOrTravel";
            this.labelTimeOrTravel.Size = new System.Drawing.Size(51, 16);
            this.labelTimeOrTravel.TabIndex = 2;
            this.labelTimeOrTravel.Text = "Время:";

            // textBoxTimeOrTravel
            this.textBoxTimeOrTravel.Location = new System.Drawing.Point(130, 47);
            this.textBoxTimeOrTravel.Name = "textBoxTimeOrTravel";
            this.textBoxTimeOrTravel.MaxLength = 10;
            this.textBoxTimeOrTravel.Size = new System.Drawing.Size(150, 22);
            this.textBoxTimeOrTravel.TabIndex = 3;


            var bSCLength = 90;
            var bSCWidth = 30;
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(60, 85);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(bSCLength, bSCWidth);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(160, 85);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(bSCLength, bSCWidth);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // StationDialog
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 131);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.textBoxTimeOrTravel);
            this.Controls.Add(this.labelTimeOrTravel);
            this.Controls.Add(this.textBoxStationName);
            this.Controls.Add(this.labelStationName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StationDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление станции";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}