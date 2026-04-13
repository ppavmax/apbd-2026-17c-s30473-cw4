namespace LegacyRenewalApp
{
    public interface IDiscountCalculator
    {
        (decimal Amount, string Notes) Calculate(
            Customer customer, 
            SubscriptionPlan plan, 
            int seatCount, 
            decimal baseAmount, 
            bool useLoyaltyPoints);
    }
}