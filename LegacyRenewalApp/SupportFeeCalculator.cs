namespace LegacyRenewalApp
{
    public class SupportFeeCalculator : ISupportFeeCalculator
    {
        public decimal Calculate(bool includePremiumSupport, string normalizedPlanCode, DiscountCalculationResult discountResult)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            discountResult.AddNote("premium support included");

            if (normalizedPlanCode == "START")
            {
                return 250m;
            }

            if (normalizedPlanCode == "PRO")
            {
                return 400m;
            }

            if (normalizedPlanCode == "ENTERPRISE")
            {
                return 700m;
            }

            return 0m;
        }
    }
}