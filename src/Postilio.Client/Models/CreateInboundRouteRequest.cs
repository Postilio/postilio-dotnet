namespace Postilio;

/// <summary>An inbound route to add.</summary>
public sealed class CreateInboundRouteRequest
{
    /// <summary>A receiving domain of the project.</summary>
    public required Guid DomainId { get; init; }

    /// <summary>See <see cref="InboundRouteMatches"/>.</summary>
    public required string Match { get; init; }

    /// <summary>The local part (exact) or its start (prefix), at most 64 characters; leave it empty for a catch-all.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>See <see cref="InboundRouteActions"/>.</summary>
    public required string Action { get; init; }

    /// <summary>For a webhook route: an endpoint of the project in the route's mode. The route turns its <c>inbound</c> event on.</summary>
    public Guid? EndpointId { get; init; }

    /// <summary>See <see cref="InboundSpamActions"/>; <see cref="InboundSpamActions.FilterReject"/> by default.</summary>
    public string? SpamAction { get; init; }

    /// <summary>Take mail only from these senders: addresses or <c>@domain</c>, at most 100; empty or null takes everyone.</summary>
    public IReadOnlyList<string>? SenderAllow { get; init; }

    /// <summary>Take only mail that passes DMARC.</summary>
    public bool RequireDmarc { get; init; }

    /// <summary><see cref="WebhookModes.Live"/> (the default) or <see cref="WebhookModes.Test"/>.</summary>
    public string? Mode { get; init; }

    /// <summary>At most 200 characters.</summary>
    public string? Description { get; init; }
}
