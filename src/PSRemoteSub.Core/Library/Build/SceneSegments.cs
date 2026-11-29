namespace PSRemoteSub.Core.Library.Build;

/// <summary>One on-screen subtitle piece to translate, deduplicated by normalized text.</summary>
public sealed record Segment(string Id, string En, string Scene, string Part, string? Speaker, string? Listener = null)
{
    /// <summary>Scenes named <c>conv:…</c> are scripted conversations whose lines are in spoken order.</summary>
    public bool InSpokenOrder => Scene.StartsWith("conv:", StringComparison.Ordinal);
}

public static class SceneSegments
{
    /// <summary>Main story first, then open world, then minigames, file order within a part; the first piece with a given normalized text owns it.</summary>
    public static IReadOnlyList<Segment> Build(IEnumerable<SceneRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var ordered = rows.Select((r, i) => (r, i)).OrderBy(x => PartRank(x.r.Part)).ThenBy(x => x.i).Select(x => x.r);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<Segment>();
        foreach (var row in ordered)
        {
            var speaker = Person(row.Speaker);
            var listener = Person(row.Listener);
            foreach (var piece in SubtitleMarkup.Pieces(row.Text))
            {
                var key = LibraryText.Normalize(piece);
                if (key.Length == 0 || !seen.Add(key)) continue;
                var id = "s" + (result.Count + 1).ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
                result.Add(new Segment(id, piece, row.SceneId, row.Part, speaker, listener));
            }
        }
        return result;
    }

    /// <summary>A display name, or null for the extractor's "unknown" markers (Unknown…, ?…, voice_…).</summary>
    private static string? Person(string? s) =>
        string.IsNullOrWhiteSpace(s) || s.StartsWith("Unknown", StringComparison.Ordinal) || s.StartsWith('?')
            || s.StartsWith("voice_", StringComparison.Ordinal) ? null : s;

    internal static int PartRank(string part) =>
        part.StartsWith("Main story", StringComparison.Ordinal) ? 0
        : part.StartsWith("Open world", StringComparison.Ordinal) ? 1
        : part.StartsWith("Minigame", StringComparison.Ordinal) ? 2
        : 3;
}
