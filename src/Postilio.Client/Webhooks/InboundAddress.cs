namespace Postilio.Webhooks;

/// <summary>An address from a header of a received message.</summary>
public sealed class InboundAddress
{
    /// <summary>The display name; null without one.</summary>
    public string? Name { get; init; }

    /// <summary>The address.</summary>
    public string Address { get; init; } = string.Empty;
}
