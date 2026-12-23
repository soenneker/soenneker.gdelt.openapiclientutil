using Soenneker.Gdelt.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Gdelt.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class GdeltOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IGdeltOpenApiClientUtil _openapiclientutil;

    public GdeltOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IGdeltOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


