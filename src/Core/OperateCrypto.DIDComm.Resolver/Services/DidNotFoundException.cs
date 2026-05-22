namespace OperateCrypto.DIDComm.Resolver.Services;

/// <summary>
/// Thrown when a DID cannot be resolved to a DID document -- either because the
/// resolver gateway returned an in-band error envelope ({"errored":true,...} with
/// HTTP 200), because the response contained no usable DID document body, or
/// because the returned document's id did not match the requested DID.
/// Lets callers distinguish "DID not found" from a transport failure or from a
/// successfully-resolved DID that simply lacks a requested key.
/// </summary>
public class DidNotFoundException : Exception
{
    /// <summary>The DID that could not be resolved.</summary>
    public string Did { get; }

    public DidNotFoundException(string did, string? detail = null)
        : base($"DID document not found for {did}{(detail is null ? string.Empty : $": {detail}")}")
    {
        Did = did;
    }
}
