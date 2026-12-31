using System;
using System.IO;
using System.Linq;
using CurrencyConverter.Services;

namespace CurrencyConverter.Tests
{
    internal static class Program
    {
        private static int count;
        private static void Check(bool condition, string name)
        {
            if (!condition) throw new Exception("FAIL: " + name);
            count++;
            Console.WriteLine("PASS: " + name);
        }
        private static void Reject(Action action, string name)
        {
            try { action(); }
            catch (Exception) { Check(true, name); return; }
            Check(false, name);
        }
        private static int Main()
        {
            string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try
            {
                var archive = new RateArchive(new JsonRateReader());
                string data = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                Check(archive.LoadDirectory(data).Count == 0, "load original files");
                Check(archive.Dates.Count == 5, "five dates");
                Check(archive.Latest.Codes.Count == 11, "eleven currencies");
                Check(archive.Find(new DateTime(2026, 12, 1)).GetRate("ILS") == 3.2482m, "day 1 ILS");
                Check(archive.Latest.GetRate("ILS") == 3.2839m, "latest day 5");
                var svc = new ConversionService();
                Check(svc.ConvertAmount(archive.Latest, 100m, "USD", "ILS") == 328.3900m, "direct conversion");
                Check(Math.Round(svc.ConvertAmount(archive.Latest, 100m, "ILS", "USD"), 4) == 30.4516m, "reverse conversion");
                Check(Math.Round(svc.ConvertAmount(archive.Find(new DateTime(2026,12,1)), 1000m, "ILS", "JOD"), 2) == 218.27m, "cross conversion");
                Check(svc.ConvertAmount(archive.Latest, 0m, "USD", "ILS") == 0m, "zero amount");
                Check(svc.ConvertAmount(archive.Latest, 7m, "ILS", "ILS") == 7m, "same currency");
                Reject(() => svc.ConvertAmount(archive.Latest, -1m, "USD", "ILS"), "negative amount");
                Reject(() => svc.ConvertAmount(archive.Latest, 1m, "XXX", "ILS"), "unavailable currency");
                var fav = new FavoritesService();
                Check(fav.Add("USD", "ILS") && !fav.Add("USD", "ILS") && fav.Pairs.Count == 1, "duplicate favorites");
                Check(fav.Add("ILS", "USD") && fav.Remove("ILS","USD"), "distinct reverse pair and remove");
                fav.Clear(); Check(fav.Pairs.Count == 0, "session clear");
                Check(!archive.HistoricalCodes().Contains("USD"), "exclude USD");
                var history = archive.History("ILS", new DateTime(2026,12,1), new DateTime(2026,12,5));
                Check(history.Count == 5 && history.Max(p=>p.Value) == 3.2904m, "five historical points and maximum");
                Check(history.Min(p=>p.Value) == 3.2482m && Math.Round(history.Average(p=>p.Value),4) == 3.2693m, "minimum and mean");
                Check(archive.History("ILS", new DateTime(2026,12,7), new DateTime(2026,12,9)).Count == 0, "no invented missing data");
                Reject(()=>archive.History("ILS",new DateTime(2026,12,5),new DateTime(2026,12,1)), "inverted period");
                var reader = new JsonRateReader();
                string invalid = Path.Combine(temp, "invalid.json");
                string[] bad = {
                    "{invalid",
                    "{\"date\":\"2026-02-30\",\"base\":\"USD\",\"rates\":{\"USD\":1}}",
                    "{\"date\":\"2026-12-06\",\"base\":\"EUR\",\"rates\":{\"USD\":1}}",
                    "{\"date\":\"2026-12-06\",\"base\":\"USD\",\"rates\":{\"USD\":2}}",
                    "{\"date\":\"2026-12-06\",\"base\":\"USD\",\"rates\":{\"ILS\":3}}",
                    "{\"date\":\"2026-12-06\",\"base\":\"USD\",\"rates\":{\"USD\":1,\"ILS\":-3}}",
                    "{\"date\":\"2026-12-06\",\"base\":\"USD\",\"rates\":{\"USD\":1,\"ILS\":\"3\"}}"
                };
                foreach (string input in bad)
                {
                    File.WriteAllText(invalid, input);
                    Reject(()=>reader.Read(invalid), "reject invalid JSON data");
                }
                string valid = Path.Combine(temp, "new.json");
                File.WriteAllText(valid, "{\"date\":\"2026-12-07\",\"base\":\"USD\",\"rates\":{\"USD\":1,\"ILS\":3.4}}");
                string stored = Path.Combine(temp,"imported");
                Check(archive.ImportFiles(new[]{invalid,valid},stored).Count == 1, "partial multi-file import");
                Check(archive.Latest.Date == new DateTime(2026,12,7) && File.Exists(Path.Combine(stored,"2026-12-07.json")), "import saved and latest updated");
                Check(archive.History("ILS",new DateTime(2026,12,5),new DateTime(2026,12,7)).Count==2,"skip gap");
                Console.WriteLine("Passed " + count + " tests"); return 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e); return 1; }
            finally { Directory.Delete(temp, true); }
        }
    }
}
