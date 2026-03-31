using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class DiscountCalculator : IDiscountCalculator
    {
        private readonly IEnumerable<IDiscountRule> _discountRules;

        public DiscountCalculator()
            : this(new IDiscountRule[]
            {
                new SegmentDiscountRule(),
                new LoyaltyDiscountRule(),
                new SeatCountDiscountRule(),
                new LoyaltyPointsDiscountRule()
            })
        {
        }

        public DiscountCalculator(IEnumerable<IDiscountRule> discountRules)
        {
            _discountRules = discountRules;
        }

        public DiscountCalculationResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints)
        {
            var result = new DiscountCalculationResult(0m, string.Empty);

            foreach (var discountRule in _discountRules)
            {
                discountRule.Apply(customer, plan, seatCount, baseAmount, useLoyaltyPoints, result);
            }

            return result;
        }
    }
}