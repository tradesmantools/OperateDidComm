using System.Net;
using System.Text;

namespace OperateCrypto.DIDComm.Resolver.Tests;

/// <summary>
/// Test transport that returns a fixed status code + JSON body for any request,
/// so the resolver can be exercised without a live Accumulate gateway. Shared by
/// the resolver test fixtures.
/// </summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _status;
    private readonly string _body;

    public StubHttpMessageHandler(HttpStatusCode status, string body)
    {
        _status = status;
        _body = body;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(_status)
        {
            Content = new StringContent(_body, Encoding.UTF8, "application/json")
        });
}
