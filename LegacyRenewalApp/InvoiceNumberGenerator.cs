using System;

namespace LegacyRenewalApp
{
    public class InvoiceNumberGenerator
    {
        private readonly IClock _clock;

        public InvoiceNumberGenerator(IClock clock)
        {
            _clock = clock;
        }

        public string Generate(int customerId, string normalizedPlanCode)
        {
            return $"INV-{_clock.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}";
        }
    }
}
