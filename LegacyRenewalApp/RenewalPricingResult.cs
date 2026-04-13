namespace LegacyRenewalApp
{
    public class RenewalPricingResult
    {
        public decimal BaseAmount { get; init; }
        public decimal DiscountAmount { get; init; }
        public decimal SupportFee { get; init; }
        public decimal PaymentFee { get; init; }
        public decimal TaxAmount { get; init; }
        public decimal FinalAmount { get; init; }
        public string Notes { get; init; } = string.Empty;
    }
}
