namespace Postilio.Webhooks;

/// <summary>
/// The data of an <c>inbound.received.v1</c> event: a received message with its envelope, authentication and spam score.
/// Every field is always present, also when empty. The content is untrusted input: check <see cref="Auth"/> before you
/// trust <see cref="From"/>, and never show <see cref="Html"/> without sanitizing it.
/// </summary>
public sealed class InboundReceivedData
{
    /// <summary>The received message; also the <c>webhook-id</c> of every attempt.</summary>
    public Guid InboundId { get; init; }

    /// <summary>The project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>The inbound route that took it.</summary>
    public Guid? RouteId { get; init; }

    /// <summary>True when a test route took it.</summary>
    public bool Test { get; init; }

    /// <summary>When it arrived.</summary>
    public DateTimeOffset ReceivedAt { get; init; }

    /// <summary>The SMTP envelope.</summary>
    public InboundEnvelope Envelope { get; init; } = new();

    /// <summary>The <c>From</c> header; trust it only when <see cref="InboundAuth.Dmarc"/> passed.</summary>
    public InboundAddress? From { get; init; }

    /// <summary>The <c>To</c> header.</summary>
    public IReadOnlyList<InboundAddress> To { get; init; } = [];

    /// <summary>The <c>Cc</c> header.</summary>
    public IReadOnlyList<InboundAddress> Cc { get; init; } = [];

    /// <summary>The <c>Reply-To</c> header.</summary>
    public IReadOnlyList<InboundAddress> ReplyTo { get; init; } = [];

    /// <summary>The subject.</summary>
    public string? Subject { get; init; }

    /// <summary>The <c>Date</c> header.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>The <c>Message-ID</c> header.</summary>
    public string? MessageId { get; init; }

    /// <summary>The <c>In-Reply-To</c> header.</summary>
    public string? InReplyTo { get; init; }

    /// <summary>The <c>References</c> header.</summary>
    public IReadOnlyList<string> References { get; init; } = [];

    /// <summary>The email of this project it replies to; a hint, since headers can be made up.</summary>
    public InboundRelated? Related { get; init; }

    /// <summary>The plain text, cut at 256 KiB.</summary>
    public string? Text { get; init; }

    /// <summary>True when <see cref="Text"/> was cut.</summary>
    public bool TextTruncated { get; init; }

    /// <summary>True when <see cref="Text"/> was taken from the html, because there was no plain part.</summary>
    public bool TextFromHtml { get; init; }

    /// <summary>The html, cut at 256 KiB. Untrusted: sanitize it before you show it.</summary>
    public string? Html { get; init; }

    /// <summary>True when <see cref="Html"/> was cut.</summary>
    public bool HtmlTruncated { get; init; }

    /// <summary>Every header in order, decoded.</summary>
    public IReadOnlyList<InboundHeader> Headers { get; init; } = [];

    /// <summary>The attachments' metadata; the content is fetched through <see cref="InboundAttachment.Url"/>.</summary>
    public IReadOnlyList<InboundAttachment> Attachments { get; init; } = [];

    /// <summary>What Postilio's SPF, DKIM, DMARC and ARC checks found.</summary>
    public InboundAuth Auth { get; init; } = new();

    /// <summary>The spam score.</summary>
    public InboundSpam Spam { get; init; } = new();

    /// <summary>Why the message could not be read within the limits, such as <c>too_many_parts</c>; null when it could.</summary>
    public string? ParseError { get; init; }

    /// <summary>Warnings from reading it, such as <c>charset_unknown</c>.</summary>
    public IReadOnlyList<string> ParseWarnings { get; init; } = [];

    /// <summary>Until when the content can be fetched through the API.</summary>
    public DateTimeOffset ContentExpiresAt { get; init; }
}
