using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

public class ForceLocalhostHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uriBuilder = new UriBuilder(request.RequestUri)
        {
            Host = "localhost" // ép host thành localhost
        };
        request.RequestUri = uriBuilder.Uri;
        return base.SendAsync(request, cancellationToken);
    }
}
