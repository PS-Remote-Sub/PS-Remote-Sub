namespace PSRemoteSub.Core.Tv;

/// <summary>The font families the TV app bundles (its <c>TvFonts</c> maps these names); always offered in the font picker.</summary>
public static class TvBundledFonts
{
    public static readonly IReadOnlyList<string> Names = ["IBM Plex Sans Thai", "Noto Sans Thai", "Sarabun"];

    /// <summary><paramref name="installed"/> plus the bundled names it lacks (case-insensitive), sorted.</summary>
    public static List<string> WithBundled(IEnumerable<string> installed)
    {
        var all = installed.ToList();
        foreach (var name in Names)
            if (!all.Any(f => string.Equals(f, name, StringComparison.OrdinalIgnoreCase)))
                all.Add(name);
        all.Sort(StringComparer.CurrentCultureIgnoreCase);
        return all;
    }
}
