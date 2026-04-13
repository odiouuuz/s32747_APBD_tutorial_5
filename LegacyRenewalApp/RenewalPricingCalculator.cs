using System;
using System.Collections.Generic;
using System.Text;

namespace LegacyRenewalApp
{
    public class RenewalPricingCalculator
    {
        private readonly DiscountCalculator _discountCalculator;

        public RenewalPricingCalculator(DiscountCalculator discountCalculator)
        {
            _discountCalculator = discountCalculator;
        }

        public RenewalPricingResult Calculate(RenewalPricingContext context)
        {
            decimal baseAmount = (context.Plan.MonthlyPricePerSeat * context.SeatCount * 12m) + context.Plan.SetupFee;

            var discountContext = new DiscountRuleContext
            {
                Customer = context.Customer,
                Plan = context.Plan,
                SeatCount = context.SeatCount,
                BaseAmount = baseAmount,
                UseLoyaltyPoints = context.UseLoyaltyPoints
            };

            var notesBuilder = new StringBuilder();
            var discountResult = _discountCalculator.Calculate(discountContext);
            notesBuilder.Append(discountResult.Note);

            decimal subtotalAfterDiscount = baseAmount - discountResult.Amount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notesBuilder.Append("minimum discounted subtotal applied; ");
            }

            decimal supportFee = CalculateSupportFee(context.IncludePremiumSupport, context.NormalizedPlanCode);
            if (context.IncludePremiumSupport)
            {
                notesBuilder.Append("premium support included; ");
            }

            decimal paymentFee = CalculatePaymentFee(context.NormalizedPaymentMethod, subtotalAfterDiscount + supportFee, notesBuilder);

            decimal taxRate = ResolveTaxRate(context.Customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notesBuilder.Append("minimum invoice amount applied; ");
            }

            return new RenewalPricingResult
            {
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountResult.Amount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notesBuilder.ToString().Trim()
            };
        }

        private static decimal CalculateSupportFee(bool includePremiumSupport, string normalizedPlanCode)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            var feesByPlan = new Dictionary<string, decimal>
            {
                ["START"] = 250m,
                ["PRO"] = 400m,
                ["ENTERPRISE"] = 700m
            };

            if (feesByPlan.TryGetValue(normalizedPlanCode, out decimal supportFee))
            {
                return supportFee;
            }

            return 0m;
        }

        private static decimal CalculatePaymentFee(string normalizedPaymentMethod, decimal amountBase, StringBuilder notesBuilder)
        {
            if (normalizedPaymentMethod == "CARD")
            {
                notesBuilder.Append("card payment fee; ");
                return amountBase * 0.02m;
            }

            if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                notesBuilder.Append("bank transfer fee; ");
                return amountBase * 0.01m;
            }

            if (normalizedPaymentMethod == "PAYPAL")
            {
                notesBuilder.Append("paypal fee; ");
                return amountBase * 0.035m;
            }

            if (normalizedPaymentMethod == "INVOICE")
            {
                notesBuilder.Append("invoice payment; ");
                return 0m;
            }

            throw new ArgumentException("Unsupported payment method");
        }

        private static decimal ResolveTaxRate(string country)
        {
            var taxRates = new Dictionary<string, decimal>
            {
                ["Poland"] = 0.23m,
                ["Germany"] = 0.19m,
                ["Czech Republic"] = 0.21m,
                ["Norway"] = 0.25m
            };

            if (taxRates.TryGetValue(country, out decimal taxRate))
            {
                return taxRate;
            }

            return 0.20m;
        }
    }
}
