using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private readonly RateArchive archive;
        private readonly string importDirectory;
        private readonly FavoritesService favorites = new FavoritesService();
        private Form current;
        private bool collapsed;
        public bool LoggedOut { get; private set; }
        public MainForm() { InitializeComponent(); }
        public MainForm(RateArchive archive, string importDirectory) : this()
        {
            this.archive = archive;
            this.importDirectory = importDirectory;
            ShowPage(new HomeForm(), homeButton);
        }
        private void ShowPage(Form page, Button button)
        {
            if (current != null) { contentPanel.Controls.Remove(current); current.Dispose(); }
            current = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            page.Show();

foreach (Control control in page.Controls)
{
    if (control is Label)
    {
        Label label = (Label)control;

        if (label.Name == "rateLabel")
        {
            label.RightToLeft = RightToLeft.No;
            label.TextAlign = ContentAlignment.MiddleRight;
        }
        else
        {
            label.RightToLeft = RightToLeft.Yes;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }
    }

    if (control is TextBox)
    {
        TextBox box = (TextBox)control;
        box.RightToLeft = RightToLeft.No;
        box.TextAlign = HorizontalAlignment.Right;
    }
}
            foreach (Control control in menuPanel.Controls)
                if (control is Button) control.BackColor = Color.FromArgb(24, 59, 91);
            button.BackColor = Color.FromArgb(35, 105, 158);
        }
        private void ToggleMenu(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            menuPanel.Width = collapsed ? 58 : 180;
            menuButton.Text = collapsed ? "☰" : "القائمة  ☰";
            foreach (Control control in menuPanel.Controls)
                if (control != menuButton) control.Visible = !collapsed;
        }
        private void HomeClick(object sender, EventArgs e) { ShowPage(new HomeForm(), homeButton); }
        private void RatesClick(object sender, EventArgs e) { ShowPage(new RatesForm(archive, importDirectory), ratesButton); }
        private void ConvertClick(object sender, EventArgs e) { OpenPair(null, null); }
        private void OpenPair(string from, string to)
        {
            ShowPage(new ConvertForm(archive, favorites, from, to), convertButton);
        }
        private void FavoritesClick(object sender, EventArgs e)
        {
            ShowPage(new FavoritesForm(favorites, OpenPair), favoritesButton);
        }
        private void HistoryClick(object sender, EventArgs e) { ShowPage(new HistoryForm(archive), historyButton); }
        private void LogoutClick(object sender, EventArgs e) { LoggedOut = true; favorites.Clear(); Close(); }
        protected override void OnFormClosed(FormClosedEventArgs e) { favorites.Clear(); base.OnFormClosed(e); }
    }
}
