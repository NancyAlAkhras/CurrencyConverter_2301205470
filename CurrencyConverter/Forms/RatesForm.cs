using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : Form
    {
        private readonly RateArchive archive;
        private readonly string importDirectory;
        public RatesForm() { InitializeComponent(); }
        public RatesForm(RateArchive archive, string importDirectory) : this()
        {
            this.archive = archive;
            this.importDirectory = importDirectory;
            RefreshDates();
        }
        private void RefreshDates()
        {
            dateBox.Items.Clear();
            foreach (DateTime date in archive.Dates)
                dateBox.Items.Add(date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            if (dateBox.Items.Count > 0) dateBox.SelectedIndex = dateBox.Items.Count - 1;
            else { ratesGrid.Rows.Clear(); statusLabel.Text = "لا توجد أسعار متاحة."; }
        }
        private void DateChanged(object sender, EventArgs e)
        {
            ratesGrid.Rows.Clear();
            if (archive == null || dateBox.SelectedItem == null) return;
            DateTime date = DateTime.ParseExact(dateBox.SelectedItem.ToString(), "dd-MM-yyyy", CultureInfo.InvariantCulture);
            var day = archive.Find(date);
            if (day == null) { statusLabel.Text = "لا توجد أسعار لهذا التاريخ."; return; }
            foreach (string code in day.Codes.OrderBy(c => c == "USD" ? 0 : 1))
                ratesGrid.Rows.Add(code, CurrencyNames.Get(code), day.GetRate(code).ToString("F4", CultureInfo.InvariantCulture));
            statusLabel.Text = "عدد العملات: " + ratesGrid.Rows.Count + "   |   تاريخ البيانات: " + dateBox.SelectedItem;
        }
        private void ImportClick(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json", Multiselect = true, Title = "استيراد ملفات الأسعار" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var errors = archive.ImportFiles(dialog.FileNames, importDirectory);
                RefreshDates();
                if (errors.Count > 0) MessageBox.Show(this, "تعذر قراءة بعض الملفات:\n" + string.Join("\n", errors),
                    "تنبيه الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else MessageBox.Show(this, "تم استيراد الملفات وتحديث التواريخ.", "الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
