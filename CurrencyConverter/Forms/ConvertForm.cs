using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConvertForm : Form
    {
        private readonly RateArchive archive;
        private readonly FavoritesService favorites;
        private readonly ConversionService conversion = new ConversionService();
        private bool updating;
        public ConvertForm() { InitializeComponent(); }
        public ConvertForm(RateArchive archive, FavoritesService favorites, string from, string to) : this()
        {
            this.archive = archive;
            this.favorites = favorites;
            var day = archive.Latest;
            if (day == null)
            {
                messageLabel.Text = "لا توجد أسعار متاحة. استورد ملف JSON أولاً.";
                convertButton.Enabled = favoriteButton.Enabled = swapButton.Enabled = false;
                return;
            }
            updating = true;
            dateLabel.Text = "آخر تاريخ للأسعار: " + day.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            foreach (string code in day.Codes) { fromBox.Items.Add(code); toBox.Items.Add(code); }
            bool hasRequestedPair = from != null && to != null;
            fromBox.SelectedItem = from ?? "USD";
            toBox.SelectedItem = to ?? "ILS";
            if (fromBox.SelectedIndex < 0 && !hasRequestedPair) fromBox.SelectedIndex = 0;
            if (toBox.SelectedIndex < 0 && !hasRequestedPair) toBox.SelectedIndex = Math.Min(1, toBox.Items.Count - 1);
            updating = false;
            Calculate(false);
        }
        private void InputChanged(object sender, EventArgs e) { if (!updating && archive != null) Calculate(false); }
        private void CalculateClick(object sender, EventArgs e) { Calculate(true); }
        private void Calculate(bool showError)
        {
            resultBox.Clear(); rateLabel.Text = ""; messageLabel.Text = "";
            try
            {
                if (fromBox.SelectedItem == null || toBox.SelectedItem == null) throw new ArgumentException("اختر عملتين متاحتين في أحدث ملف.");
                decimal amount;
                if (!decimal.TryParse(amountBox.Text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.CurrentCulture, out amount) &&
                    !decimal.TryParse(amountBox.Text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out amount))
                    throw new ArgumentException("أدخل مبلغاً رقمياً صالحاً.");
                if (amount < 0) throw new ArgumentException("المبلغ يجب أن يكون غير سالب.");
                string from = fromBox.SelectedItem.ToString(), to = toBox.SelectedItem.ToString();
                decimal result = conversion.ConvertAmount(archive.Latest, amount, from, to);
                resultBox.Text = result.ToString("F4", CultureInfo.InvariantCulture);
                decimal rate = conversion.ConvertAmount(archive.Latest, 1m, from, to);
                rateLabel.Text = "1 " + from + " = " + rate.ToString("F6", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (Exception ex)
            {
                messageLabel.Text = ex is OverflowException ? "المبلغ أكبر من الحد المسموح." : ex.Message;
                if (showError) MessageBox.Show(this, messageLabel.Text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void SwapClick(object sender, EventArgs e)
        {
            updating = true;
            object old = fromBox.SelectedItem;
            fromBox.SelectedItem = toBox.SelectedItem;
            toBox.SelectedItem = old;
            updating = false;
            Calculate(false);
        }
        private void FavoriteClick(object sender, EventArgs e)
        {
            if (fromBox.SelectedItem == null || toBox.SelectedItem == null) { messageLabel.Text = "اختر العملتين."; return; }
            bool added = favorites.Add(fromBox.SelectedItem.ToString(), toBox.SelectedItem.ToString());
            messageLabel.Text = added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود بالفعل في المفضلة.";
        }
    }
}
