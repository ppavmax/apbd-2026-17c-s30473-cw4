using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class PaymentFeeCalculator : IPaymentFeeCalculator
    {
        private static readonly Dictionary<string, decimal> PaymentFeeRates = new()
        {
            { "CARD", 0.02m },
            { "BANK_TRANSFER", 0.01m },
            { "PAYPAL", 0.035m },
            { "INVOICE", 0m }
        };

        public (decimal Amount, string Note) Calculate(string paymentMethod, decimal subtotal)
        {
            if (!PaymentFeeRates.TryGetValue(paymentMethod, out var rate))
                throw new ArgumentException("Unsupported payment method");

            var note = paymentMethod switch
            {
                "CARD" => "card payment fee",
                "BANK_TRANSFER" => "bank transfer fee",
                "PAYPAL" => "paypal fee",
                "INVOICE" => "invoice payment",
                _ => string.Empty
            };

            return (Math.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero), note);
        }
    }
}