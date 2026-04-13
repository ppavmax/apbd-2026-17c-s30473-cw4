namespace LegacyRenewalApp
{
    public interface ISubscriptionRenewalValidator
    {
        void Validate(int customerId, string planCode, int seatCount, 
            string paymentMethod, Customer customer);
    }
}