using System.Net;
using System.Text;

namespace LyricsBridge.Tests;

public sealed class LrcLibProviderTests
{
    [Fact]
    public async Task PrefersSyncedLyrics()
    {
        using HttpClient httpClient = CreateHttpClient(
            """{"syncedLyrics":"[00:10.00]Synced","plainLyrics":"Plain"}""");
        LrcLibProvider provider = new LrcLibProvider(httpClient);

        LyricsResult? result = await provider.SearchAsync(
            new TrackQuery("Title", "Artist"));

        Assert.NotNull(result);
        Assert.True(result!.IsSynced);
        Assert.Equal("[00:10.00]Synced", result.Text);
        Assert.Equal("LRCLIB", result.Source);
    }

    [Fact]
    public async Task FallsBackToPlainLyrics()
    {
        using HttpClient httpClient = CreateHttpClient(
            """{"syncedLyrics":"","plainLyrics":"Plain"}""");
        LrcLibProvider provider = new LrcLibProvider(httpClient);

        LyricsResult? result = await provider.SearchAsync(
            new TrackQuery("Title", "Artist"));

        Assert.NotNull(result);
        Assert.False(result!.IsSynced);
        Assert.Equal("Plain", result.Text);
    }

    [Fact]
    public async Task ReturnsNullForNotFound()
    {
        using HttpClient httpClient = CreateHttpClient("{}", HttpStatusCode.NotFound);
        LrcLibProvider provider = new LrcLibProvider(httpClient);

        LyricsResult? result = await provider.SearchAsync(
            new TrackQuery("Unknown", "Nobody"));

        Assert.Null(result);
    }

    [Fact]
    public async Task SendsTrackFieldsAndUserAgent()
    {
        RecordingHandler handler = new RecordingHandler(
            """{"plainLyrics":"Plain"}""",
            HttpStatusCode.OK);
        using HttpClient httpClient = new HttpClient(handler);
        LrcLibProvider provider = new LrcLibProvider(httpClient);

        await provider.SearchAsync(
            new TrackQuery("My Song", "My Artist", "My Album", 123.5));

        Assert.NotNull(handler.RequestUri);
        Assert.Contains("track_name=My%20Song", handler.RequestUri!.Query);
        Assert.Contains("artist_name=My%20Artist", handler.RequestUri.Query);
        Assert.Contains("album_name=My%20Album", handler.RequestUri.Query);
        Assert.Contains("duration=123.5", handler.RequestUri.Query);
        Assert.Contains(handler.UserAgent!, value => value.Contains("LyricsBridge/0.1.0"));
    }

    private static HttpClient CreateHttpClient(string json, HttpStatusCode status = HttpStatusCode.OK)
    {
        return new HttpClient(new RecordingHandler(json, status));
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly string _json;
        private readonly HttpStatusCode _status;

        public RecordingHandler(string json, HttpStatusCode status)
        {
            _json = json;
            _status = status;
        }

        public Uri? RequestUri { get; private set; }
        public IEnumerable<string>? UserAgent { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            request.Headers.TryGetValues("User-Agent", out IEnumerable<string>? values);
            UserAgent = values;

            return Task.FromResult(new HttpResponseMessage(_status)
            {
                Content = new StringContent(_json, Encoding.UTF8, "application/json")
            });
        }
    }
}
