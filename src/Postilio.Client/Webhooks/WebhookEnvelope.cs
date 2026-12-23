using System.Text.Json;

namespace Postilio.Webhooks;

// The body as it arrives: data is read once the type says which shape it has.
internal sealed class WebhookEnvelope
{
    public string Type { get; init; } = string.Empty;

    public DateTimeOffset Timestamp { get; init; }

    public JsonElement Data { get; init; }
}
