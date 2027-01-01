namespace LyricsBridge;

public sealed class TrackQuery
{
    public TrackQuery(string title, string artist, string? album = null, double? duration = null)
    {
        Title = title;
        Artist = artist;
        Album = album;
        Duration = duration;
    }

    public string Title { get; }
    public string Artist { get; }
    public string? Album { get; }
    public double? Duration { get; }
}
