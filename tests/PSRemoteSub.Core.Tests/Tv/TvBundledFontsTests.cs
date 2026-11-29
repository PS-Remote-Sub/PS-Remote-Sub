using PSRemoteSub.Core.Tv;

namespace PSRemoteSub.Core.Tests.Tv;

public sealed class TvBundledFontsTests
{
    [Fact]
    public void WithBundled_AddsTheThreeTvFonts_AndKeepsOrder()
    {
        var list = TvBundledFonts.WithBundled(["Tahoma", "Arial"]);
        Assert.Equal(["Arial", "IBM Plex Sans Thai", "Noto Sans Thai", "Sarabun", "Tahoma"], list);
    }

    [Fact]
    public void WithBundled_DoesNotDuplicateInstalledOnes_IgnoringCase()
    {
        var list = TvBundledFonts.WithBundled(["sarabun", "Arial"]);
        Assert.Single(list, f => string.Equals(f, "Sarabun", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(4, list.Count);
    }

    [Fact]
    public void WithBundled_EmptyInstalledList_StillOffersTheThree()
    {
        Assert.Equal(["IBM Plex Sans Thai", "Noto Sans Thai", "Sarabun"], TvBundledFonts.WithBundled([]));
    }
}
