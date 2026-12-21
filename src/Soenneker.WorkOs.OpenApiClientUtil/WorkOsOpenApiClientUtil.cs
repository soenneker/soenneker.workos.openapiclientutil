using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.WorkOs.HttpClients.Abstract;
using Soenneker.WorkOs.OpenApiClientUtil.Abstract;
using Soenneker.WorkOs.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.WorkOs.OpenApiClientUtil;

/// <inheritdoc cref="IWorkOsOpenApiClientUtil" />
public sealed class WorkOsOpenApiClientUtil : IWorkOsOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<WorkOsOpenApiClient> _client;

    public WorkOsOpenApiClientUtil(IWorkOsOpenApiHttpClient httpClientProvider)
    {
        _client = new AsyncSingleton<WorkOsOpenApiClient>(httpClientProvider, static async (state, token) =>
        {
            var clientProvider = (IWorkOsOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new WorkOsOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<WorkOsOpenApiClient> Get(CancellationToken cancellationToken = default)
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
