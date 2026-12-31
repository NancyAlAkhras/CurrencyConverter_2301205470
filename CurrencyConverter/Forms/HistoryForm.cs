using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly RateArchive archive;
        public HistoryForm() { InitializeComponent(); }
        public HistoryForm(RateArchive archive) : this()
        {
            this.archive = archive;
            var area = new ChartArea("Rates");
            area.AxisX.LabelStyle.Format = "dd-MM-yyyy";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Title = "التاريخ";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.Title = "لكل دولار";
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            historyChart.ChartAreas.Add(area);
            var line = new Series("Rate") { ChartType = SeriesChartType.Line, XValueType = ChartValueType.DateTime,
                BorderWidth = 3, MarkerStyle = MarkerStyle.Circle, MarkerSize = 7, Color = Color.FromArgb(35, 105, 158),
                ChartArea = "Rates" };
            historyChart.Series.Add(line);
            foreach (string code in archive.HistoricalCodes()) currencyBox.Items.Add(code);
            if (currencyBox.Items.Contains("ILS")) currencyBox.SelectedItem = "ILS";
            else if (currencyBox.Items.Count > 0) currencyBox.SelectedIndex = 0;
            var dates = archive.Dates;
            if (dates.Count > 0)
            {
                startPicker.Value = dates[0];
                endPicker.Value = dates[dates.Count - 1];
            }
            startPicker.Format = DateTimePickerFormat.Custom;
endPicker.Format = DateTimePickerFormat.Custom;

startPicker.RightToLeft = RightToLeft.No;
endPicker.RightToLeft = RightToLeft.No;

Action updateDates = () =>
{
    startPicker.CustomFormat = "'" +
        startPicker.Value.ToString("dd-MM-yyyy",
        CultureInfo.InvariantCulture) + "'";

    endPicker.CustomFormat = "'" +
        endPicker.Value.ToString("dd-MM-yyyy",
        CultureInfo.InvariantCulture) + "'";
};

startPicker.ValueChanged += (s, e) => updateDates();
endPicker.ValueChanged += (s, e) => updateDates();

updateDates();

Draw(false);
        }
        private void ShowClick(object sender, EventArgs e) { Draw(true); }
        private void Draw(bool notify)
        {
            var line = historyChart.Series["Rate"];
            line.Points.Clear();
            statsLabel.Text = "";
            try
            {
                if (startPicker.Value.Date > endPicker.Value.Date) throw new ArgumentException("تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.");
                if (currencyBox.SelectedItem == null) throw new ArgumentException("لا توجد عملات متاحة للتحليل.");
                string code = currencyBox.SelectedItem.ToString();
                var points = archive.History(code, startPicker.Value, endPicker.Value);
                if (points.Count == 0) throw new ArgumentException("لا توجد بيانات للفترة المحددة.");
                foreach (var point in points)
                {
                    int index = line.Points.AddXY(point.Date.ToOADate(), (double)point.Value);
                    line.Points[index].ToolTip = point.Date.ToString("dd-MM-yyyy") + ": " + Format(point.Value);
                }
                historyChart.ChartAreas["Rates"].AxisY.Title = code + " / USD";
                historyChart.ChartAreas["Rates"].RecalculateAxesScale();
                statsLabel.Text = "عدد الأيام: " + points.Count + "   |   أدنى: " + Format(points.Min(p => p.Value)) +
                    "   |   أعلى: " + Format(points.Max(p => p.Value)) + "   |   المتوسط: " + Format(points.Average(p => p.Value));
            }
            catch (ArgumentException ex)
            {
                statsLabel.Text = ex.Message;
                if (notify) MessageBox.Show(this, ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private static string Format(decimal value) { return value.ToString("F4", CultureInfo.InvariantCulture); }
    }
}
