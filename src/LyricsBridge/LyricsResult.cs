namespace LyricsBridge;

public sealed class LyricsResult
{
    public LyricsResult(string text, bool isSynced, string source)
    {
        Text = text;
        IsSynced = isSynced;
        Source = source;
    }

    public string Text { get; }
    public bool IsSynced { get; }
    public string Source { get; }
}
