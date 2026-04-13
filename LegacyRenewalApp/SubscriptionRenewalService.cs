using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly RenewalInputValidator _inputValidator;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly RenewalPricingCalculator _pricingCalculator;
        private readonly RenewalInvoiceFactory _invoiceFactory;
        private readonly IBillingGateway _billingGateway;

        public SubscriptionRenewalService()
            : this(
                new RenewalInputValidator(),
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                CreatePricingCalculator(),
                CreateInvoiceFactory(),
                new LegacyBillingGatewayAdapter())
        {
        }

        public SubscriptionRenewalService(
            RenewalInputValidator inputValidator,
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            RenewalPricingCalculator pricingCalculator,
            RenewalInvoiceFactory invoiceFactory,
            IBillingGateway billingGateway)
        {
            _inputValidator = inputValidator;
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _pricingCalculator = pricingCalculator;
            _invoiceFactory = invoiceFactory;
            _billingGateway = billingGateway;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _inputValidator.Validate(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            var pricing = _pricingCalculator.Calculate(new RenewalPricingContext
            {
                Customer = customer,
                Plan = plan,
                SeatCount = seatCount,
                IncludePremiumSupport = includePremiumSupport,
                UseLoyaltyPoints = useLoyaltyPoints,
                NormalizedPlanCode = normalizedPlanCode,
                NormalizedPaymentMethod = normalizedPaymentMethod
            });

            var invoice = _invoiceFactory.Create(
                customerId,
                customer,
                normalizedPlanCode,
                normalizedPaymentMethod,
                seatCount,
                pricing);

            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                _billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }

        private static RenewalPricingCalculator CreatePricingCalculator()
        {
            var rules = new List<IDiscountRule>
            {
                new SegmentDiscountRule(),
                new TenureDiscountRule(),
                new SeatCountDiscountRule(),
                new LoyaltyPointsDiscountRule()
            };

            return new RenewalPricingCalculator(new DiscountCalculator(rules));
        }

        private static RenewalInvoiceFactory CreateInvoiceFactory()
        {
            var clock = new SystemClock();
            return new RenewalInvoiceFactory(new InvoiceNumberGenerator(clock), clock);
        }
    }
}
