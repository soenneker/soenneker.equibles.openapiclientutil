using Soenneker.Equibles.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Equibles.OpenApiClientUtil.Abstract;

/// <summary>
/// Provides the typed Equibles API client backed by the shared HTTP client.
/// </summary>
public interface IEquiblesOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets or initializes the client. The service owns its lifetime.</summary>
    ValueTask<EquiblesOpenApiClient> Get(CancellationToken cancellationToken = default);
}
