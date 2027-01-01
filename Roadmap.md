# LyricsBridge Roadmap

**Author:** giingerr01
**Package ID:** `Giingerr01.LyricsBridge`
**Targets:** `netstandard2.0` (for .NET Framework 4.8 / MusicBee) and `net10.0`

Finish each phase before starting the next. Create folders and files only when a phase needs them.

## Phase 0: Setup
- [ ] Create the solution, library and xUnit test project
- [ ] Configure targets, `Nullable`, `LangVersion` and PolySharp
- [ ] Add README, LICENSE and `.gitignore`
- [ ] Add a GitHub Actions workflow that builds and tests

**Done when:** it builds for both targets with no warnings.

## Phase 1: First working provider
- [ ] Add `TrackQuery`, `LyricsResult` and `ILyricsProvider`
- [ ] Add the LRCLIB provider using `/api/get`, with a proper `User-Agent`
- [ ] Accept an `HttpClient` and a `CancellationToken`
- [ ] Test with fake JSON responses

**Done when:** one real song returns lyrics and the tests pass.

## Phase 2: MusicBee proof
- [ ] Reference the library from `mb_Enhanced_Lyrics`
- [ ] Copy all required DLLs to MusicBee's `Plugins` folder
- [ ] Add `AssemblyResolve` if a DLL fails to load
- [ ] Connect the plugin's disk cache

**Done when:** lyrics appear inside MusicBee and still load after a restart.

## Phase 3: Parsing and matching
- [ ] Add `SyncedLine` and `LrcParser` (line and word timestamps)
- [ ] Add `TrackNormalizer` for "(Remastered)" and "feat."
- [ ] Try the original title first, then the cleaned one
- [ ] Add LRCLIB `/api/search` as a backup
- [ ] Reject results whose duration differs by more than 3 seconds, when duration is known

**Done when:** your own list of test songs returns the correct versions.

## Phase 4: Fallback and errors
- [ ] Add `LyricsClient`, trying providers in order
- [ ] Add a timeout for each provider
- [ ] If synced lyrics are preferred, keep a plain result as a backup while looking further
- [ ] Record why each provider failed
- [ ] On HTTP 429 ("too many requests"), wait before using that provider again

**Done when:** fake providers prove that timeouts, errors and wrong matches fall through correctly.

## Phase 5: First public preview
- [ ] Write a quick-start guide and a guide for adding providers
- [ ] Add a small console sample
- [ ] Publish version `0.1.0` to NuGet

**Done when:** someone else can use it from the README alone.

## Phase 6: More providers (one at a time)
- [ ] Check each service's terms and available official API first
- [ ] Consider NetEase, Genius, Musixmatch and AZLyrics
- [ ] Skip any that require bypassing access controls
- [ ] Add `HtmlAgilityPack` only if a permitted provider needs HTML parsing

**Done when:** each added provider has tests and documented limits.

## Phase 7: Only if needed
- [ ] In-memory cache, with "not found" entries that expire
- [ ] Fuzzy match scoring
- [ ] Builder-style configuration
- [ ] Querying two providers at once
- [ ] Single-DLL bundling with ILRepack

**Done when:** each addition solves a problem you have actually seen.

## Phase 8: Version 1.0
- [ ] Review public names and types
- [ ] Add XML documentation and symbol packages
- [ ] Automate NuGet publishing from version tags
- [ ] Retest on .NET Framework 4.8 and .NET 10

**Done when:** people have used the preview and the public API has stopped changing.
