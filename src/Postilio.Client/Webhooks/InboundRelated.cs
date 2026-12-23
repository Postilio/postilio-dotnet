namespace Postilio.Webhooks;

/// <summary>The email of this project that a received message replies to.</summary>
public sealed class InboundRelated
{
    /// <summary>The email it replies to.</summary>
    public Guid EmailId { get; init; }

    /// <summary>Which header named it: <c>in_reply_to</c> or <c>references</c>.</summary>
    public string Match { get; init; } = string.Empty;
}
