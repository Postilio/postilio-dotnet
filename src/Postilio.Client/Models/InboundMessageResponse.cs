namespace Postilio;

/// <summary>A received message without its content: what a list shows.</summary>
public class InboundMessageResponse
{
    /// <summary>The message id; the same as its event's <c>inboundId</c>.</summary>
    public Guid Id { get; init; }

    /// <summary>The route it came in by; null once that route was deleted.</summary>
    public Guid? RouteId { get; init; }

    /// <summary>The receiving domain it was addressed to.</summary>
    public Guid DomainId { get; init; }

    /// <summary>True when a test route took it.</summary>
    public bool Test { get; init; }

    /// <summary>When it arrived.</summary>
    public DateTimeOffset ReceivedAt { get; init; }

    /// <summary>Where it stands. See <see cref="InboundMessageStatuses"/>.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Why it was held back (<c>filtered</c>): <c>sender_not_allowed</c>, <c>dmarc_failed</c> or <c>spam</c>.</summary>
    public string? FilteredReason { get; init; }

    /// <summary>Why it expired: <c>content_expired</c> or <c>lost_in_restore</c>.</summary>
    public string? ExpiredReason { get; init; }

    /// <summary>The envelope sender, lower case; empty for a bounce.</summary>
    public string MailFrom { get; init; } = string.Empty;

    /// <summary>The envelope recipients on this receiving domain.</summary>
    public IReadOnlyList<string> Recipients { get; init; } = [];

    /// <summary>The address of the <c>From</c> header; trust it only when <c>dmarc</c> is <c>pass</c>.</summary>
    public string? From { get; init; }

    /// <summary>Only when the project keeps subjects.</summary>
    public string? Subject { get; init; }

    /// <summary>The <c>Message-ID</c> header.</summary>
    public string? MessageId { get; init; }

    /// <summary>The <c>In-Reply-To</c> header.</summary>
    public string? InReplyTo { get; init; }

    /// <summary>The email this project sent that it replies to.</summary>
    public Guid? RelatedEmailId { get; init; }

    /// <summary>The size of the raw message.</summary>
    public int SizeBytes { get; init; }

    /// <summary>How many attachments it has; null when it was not read.</summary>
    public int? AttachmentCount { get; init; }

    /// <summary>The spam score; null without one.</summary>
    public double? SpamScore { get; init; }

    /// <summary><c>clean</c>, <c>suspect</c>, <c>spam</c> or <c>unscored</c>.</summary>
    public string? SpamVerdict { get; init; }

    /// <summary>The DMARC result of the <c>From</c> domain: <c>pass</c>, <c>fail</c>, <c>none</c> and so on.</summary>
    public string? Dmarc { get; init; }

    /// <summary>Why it could not be read within the limits, as in the event.</summary>
    public string? ParseError { get; init; }

    /// <summary>When your endpoint took it.</summary>
    public DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>When its content goes at the latest.</summary>
    public DateTimeOffset ContentExpiresAt { get; init; }

    /// <summary>True once its content went: only this metadata is left.</summary>
    public bool ContentDeleted { get; init; }
}
