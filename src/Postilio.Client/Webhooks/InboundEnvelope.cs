namespace Postilio.Webhooks;

/// <summary>The SMTP envelope of a received message.</summary>
public sealed class InboundEnvelope
{
    /// <summary>The envelope sender (MAIL FROM); empty for a bounce.</summary>
    public string MailFrom { get; init; } = string.Empty;

    /// <summary>The envelope recipients (RCPT TO).</summary>
    public IReadOnlyList<string> Recipients { get; init; } = [];

    /// <summary>The sending server's address.</summary>
    public string? RemoteIp { get; init; }

    /// <summary>The name the sending server gave in HELO or EHLO.</summary>
    public string? Helo { get; init; }

    /// <summary>The session's TLS version, such as <c>TLSv1.3</c>; null without STARTTLS.</summary>
    public string? Tls { get; init; }
}
