namespace LegacyRenewalApp
{
    public interface ISupportFeeCalculator
    {
        (decimal Amount, string Note) Calculate(string planCode, bool includePremiumSupport);
    }
}