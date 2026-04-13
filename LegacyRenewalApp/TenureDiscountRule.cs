namespace LegacyRenewalApp
{
    public class TenureDiscountRule : IDiscountRule
    {
        public DiscountRuleResult Calculate(DiscountRuleContext context)
        {
            if (context.Customer.YearsWithCompany >= 5)
            {
                return Build(context.BaseAmount * 0.07m, "long-term loyalty discount");
            }

            if (context.Customer.YearsWithCompany >= 2)
            {
                return Build(context.BaseAmount * 0.03m, "basic loyalty discount");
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
