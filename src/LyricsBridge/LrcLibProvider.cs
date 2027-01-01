using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LyricsBridge;

public sealed class LrcLibProvider : ILyricsProvider
{
    private const string BaseUrl = "https://lrclib.net/api/get";
    private const string UserAgent =
        "LyricsBridge/0.1.0 (+https://github.com/giingerr01/LyricsBridge)";

    private readonly HttpClient _httpClient;

    public LrcLibProvider()
        : this(new HttpClient())
    {
    }

    public LrcLibProvider(HttpClient httpClient)
    {
        if (httpClient is null)
        {
            throw new ArgumentNullException(nameof(httpClient));
        }

        _httpClient = httpClient;
    }

    public async Task<LyricsResult?> SearchAsync(
        TrackQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query is null)
        {
            throw new ArgumentNullException(nameof(query));
        }

        using HttpRequestMessage request =
            new HttpRequestMessage(HttpMethod.Get, BuildRequestUri(query));
        request.Headers.UserAgent.ParseAdd(UserAgent);

        using HttpResponseMessage response =
            await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

#if NETSTANDARD2_0
        string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#else
        string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#endif

        LrcLibResponse? lrcLibResponse = JsonSerializer.Deserialize<LrcLibResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        string? syncedLyrics = lrcLibResponse?.SyncedLyrics;
        if (!string.IsNullOrWhiteSpace(syncedLyrics))
        {
            return new LyricsResult(syncedLyrics!, true, "LRCLIB");
        }

        string? plainLyrics = lrcLibResponse?.PlainLyrics;
        if (!string.IsNullOrWhiteSpace(plainLyrics))
        {
            return new LyricsResult(plainLyrics!, false, "LRCLIB");
        }

        return null;
    }

    private static Uri BuildRequestUri(TrackQuery query)
    {
        StringBuilder url = new StringBuilder(BaseUrl);
        url.Append("?track_name=").Append(Uri.EscapeDataString(query.Title));
        url.Append("&artist_name=").Append(Uri.EscapeDataString(query.Artist));

        if (!string.IsNullOrWhiteSpace(query.Album))
        {
            url.Append("&album_name=").Append(Uri.EscapeDataString(query.Album!));
        }

        if (query.Duration.HasValue)
        {
            url.Append("&duration=").Append(
                query.Duration.Value.ToString("0.###", CultureInfo.InvariantCulture));
        }

        return new Uri(url.ToString());
    }

    private sealed class LrcLibResponse
    {
        [JsonPropertyName("syncedLyrics")]
        public string? SyncedLyrics { get; set; }

        [JsonPropertyName("plainLyrics")]
        public string? PlainLyrics { get; set; }
    }
}
