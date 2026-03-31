namespace LegacyRenewalApp
{
    public class CardPaymentFeeRule : IPaymentFeeRule
    {
        public bool AppliesTo(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "CARD";
        }

        public decimal Calculate(decimal amountBase, DiscountCalculationResult discountResult)
        {
            discountResult.AddNote("card payment fee");
            return amountBase * 0.02m;
        }
    }
}