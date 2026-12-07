namespace Postilio.Webhooks;

/// <summary>The spam score of a received message.</summary>
public sealed class InboundSpam
{
    /// <summary>rspamd's score.</summary>
    public double Score { get; init; }

    /// <summary><c>clean</c>, <c>suspect</c>, <c>spam</c>, or <c>unscored</c> when the check did not answer.</summary>
    public string Verdict { get; init; } = string.Empty;

    /// <summary>Up to ten of the rules that weighed most.</summary>
    public IReadOnlyList<string> Symbols { get; init; } = [];
}
