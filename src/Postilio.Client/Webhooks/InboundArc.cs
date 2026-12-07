namespace Postilio.Webhooks;

/// <summary>The ARC check of a received message that has a seal.</summary>
public sealed class InboundArc
{
    /// <summary>The result: <c>pass</c>, <c>fail</c>, <c>temperror</c> or <c>permerror</c>.</summary>
    public string Result { get; init; } = string.Empty;
}
