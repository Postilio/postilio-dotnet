namespace Postilio;

/// <summary>What an inbound route does with a message. Postilio may add values.</summary>
public static class InboundRouteActions
{
    /// <summary>Deliver it to a webhook endpoint.</summary>
    public const string Webhook = "webhook";

    /// <summary>Keep it for the API only, until its content goes.</summary>
    public const string Store = "store";
}
