using NetProbe;
using Xunit;

namespace NetProbe.Tests;

public class PortsTests
{
    [Fact]
    public void ParseTopIsNonEmpty() => Assert.NotEmpty(Ports.Parse("top"));

    [Fact]
    public void ParseAllCoversFullRange()
    {
        var p = Ports.Parse("all");
        Assert.Equal(1, p[0]);
        Assert.Equal(65535, p[^1]);
        Assert.Equal(65535, p.Count);
    }

    [Fact]
    public void ParseListIsSortedAndDeduped() =>
        Assert.Equal(new[] { 22, 80, 100, 101, 102 }, Ports.Parse("80,22,22,100-102"));

    [Fact]
    public void ParseNormalisesReversedRange() =>
        Assert.Equal(new[] { 100, 101, 102 }, Ports.Parse("102-100"));

    [Theory]
    [InlineData("0")]
    [InlineData("70000")]
    public void ParseRejectsOutOfRange(string spec) =>
        Assert.Throws<ArgumentException>(() => Ports.Parse(spec));

    [Fact]
    public void NameResolvesKnownAndUnknown()
    {
        Assert.Equal("https", Ports.Name(443));
        Assert.Equal("unknown", Ports.Name(12345));
    }
}
