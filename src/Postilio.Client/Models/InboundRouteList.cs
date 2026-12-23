namespace Postilio;

/// <summary>The project's inbound routes.</summary>
public sealed class InboundRouteList
{
    /// <summary>The routes.</summary>
    public IReadOnlyList<InboundRouteResponse> Data { get; init; } = [];
}
