namespace Postilio;

/// <summary>A receiving domain to add.</summary>
public sealed class CreateInboundDomainRequest
{
    /// <summary>A host name of at least two labels; a subdomain that receives no mail today is best.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// Go ahead although the name has MX records of another party: mail to it stops arriving there once its MX points at
    /// Postilio.
    /// </summary>
    public bool ConfirmExistingMx { get; init; }
}
