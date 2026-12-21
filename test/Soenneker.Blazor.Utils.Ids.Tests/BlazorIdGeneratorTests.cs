using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.Utils.Ids.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BlazorIdGeneratorTests : HostedUnitTest
{
    public BlazorIdGeneratorTests(Host host) : base(host)
    {

    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public void Child_validates_whitespace_after_long_ascii_prefixes()
    {
        const string parent = "customer-record-12345";
        if (BlazorIdGenerator.Child(parent, "日本語") != parent + "-日本語")
            throw new System.InvalidOperationException();

        try
        {
            BlazorIdGenerator.Child(parent + "\u2003", "edit");
        }
        catch (System.ArgumentException e) when (e.ParamName == "parentId")
        {
            return;
        }

        throw new System.InvalidOperationException();
    }
}
