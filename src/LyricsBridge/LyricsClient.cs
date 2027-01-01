namespace LyricsBridge;

public sealed class LyricsClient
{
    private readonly IReadOnlyList<ILyricsProvider> _providers;

    public LyricsClient(params ILyricsProvider[] providers)
        : this((IEnumerable<ILyricsProvider>)providers)
    {
    }

    public LyricsClient(IEnumerable<ILyricsProvider> providers)
    {
        if (providers is null)
        {
            throw new ArgumentNullException(nameof(providers));
        }

        _providers = providers.ToArray();
    }

    public LyricsClient()
        : this(new LrcLibProvider())
    {
    }

    public async Task<LyricsResult?> SearchAsync(
        TrackQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is null)
        {
            throw new ArgumentNullException(nameof(query));
        }

        foreach (ILyricsProvider provider in _providers)
        {
            try
            {
                LyricsResult? result = await provider.SearchAsync(query, cancellationToken).ConfigureAwait(false);
                if (result is not null)
                {
                    return result;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception)
            {
            }
        }

        return null;
    }
}
