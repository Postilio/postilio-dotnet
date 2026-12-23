namespace Postilio;

/// <summary>How an inbound route matches an address. An exact route wins over a prefix, the longest prefix over a shorter one, a prefix over the catch-all. Postilio may add values.</summary>
public static class InboundRouteMatches
{
    /// <summary>The local part is the value.</summary>
    public const string Exact = "exact";

    /// <summary>The local part starts with the value.</summary>
    public const string Prefix = "prefix";

    /// <summary>Every other address of the domain.</summary>
    public const string CatchAll = "catch_all";
}
