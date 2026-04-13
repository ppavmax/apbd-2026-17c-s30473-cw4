using System;
using System.Collections.Generic;
using System.Linq;

namespace LegacyRenewalApp
{
    public class DiscountCalculator : IDiscountCalculator
    {
        public (decimal Amount, string Notes) Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints)
        {
            var notes = new List<string>();
            decimal discount = 0m;

            // Segment discount
            discount += ApplySegmentDiscount(customer.Segment, plan, baseAmount, notes);
            
            // Loyalty discount
            discount += ApplyLoyaltyDiscount(customer.YearsWithCompany, baseAmount, notes);
            
            // Team size discount
            discount += ApplyTeamSizeDiscount(seatCount, baseAmount, notes);
            
            // Loyalty points
            if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int points = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
                discount += points;
                notes.Add($"loyalty points used: {points}");
            }

            return (Math.Round(discount, 2, MidpointRounding.AwayFromZero), 
                    string.Join("; ", notes));
        }

        private decimal ApplySegmentDiscount(string segment, SubscriptionPlan plan, 
            decimal baseAmount, List<string> notes)
        {
            if (segment == "Silver")
            {
                notes.Add("silver discount");
                return baseAmount * 0.05m;
            }
            if (segment == "Gold")
            {
                notes.Add("gold discount");
                return baseAmount * 0.10m;
            }
            if (segment == "Platinum")
            {
                notes.Add("platinum discount");
                return baseAmount * 0.15m;
            }
            if (segment == "Education" && plan.IsEducationEligible)
            {
                notes.Add("education discount");
                return baseAmount * 0.20m;
            }
            return 0m;
        }

        private decimal ApplyLoyaltyDiscount(int years, decimal baseAmount, List<string> notes)
        {
            if (years >= 5)
            {
                notes.Add("long-term loyalty discount");
                return baseAmount * 0.07m;
            }
            if (years >= 2)
            {
                notes.Add("basic loyalty discount");
                return baseAmount * 0.03m;
            }
            return 0m;
        }

        private decimal ApplyTeamSizeDiscount(int seats, decimal baseAmount, List<string> notes)
        {
            if (seats >= 50)
            {
                notes.Add("large team discount");
                return baseAmount * 0.12m;
            }
            if (seats >= 20)
            {
                notes.Add("medium team discount");
                return baseAmount * 0.08m;
            }
            if (seats >= 10)
            {
                notes.Add("small team discount");
                return baseAmount * 0.04m;
            }
            return 0m;
        }
    }
}