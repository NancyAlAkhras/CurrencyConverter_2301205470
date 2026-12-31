using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly FavoritesService favorites;
        private readonly Action<string, string> openPair;
        public FavoritesForm() { InitializeComponent(); }
        public FavoritesForm(FavoritesService favorites, Action<string, string> openPair) : this()
        {
            this.favorites = favorites;
            this.openPair = openPair;
            RefreshRows();
        }
        private void RefreshRows()
        {
            favGrid.Rows.Clear();
            foreach (var pair in favorites.Pairs) favGrid.Rows.Add(pair.Item1, pair.Item2);
            statusLabel.Text = favorites.Pairs.Count == 0 ? "لا توجد أزواج مفضلة." : "المفضلة مؤقتة طوال جلسة الاستخدام.";
        }
        private void UseClick(object sender, EventArgs e) { UseSelected(); }
        private void GridDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) UseSelected();
        }
        private void UseSelected()
        {
            if (favGrid.SelectedRows.Count == 0) { statusLabel.Text = "اختر زوجاً أولاً."; return; }
            var row = favGrid.SelectedRows[0];
            openPair(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString());
        }
        private void DeleteClick(object sender, EventArgs e)
        {
            if (favGrid.SelectedRows.Count == 0) { statusLabel.Text = "اختر زوجاً أولاً."; return; }
            var row = favGrid.SelectedRows[0];
            favorites.Remove(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString());
            RefreshRows();
        }
    }
}
