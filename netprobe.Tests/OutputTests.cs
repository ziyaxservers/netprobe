using NetProbe;
using Xunit;

namespace NetProbe.Tests;

public class OutputTests
{
    private static IReadOnlyList<HostResult> Sample() => new[]
    {
        new HostResult("h", "1.2.3.4", new List<PortResult> { new(80, "http", "nginx") }, 0.5),
    };

    [Fact]
    public void CsvHasHeaderAndRow()
    {
        var csv = Output.ToCsv(Sample());
        Assert.Contains("host,ip,port,service,banner", csv);
        Assert.Contains("h,1.2.3.4,80,http,nginx", csv);
    }

    [Fact]
    public void CsvEscapesSpecialChars()
    {
        Assert.Equal("\"a,b\"", Output.Escape("a,b"));
        Assert.Equal("\"he said \"\"hi\"\"\"", Output.Escape("he said \"hi\""));
        Assert.Equal("plain", Output.Escape("plain"));
    }

    [Fact]
    public void JsonContainsIp() => Assert.Contains("1.2.3.4", Output.ToJson(Sample()));

    [Fact]
    public void ForPathPicksFormatByExtension()
    {
        Assert.StartsWith("host,ip", Output.ForPath("out.csv", Sample()));
        Assert.StartsWith("[", Output.ForPath("out.json", Sample()).TrimStart());
    }
}
