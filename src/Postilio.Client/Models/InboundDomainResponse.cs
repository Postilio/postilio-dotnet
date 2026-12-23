namespace Postilio;

/// <summary>A receiving domain: a name your project takes mail on.</summary>
public sealed class InboundDomainResponse
{
    /// <summary>The domain id.</summary>
    public Guid Id { get; init; }

    /// <summary>The host name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Whether it takes mail. See <see cref="InboundDomainStatuses"/>.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>When its DNS was last checked.</summary>
    public DateTimeOffset? CheckedAt { get; init; }

    /// <summary>The verified sending domain of the project that proves it; null for a domain proven with a TXT token.</summary>
    public string? SendingDomain { get; init; }

    /// <summary>What to add at your DNS provider: the TXT token when it needs one, and the MX record.</summary>
    public IReadOnlyList<DnsRecord> Records { get; init; } = [];

    /// <summary>The MX records at the last check, as <c>10 host</c>.</summary>
    public IReadOnlyList<string> MxFound { get; init; } = [];

    /// <summary><c>mx_shared_priority</c>, <c>mx_lower_priority_elsewhere</c>, <c>null_mx</c>, <c>mx_is_cname</c> or <c>name_taken</c>.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>When it was added.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>Since when its MX record or proof is missing.</summary>
    public DateTimeOffset? FailingSince { get; init; }

    /// <summary>Since when its mail is refused.</summary>
    public DateTimeOffset? SuspendedSince { get; init; }
}
