namespace Postilio;

/// <summary>The domain's DMARC record as Postilio found it at the last check. Advice only: sending never depends on it.</summary>
public sealed class DmarcCheck
{
    /// <summary><c>missing</c>, <c>invalid</c> (receivers ignore it), <c>monitoring</c> (the policy that applies is none) or <c>enforced</c> (quarantine or reject applies).</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Where the record was found: the domain itself or a parent; null while missing.</summary>
    public string? PolicyDomain { get; init; }

    /// <summary>The DMARC records found there, as published.</summary>
    public IReadOnlyList<string> Records { get; init; } = [];

    /// <summary>
    /// Why it is invalid (<c>multiple_records</c>, <c>version</c>, <c>syntax</c>), or advice on a record receivers use
    /// (<c>no_reports</c>, <c>spf_strict</c>, <c>obsolete_tag</c>, <c>invalid_policy</c>).
    /// </summary>
    public IReadOnlyList<string> Issues { get; init; } = [];

    /// <summary>The policy receivers apply to failing mail: <c>none</c>, <c>quarantine</c> or <c>reject</c>, after <c>t=y</c> lowered it one step; null while missing or invalid.</summary>
    public string? Policy { get; init; }

    /// <summary>True when the record has <c>t=y</c>: the owner is testing the policy, so receivers apply one step less.</summary>
    public bool Testing { get; init; }
}
