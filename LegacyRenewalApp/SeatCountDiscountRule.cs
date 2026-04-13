namespace LegacyRenewalApp
{
    public class SeatCountDiscountRule : IDiscountRule
    {
        public DiscountRuleResult Calculate(DiscountRuleContext context)
        {
            if (context.SeatCount >= 50)
            {
                return Build(context.BaseAmount * 0.12m, "large team discount");
            }

            if (context.SeatCount >= 20)
            {
                return Build(context.BaseAmount * 0.08m, "medium team discount");
            }

            if (context.SeatCount >= 10)
            {
                return Build(context.BaseAmount * 0.04m, "small team discount");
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
