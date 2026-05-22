using System.Net;
using OperateCrypto.DIDComm.Resolver.Services;
using Xunit;

namespace OperateCrypto.DIDComm.Resolver.Tests;

public class AccumulateResolverNotFoundTests
{
    private static AccumulateResolver ResolverReturning(HttpStatusCode status, string body)
        => new(new HttpClient(new StubHttpMessageHandler(status, body)), "https://resolver.test/did");

    [Fact]
    public async Task ResolveDIDAsync_InBandErroredEnvelope_ThrowsDidNotFound()
    {
        // The gateway's real not-found shape: HTTP 200 + {"errored":true,...}.
        var resolver = ResolverReturning(
            HttpStatusCode.OK,
            """{"errored":true,"message":"Unable to find DID document of acc://ghost.acme"}""");

        var ex = await Assert.ThrowsAsync<DidNotFoundException>(
            () => resolver.ResolveDIDAsync("did:web:ghost.operatedid.com"));

        Assert.Equal("did:web:ghost.operatedid.com", ex.Did);
        Assert.Contains("Unable to find DID document", ex.Message);
    }

    [Fact]
    public async Task ResolveDIDAsync_OkButNoIdInBody_ThrowsDidNotFound()
    {
        // A 200 whose body has no `id` must NOT yield an empty DIDDocument.
        var resolver = ResolverReturning(HttpStatusCode.OK, "{}");

        await Assert.ThrowsAsync<DidNotFoundException>(
            () => resolver.ResolveDIDAsync("did:web:ghost.operatedid.com"));
    }

    [Fact]
    public async Task ResolveDIDAsync_DocumentIdMismatch_ThrowsDidNotFound()
    {
        // A 200 whose document resolves a DIFFERENT DID must be rejected (W3C DID Core:
        // the retrieved document's id must match the DID being resolved).
        var resolver = ResolverReturning(
            HttpStatusCode.OK,
            """{"id":"did:web:someone-else.operatedid.com","verificationMethod":[]}""");

        await Assert.ThrowsAsync<DidNotFoundException>(
            () => resolver.ResolveDIDAsync("did:web:alice.operatedid.com"));
    }

    [Fact]
    public async Task ResolveDIDAsync_ValidDocument_ReturnsDocument()
    {
        var resolver = ResolverReturning(
            HttpStatusCode.OK,
            """{"id":"did:web:alice.operatedid.com","verificationMethod":[]}""");

        var doc = await resolver.ResolveDIDAsync("did:web:alice.operatedid.com");

        Assert.Equal("did:web:alice.operatedid.com", doc.Id);
    }

    [Fact]
    public async Task ResolveDIDAsync_TransportErrorStatus_ThrowsInvalidOperation()
    {
        var resolver = ResolverReturning(HttpStatusCode.InternalServerError, "boom");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => resolver.ResolveDIDAsync("did:web:alice.operatedid.com"));
    }
}
