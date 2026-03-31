namespace LegacyRenewalApp
{
    public class BankTransferPaymentFeeRule : IPaymentFeeRule
    {
        public bool AppliesTo(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "BANK_TRANSFER";
        }

        public decimal Calculate(decimal amountBase, DiscountCalculationResult discountResult)
        {
            discountResult.AddNote("bank transfer fee");
            return amountBase * 0.01m;
        }
    }
}
