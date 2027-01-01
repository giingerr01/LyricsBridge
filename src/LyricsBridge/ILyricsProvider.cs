namespace LyricsBridge;

public interface ILyricsProvider
{
    Task<LyricsResult?> SearchAsync(TrackQuery query, CancellationToken cancellationToken = default);
}
