namespace LegacyRenewalApp
{
    public class DiscountCalculationResult
    {
        public DiscountCalculationResult(decimal discountAmount, string notes)
        {
            DiscountAmount = discountAmount;
            Notes = notes;
        }

        public decimal DiscountAmount { get; private set; }
        public string Notes { get; private set; }

        public void AddDiscount(decimal amount)
        {
            DiscountAmount += amount;
        }

        public void AddNote(string note)
        {
            Notes += $"{note}; ";
        }
    }
}