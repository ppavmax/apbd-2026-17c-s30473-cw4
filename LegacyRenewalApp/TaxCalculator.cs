using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class TaxCalculator : ITaxCalculator
    {
        private static readonly Dictionary<string, decimal> TaxRates = new()
        {
            { "Poland", 0.23m },
            { "Germany", 0.19m },
            { "Czech Republic", 0.21m },
            { "Norway", 0.25m }
        };

        public decimal GetRate(string country) => 
            TaxRates.TryGetValue(country, out var rate) ? rate : 0.20m;
    }
}