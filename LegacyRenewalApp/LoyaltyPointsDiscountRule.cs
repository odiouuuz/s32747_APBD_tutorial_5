namespace LegacyRenewalApp
{
    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public DiscountRuleResult Calculate(DiscountRuleContext context)
        {
            if (!context.UseLoyaltyPoints || context.Customer.LoyaltyPoints <= 0)
            {
                return Build(0m, string.Empty);
            }

            int pointsToUse = context.Customer.LoyaltyPoints > 200 ? 200 : context.Customer.LoyaltyPoints;
            return Build(pointsToUse, $"loyalty points used: {pointsToUse}");
        }

        private static DiscountRuleResult Build(decimal amount, string note)
        {
            return new DiscountRuleResult
            {
                Amount = amount,
                Note = note
            };
        }
    }
}
