namespace Postilio;

/// <summary>The statuses of a sending domain.</summary>
public static class DomainStatuses
{
    /// <summary>Not all records found yet; nothing can be sent from it.</summary>
    public const string Pending = "pending";

    /// <summary>
    /// It sends as verified, but the DKIM record of its second selector is not found yet. Treat it as able to send: a
    /// check for <see cref="Verified"/> alone misses it.
    /// </summary>
    public const string PartiallyVerified = "partially_verified";

    /// <summary>All records found.</summary>
    public const string Verified = "verified";

    /// <summary>A record went missing; it keeps sending for 72 hours after <see cref="DomainResponse.FailingSince"/>.</summary>
    public const string Failing = "failing";
}
