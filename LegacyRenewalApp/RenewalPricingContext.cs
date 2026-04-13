namespace LegacyRenewalApp
{
    public class RenewalPricingContext
    {
        public Customer Customer { get; init; } = new Customer();
        public SubscriptionPlan Plan { get; init; } = new SubscriptionPlan();
        public int SeatCount { get; init; }
        public bool IncludePremiumSupport { get; init; }
        public bool UseLoyaltyPoints { get; init; }
        public string NormalizedPlanCode { get; init; } = string.Empty;
        public string NormalizedPaymentMethod { get; init; } = string.Empty;
    }
}
