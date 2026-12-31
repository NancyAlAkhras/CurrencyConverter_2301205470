using System;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            CultureInfo culture = new CultureInfo("en-GB");
            culture.DateTimeFormat.Calendar = new GregorianCalendar();
            culture.DateTimeFormat.ShortDatePattern = "dd-MM-yyyy";

            Thread.CurrentThread.CurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string imported = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "NancyCurrencyConverter", "Data");

            var archive = new RateArchive(new JsonRateReader());

            var startupErrors = archive.LoadDirectory(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"));

            if (Directory.Exists(imported))
                startupErrors.AddRange(
                    archive.LoadDirectory(imported));

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                if (startupErrors.Count > 0)
                {
                    MessageBox.Show(
                        string.Join("\n", startupErrors),
                        "تنبيه قراءة البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    startupErrors.Clear();
                }

                using (var main = new MainForm(archive, imported))
                {
                    main.ShowDialog();

                    if (!main.LoggedOut)
                        return;
                }
            }
        }
    }
}
