using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    public partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label heading;
        private Label startLabel;
        private DateTimePicker startPicker;
        private Label endLabel;
        private DateTimePicker endPicker;
        private Label currencyLabel;
        private ComboBox currencyBox;
        private Button showButton;
        private Chart historyChart;
        private Label statsLabel;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            SuspendLayout();
            heading = new Label();
            heading.Name = "heading";
            heading.Location = new Point(24, 22);
            heading.Size = new Size(692, 46);
            heading.Text = "التحليل التاريخي مقابل الدولار";
            heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            heading.TextAlign = ContentAlignment.MiddleRight;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            startLabel = new Label();
            startLabel.Name = "startLabel";
            startLabel.Location = new Point(628, 86);
            startLabel.Size = new Size(88, 32);
            startLabel.Text = "من تاريخ";
            startLabel.Font = new Font("Segoe UI", 10F);
            startLabel.TextAlign = ContentAlignment.MiddleRight;
            startLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            startPicker = new DateTimePicker();
            startPicker.Name = "startPicker";
            startPicker.Location = new Point(450, 86);
            startPicker.Size = new Size(170, 32);
            startPicker.Format = DateTimePickerFormat.Custom;
            startPicker.CustomFormat = "dd-MM-yyyy";
            startPicker.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            endLabel = new Label();
            endLabel.Name = "endLabel";
            endLabel.Location = new Point(628, 129);
            endLabel.Size = new Size(88, 32);
            endLabel.Text = "إلى تاريخ";
            endLabel.Font = new Font("Segoe UI", 10F);
            endLabel.TextAlign = ContentAlignment.MiddleRight;
            endLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            endPicker = new DateTimePicker();
            endPicker.Name = "endPicker";
            endPicker.Location = new Point(450, 129);
            endPicker.Size = new Size(170, 32);
            endPicker.Format = DateTimePickerFormat.Custom;
            endPicker.CustomFormat = "dd-MM-yyyy";
            endPicker.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            currencyLabel = new Label();
            currencyLabel.Name = "currencyLabel";
            currencyLabel.Location = new Point(340, 86);
            currencyLabel.Size = new Size(78, 32);
            currencyLabel.Text = "العملة";
            currencyLabel.Font = new Font("Segoe UI", 10F);
            currencyLabel.TextAlign = ContentAlignment.MiddleRight;
            currencyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            currencyBox = new ComboBox();
            currencyBox.Name = "currencyBox";
            currencyBox.Location = new Point(190, 86);
            currencyBox.Size = new Size(145, 32);
            currencyBox.DropDownStyle = ComboBoxStyle.DropDownList;
            currencyBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            showButton = new Button();
            showButton.Name = "showButton";
            showButton.Location = new Point(190, 128);
            showButton.Size = new Size(145, 38);
            showButton.Text = "عرض الرسم";
            showButton.BackColor = Color.FromArgb(35, 105, 158);
            showButton.ForeColor = Color.White;
            showButton.FlatStyle = FlatStyle.Flat;
            showButton.FlatAppearance.BorderSize = 0;
            showButton.UseVisualStyleBackColor = false;
            showButton.Cursor = Cursors.Hand;
            showButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            historyChart = new Chart();
            ((System.ComponentModel.ISupportInitialize)historyChart).BeginInit();
            historyChart.Name = "historyChart";
            historyChart.Location = new Point(24, 190);
            historyChart.Size = new Size(692, 335);
            historyChart.BackColor = Color.White;
            historyChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ((System.ComponentModel.ISupportInitialize)historyChart).EndInit();
            statsLabel = new Label();
            statsLabel.Name = "statsLabel";
            statsLabel.Location = new Point(24, 534);
            statsLabel.Size = new Size(692, 40);
            statsLabel.Text = "";
            statsLabel.Font = new Font("Segoe UI", 10F);
            statsLabel.TextAlign = ContentAlignment.MiddleRight;
            statsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(heading);
            this.Controls.Add(startLabel);
            this.Controls.Add(startPicker);
            this.Controls.Add(endLabel);
            this.Controls.Add(endPicker);
            this.Controls.Add(currencyLabel);
            this.Controls.Add(currencyBox);
            this.Controls.Add(showButton);
            this.Controls.Add(historyChart);
            this.Controls.Add(statsLabel);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(241, 246, 250);
            ForeColor = Color.FromArgb(29, 51, 69);
            ClientSize = new Size(740, 590);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            Text = "Currency Converter Application";
            Name = "HistoryForm";
            FormBorderStyle = FormBorderStyle.None;
            showButton.Click += ShowClick;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
