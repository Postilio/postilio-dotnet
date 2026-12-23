using System.Text.Json;
using Postilio.Http;

namespace Postilio.Webhooks;

/// <summary>The body of a webhook delivery. Verify it with <see cref="WebhookVerifier"/> before you parse it.</summary>
public sealed class WebhookEvent
{
    /// <summary>The versioned event type, such as <c>email.delivered.v1</c> or <c>webhook.test.v1</c>.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>When the delivery was created.</summary>
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>What happened to an email, or the test event's fields. Fields without a value are null; empty for an <c>inbound.received.v1</c> event.</summary>
    public WebhookEventData Data { get; init; } = new();

    /// <summary>The received message of an <c>inbound.received.v1</c> event; null for every other type.</summary>
    public InboundReceivedData? Inbound { get; init; }

    /// <summary>Reads a delivery's body; unknown fields are ignored.</summary>
    /// <exception cref="JsonException">The body is not a webhook event.</exception>
    public static WebhookEvent Parse(string body)
    {
        var envelope = JsonSerializer.Deserialize(body, PostilioJsonContext.Default.WebhookEnvelope) ?? throw new JsonException("The body is not a webhook event.");
        if (envelope.Data.ValueKind != JsonValueKind.Object)
        {
            return new WebhookEvent { Type = envelope.Type, Timestamp = envelope.Timestamp };
        }
        if (envelope.Type == InboundReceivedType)
        {
            return new WebhookEvent
            {
                Type = envelope.Type,
                Timestamp = envelope.Timestamp,
                Inbound = envelope.Data.Deserialize(PostilioJsonContext.Default.InboundReceivedData),
            };
        }
        return new WebhookEvent
        {
            Type = envelope.Type,
            Timestamp = envelope.Timestamp,
            Data = envelope.Data.Deserialize(PostilioJsonContext.Default.WebhookEventData) ?? new(),
        };
    }

    private const string InboundReceivedType = "inbound.received.v1";
}
