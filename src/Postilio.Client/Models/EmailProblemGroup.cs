namespace Postilio;

/// <summary>The messages with one problem: their status and why, never an address.</summary>
public sealed class EmailProblemGroup
{
    /// <summary><c>deferred</c>, <c>bounced</c>, <c>complained</c> or <c>expired</c>, now; see <see cref="EmailStatuses"/>.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>The code of the event that set the status (<see cref="EmailEventReasons"/>); null when it has none, as a complaint.</summary>
    public string? Reason { get; init; }

    /// <summary>How many messages have this status and reason.</summary>
    public long Messages { get; init; }

    /// <summary>Per sender domain, most messages first.</summary>
    public IReadOnlyList<DomainCount> ByDomain { get; init; } = [];

    /// <summary>The ids of up to 5 of the newest, to look up with <see cref="PostilioClient.GetEmailAsync"/>.</summary>
    public IReadOnlyList<Guid> Examples { get; init; } = [];
}
