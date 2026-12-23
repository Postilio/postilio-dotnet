namespace Postilio.Webhooks;

/// <summary>
/// What Postilio's checks found on a received message. Results are <c>pass</c>, <c>fail</c>, <c>softfail</c>,
/// <c>neutral</c>, <c>none</c>, <c>temperror</c> or <c>permerror</c>.
/// </summary>
public sealed class InboundAuth
{
    /// <summary>SPF of the envelope sender.</summary>
    public InboundSpf? Spf { get; init; }

    /// <summary>Every DKIM signature.</summary>
    public IReadOnlyList<InboundDkim> Dkim { get; init; } = [];

    /// <summary>DMARC of the <c>From</c> domain: trust <see cref="InboundReceivedData.From"/> only when it is <c>pass</c>.</summary>
    public InboundDmarc? Dmarc { get; init; }

    /// <summary>ARC, when the message has a seal; a <c>pass</c> does not turn a DMARC <c>fail</c> into a pass.</summary>
    public InboundArc? Arc { get; init; }
}
