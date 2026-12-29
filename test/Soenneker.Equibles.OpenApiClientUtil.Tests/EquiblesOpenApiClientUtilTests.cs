using System.Threading.Tasks;
using Soenneker.Equibles.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Equibles.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class EquiblesOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IEquiblesOpenApiClientUtil _openapiclientutil;

    public EquiblesOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IEquiblesOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.V1.Stocks["AAPL"].Prices.ToGetRequestInformation(x => x.QueryParameters.Limit = 5);
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/v1/stocks/AAPL/prices?limit=5");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
