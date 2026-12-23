namespace Postilio;

/// <summary>The status of a received message. Postilio may add values.</summary>
public static class InboundMessageStatuses
{
    /// <summary>Arrived, not read yet.</summary>
    public const string Received = "received";

    /// <summary>Its webhook is on its way.</summary>
    public const string Delivering = "delivering";

    /// <summary>Your endpoint took it.</summary>
    public const string Delivered = "delivered";

    /// <summary>Your endpoint did not take it within the retries, or its content went first.</summary>
    public const string Failed = "failed";

    /// <summary>Kept for the API: a store route, or a route without a working endpoint.</summary>
    public const string Stored = "stored";

    /// <summary>Held back by its route.</summary>
    public const string Filtered = "filtered";

    /// <summary>Its content went before anything was done with it.</summary>
    public const string Expired = "expired";
}
