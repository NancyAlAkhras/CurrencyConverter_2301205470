using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface IRateReader { RateDay Read(string path); }

    // واجهة مجردة مشتركة لقراءة الملفات؛ التنفيذ الخاص بـ JSON يطبق الدالة.
    public abstract class RateFileReader : IRateReader
    {
        public RateDay Read(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("مسار غير صالح.");
            return Parse(File.ReadAllText(path));
        }
        protected abstract RateDay Parse(string content);
    }

    public sealed class JsonRateReader : RateFileReader
    {
        protected override RateDay Parse(string content)
        {
            var root = new JavaScriptSerializer().DeserializeObject(content) as Dictionary<string, object>;
            if (root == null || !root.ContainsKey("date") || !root.ContainsKey("base") || !root.ContainsKey("rates"))
                throw new FormatException("حقول date و base و rates مطلوبة.");
            DateTime date;
            if (!(root["date"] is string) || !DateTime.TryParseExact((string)root["date"], "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new FormatException("صيغة التاريخ يجب أن تكون yyyy-MM-dd.");
            if (date < new DateTime(1753, 1, 1) || date > new DateTime(9998, 12, 31)) throw new FormatException("التاريخ خارج النطاق المدعوم.");
            if (!object.Equals(root["base"], "USD")) throw new FormatException("العملة المرجعية يجب أن تكون USD.");
            var raw = root["rates"] as Dictionary<string, object>;
            if (raw == null || raw.Count == 0) throw new FormatException("لا توجد أسعار.");
            var rates = new Dictionary<string, decimal>(StringComparer.Ordinal);
            foreach (var pair in raw)
            {
                if (!Regex.IsMatch(pair.Key, "^[A-Z]{3}$")) throw new FormatException("رمز عملة غير صالح: " + pair.Key);
                if (!(pair.Value is int || pair.Value is long || pair.Value is decimal || pair.Value is double))
                    throw new FormatException("السعر يجب أن يكون رقماً: " + pair.Key);
                decimal price = Convert.ToDecimal(pair.Value, CultureInfo.InvariantCulture);
                if (price <= 0) throw new FormatException("السعر يجب أن يكون موجباً: " + pair.Key);
                rates.Add(pair.Key, price);
            }
            return new RateDay(date, rates);
        }
    }
}
