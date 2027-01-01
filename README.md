# LyricsBridge

LyricsBridge is a small C# library that searches for track lyrics through one or more providers.

## Installation

```shell
dotnet add package Giingerr01.LyricsBridge
```

## Usage

```csharp
using LyricsBridge;

using HttpClient httpClient = new HttpClient();
LrcLibProvider provider = new LrcLibProvider(httpClient);
LyricsClient client = new LyricsClient(provider);

LyricsResult? result = await client.SearchAsync(
    new TrackQuery(
        title: "Shape of You",
        artist: "Ed Sheeran",
        album: "Divide",
        duration: 233));

if (result is null)
{
    Console.WriteLine("No lyrics found.");
}
else
{
    Console.WriteLine($"Source: {result.Source}");
    Console.WriteLine($"Synced: {result.IsSynced}");
    Console.WriteLine(result.Text);
}
```

The library is built for `netstandard2.0` and `net10.0`. The `netstandard2.0` build can be used by a .NET Framework 4.8 application.
