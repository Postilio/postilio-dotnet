namespace Postilio;

/// <summary>An inbound route: which addresses of a receiving domain take mail, and where it goes.</summary>
public sealed class InboundRouteResponse
{
    /// <summary>The route id.</summary>
    public Guid Id { get; init; }

    /// <summary>The receiving domain whose addresses it takes.</summary>
    public Guid DomainId { get; init; }

    /// <summary>The name of that domain.</summary>
    public string Domain { get; init; } = string.Empty;

    /// <summary>A test route delivers to a test endpoint. See <see cref="WebhookModes"/>.</summary>
    public string Mode { get; init; } = string.Empty;

    /// <summary>How it matches an address. See <see cref="InboundRouteMatches"/>.</summary>
    public string Match { get; init; } = string.Empty;

    /// <summary>The local part (exact) or its start (prefix), lower case; empty for a catch-all.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>What happens to its mail. See <see cref="InboundRouteActions"/>.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>The endpoint of a webhook route; null for a store route, or once the endpoint was deleted.</summary>
    public Guid? EndpointId { get; init; }

    /// <summary>What happens to spam. See <see cref="InboundSpamActions"/>.</summary>
    public string SpamAction { get; init; } = string.Empty;

    /// <summary>Only mail from these senders (addresses or <c>@domain</c>, on the <c>From</c> header) is taken; empty takes everyone.</summary>
    public IReadOnlyList<string> SenderAllow { get; init; } = [];

    /// <summary>Only mail that passes DMARC is taken.</summary>
    public bool RequireDmarc { get; init; }

    /// <summary>A paused route asks senders to try again later.</summary>
    public bool Paused { get; init; }

    /// <summary>The description, if any.</summary>
    public string? Description { get; init; }

    /// <summary>When it was added.</summary>
    public DateTimeOffset CreatedAt { get; init; }
}
