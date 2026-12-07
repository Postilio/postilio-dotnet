namespace Postilio.Webhooks;

/// <summary>The metadata of an attachment of a received message; the content itself is never in the event.</summary>
public sealed class InboundAttachment
{
    /// <summary>Its place among the message's attachments, from 0.</summary>
    public int Index { get; init; }

    /// <summary>The file name; null without one.</summary>
    public string? Filename { get; init; }

    /// <summary>The MIME type, such as <c>image/jpeg</c>.</summary>
    public string ContentType { get; init; } = string.Empty;

    /// <summary>The size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>The SHA-256 of the content, in lowercase hex.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary><c>attachment</c> or <c>inline</c>.</summary>
    public string Disposition { get; init; } = string.Empty;

    /// <summary>The <c>Content-ID</c> of an inline part; null without one.</summary>
    public string? ContentId { get; init; }

    /// <summary><c>none</c>, <c>executable</c>, <c>macro</c> or <c>archive</c>, from its name and first bytes; nothing is scanned for viruses.</summary>
    public string Risk { get; init; } = string.Empty;

    /// <summary>Where to fetch the content, with an API key.</summary>
    public string Url { get; init; } = string.Empty;
}
