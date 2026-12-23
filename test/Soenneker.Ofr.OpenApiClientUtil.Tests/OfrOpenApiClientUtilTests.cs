using Soenneker.Ofr.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Ofr.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class OfrOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IOfrOpenApiClientUtil _openapiclientutil;

    public OfrOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IOfrOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


