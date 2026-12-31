using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public sealed class ConversionService
    {
        public decimal ConvertAmount(RateDay day, decimal amount, string from, string to)
        {
            if (day == null) throw new InvalidOperationException("لا توجد أسعار متاحة.");
            if (amount < 0) throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");
            // الأسعار مخزنة بوحدات العملة لكل دولار.
            return amount * (day.GetRate(to) / day.GetRate(from));
        }
    }
    public sealed class FavoritesService
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();
        public List<Tuple<string, string>> Pairs { get { return new List<Tuple<string, string>>(pairs); } }
        public bool Add(string from, string to)
        {
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to)) throw new ArgumentException("اختر العملتين.");
            var pair = Tuple.Create(from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }
        public bool Remove(string from, string to) { return pairs.Remove(Tuple.Create(from, to)); }
        public void Clear() { pairs.Clear(); }
    }
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> names = new Dictionary<string, string> {
            {"USD","دولار أمريكي"},{"ILS","شيكل إسرائيلي"},{"JOD","دينار أردني"},{"EGP","جنيه مصري"},
            {"SAR","ريال سعودي"},{"AED","درهم إماراتي"},{"KWD","دينار كويتي"},{"QAR","ريال قطري"},
            {"BHD","دينار بحريني"},{"OMR","ريال عماني"},{"TRY","ليرة تركية"}
        };
        public static string Get(string code)
        {
            string name;
            return names.TryGetValue(code, out name) ? name : code;
        }
    }
}
