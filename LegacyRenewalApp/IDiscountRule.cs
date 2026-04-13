namespace LegacyRenewalApp
{
    public interface IDiscountRule
    {
        DiscountRuleResult Calculate(DiscountRuleContext context);
    }
}
