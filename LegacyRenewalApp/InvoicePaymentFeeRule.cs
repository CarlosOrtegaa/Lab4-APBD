namespace LegacyRenewalApp
{
    public class InvoicePaymentFeeRule : IPaymentFeeRule
    {
        public bool AppliesTo(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "INVOICE";
        }

        public decimal Calculate(decimal amountBase, DiscountCalculationResult discountResult)
        {
            discountResult.AddNote("invoice payment");
            return 0m;
        }
    }
}