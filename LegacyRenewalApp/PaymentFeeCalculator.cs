using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class PaymentFeeCalculator : IPaymentFeeCalculator
    {
        private readonly IEnumerable<IPaymentFeeRule> _paymentFeeRules;

        public PaymentFeeCalculator()
            : this(new IPaymentFeeRule[]
            {
                new CardPaymentFeeRule(),
                new BankTransferPaymentFeeRule(),
                new PaypalPaymentFeeRule(),
                new InvoicePaymentFeeRule()
            })
        {
        }

        public PaymentFeeCalculator(IEnumerable<IPaymentFeeRule> paymentFeeRules)
        {
            _paymentFeeRules = paymentFeeRules;
        }

        public decimal Calculate(
            string normalizedPaymentMethod,
            decimal subtotalAfterDiscount,
            decimal supportFee,
            DiscountCalculationResult discountResult)
        {
            decimal amountBase = subtotalAfterDiscount + supportFee;

            foreach (var paymentFeeRule in _paymentFeeRules)
            {
                if (paymentFeeRule.AppliesTo(normalizedPaymentMethod))
                {
                    return paymentFeeRule.Calculate(amountBase, discountResult);
                }
            }

            throw new ArgumentException("Unsupported payment method");
        }
    }
}