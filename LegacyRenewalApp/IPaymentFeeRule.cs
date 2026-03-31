namespace LegacyRenewalApp
{
    public interface IPaymentFeeRule
    {
        bool AppliesTo(string normalizedPaymentMethod);

        decimal Calculate(decimal amountBase, DiscountCalculationResult discountResult);
    }
}