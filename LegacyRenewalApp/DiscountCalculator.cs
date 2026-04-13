using System.Collections.Generic;
using System.Text;

namespace LegacyRenewalApp
{
    public class DiscountCalculator
    {
        private readonly IReadOnlyList<IDiscountRule> _rules;

        public DiscountCalculator(IReadOnlyList<IDiscountRule> rules)
        {
            _rules = rules;
        }

        public DiscountRuleResult Calculate(DiscountRuleContext context)
        {
            decimal totalDiscount = 0m;
            var notesBuilder = new StringBuilder();

            foreach (var rule in _rules)
            {
                var result = rule.Calculate(context);
                totalDiscount += result.Amount;

                if (!string.IsNullOrWhiteSpace(result.Note))
                {
                    notesBuilder.Append(result.Note);
                    notesBuilder.Append("; ");
                }
            }

            return new DiscountRuleResult
            {
                Amount = totalDiscount,
                Note = notesBuilder.ToString()
            };
        }
    }
}
