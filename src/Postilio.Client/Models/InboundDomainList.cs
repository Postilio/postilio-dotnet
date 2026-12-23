namespace Postilio;

/// <summary>The project's receiving domains.</summary>
public sealed class InboundDomainList
{
    /// <summary>The domains.</summary>
    public IReadOnlyList<InboundDomainResponse> Data { get; init; } = [];
}
