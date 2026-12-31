using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public sealed class RateArchive
    {
        private readonly SortedList<DateTime, RateDay> days = new SortedList<DateTime, RateDay>();
        private readonly IRateReader reader;
        public RateArchive(IRateReader reader) { this.reader = reader; }
        public List<DateTime> Dates { get { return new List<DateTime>(days.Keys); } }
        public RateDay Latest { get { return days.Count == 0 ? null : days.Values[days.Count - 1]; } }
        public RateDay Find(DateTime date)
        {
            RateDay result;
            return days.TryGetValue(date.Date, out result) ? result : null;
        }
        public List<string> LoadDirectory(string directory)
        {
            if (!Directory.Exists(directory)) return new List<string> { "مجلد البيانات غير موجود: " + directory };
            try { return ImportFiles(Directory.GetFiles(directory, "*.json"), null); }
            catch (Exception ex) { return new List<string> { ex.Message }; }
        }
        // عند تكرار التاريخ يعتمد آخر ملف صالح. تحفظ النسخ المستوردة خارج ملفات المشروع.
        public List<string> ImportFiles(IEnumerable<string> files, string saveDirectory)
        {
            var errors = new List<string>();
            foreach (string path in files)
            {
                try
                {
                    RateDay day = reader.Read(path);
                    if (saveDirectory != null)
                    {
                        Directory.CreateDirectory(saveDirectory);
                        string target = Path.Combine(saveDirectory, day.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".json");
                        if (!string.Equals(Path.GetFullPath(path), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                            File.Copy(path, target, true);
                    }
                    days[day.Date] = day;
                }
                catch (Exception ex) { errors.Add(Path.GetFileName(path) + ": " + ex.Message); }
            }
            return errors;
        }
        public List<string> HistoricalCodes()
        {
            return days.Values.SelectMany(day => day.Codes).Where(code => code != "USD").Distinct().OrderBy(code => code).ToList();
        }
        public List<RatePoint> History(string code, DateTime start, DateTime end)
        {
            if (start.Date > end.Date) throw new ArgumentException("تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.");
            var points = new List<RatePoint>();
            foreach (var day in days.Values)
            {
                decimal price;
                if (day.Date >= start.Date && day.Date <= end.Date && day.TryGetRate(code, out price))
                    points.Add(new RatePoint(day.Date, price));
            }
            return points;
        }
    }
}
