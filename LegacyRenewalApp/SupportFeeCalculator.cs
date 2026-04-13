using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SupportFeeCalculator : ISupportFeeCalculator
    {
        private static readonly Dictionary<string, decimal> SupportFees = new()
        {
            { "START", 250m },
            { "PRO", 400m },
            { "ENTERPRISE", 700m }
        };

        public (decimal Amount, string Note) Calculate(string planCode, bool includePremiumSupport)
        {
            if (!includePremiumSupport || !SupportFees.TryGetValue(planCode, out var fee))
                return (0m, string.Empty);

            return (fee, "premium support included");
        }
    }
}