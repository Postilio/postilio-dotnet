namespace Postilio;

/// <summary>Messages of one sender domain.</summary>
public sealed class DomainCount
{
    /// <summary>The sender domain.</summary>
    public string Domain { get; init; } = string.Empty;

    /// <summary>How many messages.</summary>
    public long Messages { get; init; }
}
