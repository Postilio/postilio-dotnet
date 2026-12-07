namespace Postilio.Webhooks;

/// <summary>One DKIM signature of a received message.</summary>
public sealed class InboundDkim
{
    /// <summary>The result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>The signing domain (<c>d=</c>).</summary>
    public string? Domain { get; init; }

    /// <summary>The selector (<c>s=</c>).</summary>
    public string? Selector { get; init; }

    /// <summary>True when it passed for the <c>From</c> domain, or a parent or child of it.</summary>
    public bool Aligned { get; init; }
}
