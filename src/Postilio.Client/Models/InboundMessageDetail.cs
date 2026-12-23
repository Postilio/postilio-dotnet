using Postilio.Webhooks;

namespace Postilio;

/// <summary>A received message with its content while that is kept.</summary>
public sealed class InboundMessageDetail : InboundMessageResponse
{
    /// <summary>The data of its <c>inbound.received.v1</c> event; null once the content went. Untrusted input, as in the event.</summary>
    public InboundReceivedData? Content { get; init; }
}
