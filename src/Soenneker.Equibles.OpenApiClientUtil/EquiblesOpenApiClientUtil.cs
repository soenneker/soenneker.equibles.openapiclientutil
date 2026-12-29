using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Equibles.HttpClients.Abstract;
using Soenneker.Equibles.OpenApiClientUtil.Abstract;
using Soenneker.Equibles.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Equibles.OpenApiClientUtil;

public sealed class EquiblesOpenApiClientUtil : IEquiblesOpenApiClientUtil
{
    private readonly AsyncSingleton<EquiblesOpenApiClient> _client;

    public EquiblesOpenApiClientUtil(IEquiblesOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<EquiblesOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new EquiblesOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<EquiblesOpenApiClient> Get(CancellationToken cancellationToken = default)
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
