namespace LyricsBridge.Tests;

public sealed class LyricsClientTests
{
    [Fact]
    public async Task ReturnsFirstProviderResult()
    {
        StubProvider first = new StubProvider(new LyricsResult("First", false, "First"));
        StubProvider second = new StubProvider(new LyricsResult("Second", false, "Second"));
        LyricsClient client = new LyricsClient(first, second);

        LyricsResult? result = await client.SearchAsync(
            new TrackQuery("Title", "Artist"));

        Assert.Equal("First", result!.Text);
        Assert.Equal(1, first.CallCount);
        Assert.Equal(0, second.CallCount);
    }

    [Fact]
    public async Task TriesNextProviderWhenOneFails()
    {
        ThrowingProvider first = new ThrowingProvider();
        StubProvider second = new StubProvider(new LyricsResult("Second", false, "Second"));
        LyricsClient client = new LyricsClient(first, second);

        LyricsResult? result = await client.SearchAsync(
            new TrackQuery("Title", "Artist"));

        Assert.Equal("Second", result!.Text);
        Assert.Equal(1, second.CallCount);
    }

    [Fact]
    public async Task DoesNotSwallowCallerCancellation()
    {
        using CancellationTokenSource cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        StubProvider provider = new StubProvider(null, cancellationException: true);
        LyricsClient client = new LyricsClient(provider);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.SearchAsync(
                new TrackQuery("Title", "Artist"),
                cancellation.Token));
    }

    [Fact]
    public async Task ReturnsNullAfterAllProvidersReturnNull()
    {
        LyricsClient client = new LyricsClient(
            new StubProvider(null),
            new StubProvider(null));

        LyricsResult? result = await client.SearchAsync(
            new TrackQuery("Title", "Artist"));

        Assert.Null(result);
    }

    private sealed class StubProvider : ILyricsProvider
    {
        private readonly LyricsResult? _result;
        private readonly bool _cancellationException;

        public StubProvider(LyricsResult? result, bool cancellationException = false)
        {
            _result = result;
            _cancellationException = cancellationException;
        }

        public int CallCount { get; private set; }

        public Task<LyricsResult?> SearchAsync(
            TrackQuery query,
            CancellationToken cancellationToken = default)
        {
            CallCount++;

            if (_cancellationException)
            {
                return Task.FromCanceled<LyricsResult?>(cancellationToken);
            }

            return Task.FromResult(_result);
        }
    }

    private sealed class ThrowingProvider : ILyricsProvider
    {
        public Task<LyricsResult?> SearchAsync(
            TrackQuery query,
            CancellationToken cancellationToken = default)
        {
            throw new HttpRequestException("Provider failed");
        }
    }
}
