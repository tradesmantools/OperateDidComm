using System.Text.Json.Serialization;

namespace OperateCrypto.DIDComm.Resolver.Models;

/// <summary>
/// In-band error envelope returned by the Accumulate DID gateway. The gateway
/// responds with HTTP 200 and a body of {"errored":true,"message":"..."} when a
/// DID document does not exist, so callers must inspect the body rather than rely
/// on the HTTP status code.
/// </summary>
public class ResolverError
{
    [JsonPropertyName("errored")]
    public bool Errored { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
