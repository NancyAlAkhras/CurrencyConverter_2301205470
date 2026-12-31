using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public sealed class RateDay
    {
        private readonly Dictionary<string, decimal> rates;
        public DateTime Date { get; private set; }
        public RateDay(DateTime date, Dictionary<string, decimal> values)
        {
            if (values == null || !values.ContainsKey("USD") || values["USD"] != 1m)
                throw new ArgumentException("يجب أن يكون سعر الدولار 1.");
            foreach (var pair in values)
                if (pair.Value <= 0) throw new ArgumentException("يجب أن تكون الأسعار موجبة.");
            Date = date.Date;
            rates = new Dictionary<string, decimal>(values, StringComparer.Ordinal);
        }
        public List<string> Codes { get { return new List<string>(rates.Keys); } }
        public bool TryGetRate(string code, out decimal value)
        {
            value = 0;
            return code != null && rates.TryGetValue(code, out value);
        }
        public decimal GetRate(string code)
        {
            decimal value;
            if (!TryGetRate(code, out value)) throw new ArgumentException("العملة غير متوفرة.");
            return value;
        }
    }
    public sealed class RatePoint
    {
        public DateTime Date { get; private set; }
        public decimal Value { get; private set; }
        public RatePoint(DateTime date, decimal value) { Date = date; Value = value; }
    }
}
