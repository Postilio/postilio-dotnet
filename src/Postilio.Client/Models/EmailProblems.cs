namespace Postilio;

/// <summary>The messages of a period that have a delivery problem now, grouped by status and reason. Never lists a recipient.</summary>
public sealed class EmailProblems
{
    /// <summary><c>24h</c> or <c>7d</c>.</summary>
    public string Period { get; init; } = string.Empty;

    /// <summary>The start of the period: the first hour (24h) or day (7d) counted, UTC.</summary>
    public DateTimeOffset From { get; init; }

    /// <summary>Now: the end of the period.</summary>
    public DateTimeOffset To { get; init; }

    /// <summary>The sender domain these are of; null for every domain.</summary>
    public string? Domain { get; init; }

    /// <summary>The groups, most messages first.</summary>
    public IReadOnlyList<EmailProblemGroup> Data { get; init; } = [];
}
