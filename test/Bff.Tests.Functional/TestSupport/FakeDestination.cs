using System.Collections.Concurrent;
using System.Net;
using Yarp.ReverseProxy.Forwarder;

namespace Desic.Bff.Tests.Functional.TestSupport;

// stands in for the api and the frontend's dev server, recording the requests the bff forwards to them
public sealed class FakeDestination : HttpMessageHandler, IForwarderHttpClientFactory
{
    public ConcurrentQueue<HttpRequestMessage> Requests { get; } = [];
    public string? ResponseLocation { get; set; }

    public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context) => new(this, disposeHandler: false);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Enqueue(request);
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("forwarded") };
        if (ResponseLocation != null) response.Headers.TryAddWithoutValidation("Location", ResponseLocation);
        return Task.FromResult(response);
    }
}
