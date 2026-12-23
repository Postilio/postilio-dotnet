namespace Postilio;

/// <summary>A page of received messages, newest first.</summary>
public sealed class InboundMessageList
{
    /// <summary>The messages.</summary>
    public IReadOnlyList<InboundMessageResponse> Data { get; init; } = [];

    /// <summary>Pass as <c>before</c> for the next, older page; null on the last.</summary>
    public Guid? Next { get; init; }
}
