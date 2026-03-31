using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly IBillingGateway _billingGateway;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly ISupportFeeCalculator _supportFeeCalculator;
        private readonly IPaymentFeeCalculator _paymentFeeCalculator;
        private readonly ITaxRateProvider _taxRateProvider;
        private readonly IRenewalInvoiceFactory _renewalInvoiceFactory;

        public SubscriptionRenewalService()
            : this(
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new LegacyBillingGatewayAdapter(),
                new DiscountCalculator(),
                new SupportFeeCalculator(),
                new PaymentFeeCalculator(),
                new TaxRateProvider(),
                new RenewalInvoiceFactory())
        {
        }

        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository subscriptionPlanRepository,
            IBillingGateway billingGateway,
            IDiscountCalculator discountCalculator,
            ISupportFeeCalculator supportFeeCalculator,
            IPaymentFeeCalculator paymentFeeCalculator,
            ITaxRateProvider taxRateProvider,
            IRenewalInvoiceFactory renewalInvoiceFactory)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _subscriptionPlanRepository = subscriptionPlanRepository ?? throw new ArgumentNullException(nameof(subscriptionPlanRepository));
            _billingGateway = billingGateway ?? throw new ArgumentNullException(nameof(billingGateway));
            _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
            _supportFeeCalculator = supportFeeCalculator ?? throw new ArgumentNullException(nameof(supportFeeCalculator));
            _paymentFeeCalculator = paymentFeeCalculator ?? throw new ArgumentNullException(nameof(paymentFeeCalculator));
            _taxRateProvider = taxRateProvider ?? throw new ArgumentNullException(nameof(taxRateProvider));
            _renewalInvoiceFactory = renewalInvoiceFactory ?? throw new ArgumentNullException(nameof(renewalInvoiceFactory));
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            ValidateInputs(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = Normalize(planCode);
            string normalizedPaymentMethod = Normalize(paymentMethod);

            var customer = _customerRepository.GetById(customerId);
            var plan = _subscriptionPlanRepository.GetByCode(normalizedPlanCode);

            ValidateCustomer(customer);

            decimal baseAmount = CalculateBaseAmount(plan, seatCount);

            var discountResult = _discountCalculator.Calculate(
                customer,
                plan,
                seatCount,
                baseAmount,
                useLoyaltyPoints);

            decimal subtotalAfterDiscount = ApplyMinimumDiscountedSubtotal(
                baseAmount - discountResult.DiscountAmount,
                discountResult);

            decimal supportFee = _supportFeeCalculator.Calculate(
                includePremiumSupport,
                normalizedPlanCode,
                discountResult);

            decimal paymentFee = _paymentFeeCalculator.Calculate(
                normalizedPaymentMethod,
                subtotalAfterDiscount,
                supportFee,
                discountResult);

            decimal taxRate = _taxRateProvider.GetTaxRate(customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = ApplyMinimumInvoiceAmount(taxBase + taxAmount, discountResult);

            var invoice = _renewalInvoiceFactory.Create(
                customer,
                normalizedPlanCode,
                normalizedPaymentMethod,
                seatCount,
                baseAmount,
                discountResult.DiscountAmount,
                supportFee,
                paymentFee,
                taxAmount,
                finalAmount,
                discountResult.Notes);

            SaveInvoice(invoice);
            SendEmail(customer, normalizedPlanCode, invoice);

            return invoice;
        }

        private static void ValidateInputs(int customerId, string planCode, int seatCount, string paymentMethod)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Customer id must be positive");
            }

            if (string.IsNullOrWhiteSpace(planCode))
            {
                throw new ArgumentException("Plan code is required");
            }

            if (seatCount <= 0)
            {
                throw new ArgumentException("Seat count must be positive");
            }

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                throw new ArgumentException("Payment method is required");
            }
        }

        private static string Normalize(string value)
        {
            return value.Trim().ToUpperInvariant();
        }

        private static void ValidateCustomer(Customer customer)
        {
            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }
        }

        private static decimal CalculateBaseAmount(SubscriptionPlan plan, int seatCount)
        {
            return (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
        }

        private static decimal ApplyMinimumDiscountedSubtotal(decimal subtotalAfterDiscount, DiscountCalculationResult discountResult)
        {
            if (subtotalAfterDiscount < 300m)
            {
                discountResult.AddNote("minimum discounted subtotal applied");
                return 300m;
            }

            return subtotalAfterDiscount;
        }

        private static decimal ApplyMinimumInvoiceAmount(decimal finalAmount, DiscountCalculationResult discountResult)
        {
            if (finalAmount < 500m)
            {
                discountResult.AddNote("minimum invoice amount applied");
                return 500m;
            }

            return finalAmount;
        }

        private void SaveInvoice(RenewalInvoice invoice)
        {
            _billingGateway.SaveInvoice(invoice);
        }

        private void SendEmail(Customer customer, string normalizedPlanCode, RenewalInvoice invoice)
        {
            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                return;
            }

            string subject = "Subscription renewal invoice";
            string body =
                $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

            _billingGateway.SendEmail(customer.Email, subject, body);
        }
    }
}