using System;

namespace LegacyRenewalApp
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }
}
