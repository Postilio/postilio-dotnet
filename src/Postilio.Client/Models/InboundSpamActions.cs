namespace Postilio;

/// <summary>What an inbound route does with spam. Postilio may add values.</summary>
public static class InboundSpamActions
{
    /// <summary>Hold back what the spam filter would reject (the default).</summary>
    public const string FilterReject = "filter_reject";

    /// <summary>Deliver everything.</summary>
    public const string DeliverAll = "deliver_all";
}
