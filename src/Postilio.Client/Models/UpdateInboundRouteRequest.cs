namespace Postilio;

/// <summary>Changes to an inbound route; what you leave null stays as it is. Its domain, match, value and mode never change.</summary>
public sealed class UpdateInboundRouteRequest
{
    /// <summary>See <see cref="InboundRouteActions"/>; <see cref="InboundRouteActions.Store"/> clears the endpoint.</summary>
    public string? Action { get; init; }

    /// <summary>The endpoint of a webhook route.</summary>
    public Guid? EndpointId { get; init; }

    /// <summary>See <see cref="InboundSpamActions"/>.</summary>
    public string? SpamAction { get; init; }

    /// <summary>The new list of senders; an empty one takes everyone.</summary>
    public IReadOnlyList<string>? SenderAllow { get; init; }

    /// <summary>Take only mail that passes DMARC.</summary>
    public bool? RequireDmarc { get; init; }

    /// <summary>True pauses the route (senders are asked to try again later), false resumes it.</summary>
    public bool? Paused { get; init; }

    /// <summary>A new description.</summary>
    public string? Description { get; init; }
}
