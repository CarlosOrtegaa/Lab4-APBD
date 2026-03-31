namespace LegacyRenewalApp
{
    public class PaypalPaymentFeeRule : IPaymentFeeRule
    {
        public bool AppliesTo(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "PAYPAL";
        }

        public decimal Calculate(decimal amountBase, DiscountCalculationResult discountResult)
        {
            discountResult.AddNote("paypal fee");
            return amountBase * 0.035m;
        }
    }
}