using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Ofr.HttpClients.Abstract;
using Soenneker.Ofr.OpenApiClientUtil.Abstract;
using Soenneker.Ofr.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Ofr.OpenApiClientUtil;

public sealed class OfrOpenApiClientUtil : IOfrOpenApiClientUtil
{
    private readonly AsyncSingleton<OfrOpenApiClient> _client;

    public OfrOpenApiClientUtil(IOfrOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<OfrOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new OfrOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<OfrOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

