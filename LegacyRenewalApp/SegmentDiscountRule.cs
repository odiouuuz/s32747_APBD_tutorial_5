namespace LegacyRenewalApp
{
    public class SegmentDiscountRule : IDiscountRule
    {
        public DiscountRuleResult Calculate(DiscountRuleContext context)
        {
            if (context.Customer.Segment == "Silver")
            {
                return Build(context.BaseAmount * 0.05m, "silver discount");
            }

            if (context.Customer.Segment == "Gold")
            {
                return Build(context.BaseAmount * 0.10m, "gold discount");
            }

            if (context.Customer.Segment == "Platinum")
            {
                return Build(context.BaseAmount * 0.15m, "platinum discount");
            }

            if (context.Customer.Segment == "Education" && context.Plan.IsEducationEligible)
            {
                return Build(context.BaseAmount * 0.20m, "education discount");
            }

            return Build(0m, string.Empty);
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
