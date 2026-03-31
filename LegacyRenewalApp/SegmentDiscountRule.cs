namespace LegacyRenewalApp
{
    public class SegmentDiscountRule : IDiscountRule
    {
        public void Apply(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            DiscountCalculationResult result)
        {
            if (customer.Segment == "Silver")
            {
                result.AddDiscount(baseAmount * 0.05m);
                result.AddNote("silver discount");
            }
            else if (customer.Segment == "Gold")
            {
                result.AddDiscount(baseAmount * 0.10m);
                result.AddNote("gold discount");
            }
            else if (customer.Segment == "Platinum")
            {
                result.AddDiscount(baseAmount * 0.15m);
                result.AddNote("platinum discount");
            }
            else if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                result.AddDiscount(baseAmount * 0.20m);
                result.AddNote("education discount");
            }
        }
    }
}