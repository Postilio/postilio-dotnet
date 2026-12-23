namespace Postilio;

/// <summary>The status of a receiving domain. Postilio may add values.</summary>
public static class InboundDomainStatuses
{
    /// <summary>Waiting for its proof or its MX record.</summary>
    public const string Pending = "pending";

    /// <summary>Takes mail.</summary>
    public const string Active = "active";

    /// <summary>Its MX record or proof went missing; it still takes mail for a while.</summary>
    public const string Failing = "failing";

    /// <summary>Its proof was gone too long; mail is refused.</summary>
    public const string Suspended = "suspended";
}
