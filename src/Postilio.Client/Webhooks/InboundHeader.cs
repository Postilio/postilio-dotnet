namespace Postilio.Webhooks;

/// <summary>A header of a received message, decoded.</summary>
public sealed class InboundHeader
{
    /// <summary>The header's name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>The header's value.</summary>
    public string Value { get; init; } = string.Empty;
}
