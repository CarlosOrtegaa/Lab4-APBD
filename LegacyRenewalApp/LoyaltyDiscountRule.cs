namespace LegacyRenewalApp
{
    public class LoyaltyDiscountRule : IDiscountRule
    {
        public void Apply(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            DiscountCalculationResult result)
        {
            if (customer.YearsWithCompany >= 5)
            {
                result.AddDiscount(baseAmount * 0.07m);
                result.AddNote("long-term loyalty discount");
            }
            else if (customer.YearsWithCompany >= 2)
            {
                result.AddDiscount(baseAmount * 0.03m);
                result.AddNote("basic loyalty discount");
            }
        }
    }
}