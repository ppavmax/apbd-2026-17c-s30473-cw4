namespace LegacyRenewalApp
{
    public interface IPaymentFeeCalculator
    {
        (decimal Amount, string Note) Calculate(string paymentMethod, decimal subtotal);
    }
}