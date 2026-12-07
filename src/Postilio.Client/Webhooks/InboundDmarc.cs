namespace Postilio.Webhooks;

/// <summary>The DMARC check of a received message's <c>From</c> domain.</summary>
public sealed class InboundDmarc
{
    /// <summary>The result: <c>pass</c>, <c>fail</c>, <c>none</c>, <c>temperror</c> or <c>permerror</c>.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>The domain's published policy: <c>none</c>, <c>quarantine</c> or <c>reject</c>; null without one.</summary>
    public string? Policy { get; init; }

    /// <summary>True when SPF or DKIM passed aligned with <c>From</c>.</summary>
    public bool Aligned { get; init; }
}
