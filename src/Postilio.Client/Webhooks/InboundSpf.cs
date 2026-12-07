namespace Postilio.Webhooks;

/// <summary>The SPF check of a received message.</summary>
public sealed class InboundSpf
{
    /// <summary>The result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>The domain checked: the envelope sender's; null for a bounce.</summary>
    public string? Domain { get; init; }
}
