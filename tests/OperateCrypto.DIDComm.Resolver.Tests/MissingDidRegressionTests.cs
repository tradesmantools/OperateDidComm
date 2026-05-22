using System.Net;
using OperateCrypto.DIDComm.Resolver.Services;
using Xunit;

namespace OperateCrypto.DIDComm.Resolver.Tests;

/// <summary>
/// Regression guard for the silent-empty-document bug. The Accumulate gateway
/// signals a missing DID with HTTP 200 + {"errored":true,...}; the unpatched
/// resolver called EnsureSuccessStatusCode() (200 passes) and then deserialized
/// that error body into a DIDDocument with an empty Id, returning it WITHOUT
/// throwing. This test asserts only that resolving a missing DID raises *some*
/// exception -- so it stays valid even if the exception type is renamed, and it
/// turns RED against the old behavior while staying GREEN with the fix.
/// </summary>
public class MissingDidRegressionTests
{
    [Fact]
    public async Task MissingDid_MustNotSilentlyReturnEmptyDocument()
    {
        var http = new HttpClient(new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"errored":true,"message":"Unable to find DID document of acc://ghost.acme"}"""));
        var resolver = new AccumulateResolver(http, "https://resolver.test/did");

        var thrown = await Record.ExceptionAsync(
            () => resolver.ResolveDIDAsync("did:web:ghost.operatedid.com"));

        Assert.True(thrown is not null,
            "REGRESSION: resolving a missing DID returned silently instead of throwing " +
            "(the unpatched resolver yields a DIDDocument with an empty Id).");
    }
}
