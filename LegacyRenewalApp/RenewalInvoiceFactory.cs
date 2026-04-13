namespace LegacyRenewalApp
{
    public class RenewalInvoiceFactory
    {
        private readonly InvoiceNumberGenerator _invoiceNumberGenerator;
        private readonly IClock _clock;

        public RenewalInvoiceFactory(InvoiceNumberGenerator invoiceNumberGenerator, IClock clock)
        {
            _invoiceNumberGenerator = invoiceNumberGenerator;
            _clock = clock;
        }

        public RenewalInvoice Create(
            int customerId,
            Customer customer,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            int seatCount,
            RenewalPricingResult pricing)
        {
            return new RenewalInvoice
            {
                InvoiceNumber = _invoiceNumberGenerator.Generate(customerId, normalizedPlanCode),
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = pricing.BaseAmount,
                DiscountAmount = pricing.DiscountAmount,
                SupportFee = pricing.SupportFee,
                PaymentFee = pricing.PaymentFee,
                TaxAmount = pricing.TaxAmount,
                FinalAmount = pricing.FinalAmount,
                Notes = pricing.Notes,
                GeneratedAt = _clock.UtcNow
            };
        }
    }
}
