namespace LegacyRenewalApp
{
    public class DiscountRuleContext
    {
        public Customer Customer { get; init; } = new Customer();
        public SubscriptionPlan Plan { get; init; } = new SubscriptionPlan();
        public int SeatCount { get; init; }
        public decimal BaseAmount { get; init; }
        public bool UseLoyaltyPoints { get; init; }
    }
}
