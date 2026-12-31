# LyricBridge — Development Roadmap & Architecture

**Author:** giingerr01  
**Package ID:** `Giingerr01.LyricBridge`  
**Target Framework:** `netstandard2.0` (Compatible with .NET Framework 4.8 / MusicBee & Modern .NET 8/9/10+)  

---

## Final Target Folder Structure

```text
LyricBridge/
├── .github/
│   └── workflows/
│       ├── ci.yml                     # Automated build & unit tests on push/PR
│       └── publish-nuget.yml          # Automated NuGet release on version tags
├── docs/
│   ├── providers.md                   # Supported providers, rate limits, & auth requirements
│   └── musicbee-integration.md        # Guide for ILRepack/merging DLLs for MusicBee plugins
├── samples/
│   └── LyricBridge.ConsoleSample/     # Quick CLI demo app to test queries interactively
├── src/
│   └── LyricBridge/
│       ├── Abstractions/
│       │   ├── ILyricsProvider.cs     # Core contract every provider implements
│       │   ├── ILyricsClient.cs       # Main entry point interface for consumers
│       │   └── ILyricsCache.cs        # Pluggable caching interface (Memory/Disk)
│       ├── Models/
│       │   ├── TrackQuery.cs          # Input: Title, Artist, Album, Duration, ISRC
│       │   ├── LyricsResult.cs        # Output: Plain text, Synced lines, Metadata, Source
│       │   ├── SyncedLine.cs          # Timestamped lyric line (TimeSpan + Text + WordSync)
│       │   ├── LyricsFormat.cs        # Enum: Plain, SyncedLrc, EnhancedLrc (Word-by-Word)
│       │   └── ProviderFailure.cs     # Diagnostics for why a fallback provider failed
│       ├── Pipeline/
│       │   ├── LyricsClient.cs        # Orchestrator managing fallback chains & timeouts
│       │   ├── LyricsClientBuilder.cs # Fluent configuration API (.AddProvider(), .UseCache())
│       │   ├── TrackNormalizer.cs     # Strips "(Remastered)", "feat.", extra whitespace
│       │   └── LrcParser.cs           # Parses/serializes [mm:ss.xx] and <mm:ss.xx> formats
│       ├── Providers/
│       │   ├── Base/
│       │   │   └── HttpLyricsProvider.cs # Shared HttpClient helpers, User-Agent, retry logic
│       │   ├── LrcLib/
│       │   │   └── LrcLibProvider.cs     # Priority 1: Fast, free, synced & plain lyrics API
│       │   ├── Genius/
│       │   │   └── GeniusProvider.cs     # Priority 2: High coverage plain lyrics scraper
│       │   ├── Musixmatch/
│       │   │   └── MusixmatchProvider.cs # Priority 3: Token-based synced/plain lyrics
│       │   ├── NetEase/
│       │   │   └── NetEaseProvider.cs    # Priority 4: Strong Asian & global synced catalog
│       │   └── AZLyrics/
│       │       └── AZLyricsProvider.cs   # Priority 5: HTML fallback scraper
│       ├── Caching/
│       │   └── InMemoryLyricsCache.cs # Default thread-safe LRU/TTL memory cache
│       ├── Exceptions/
│       │   └── LyricBridgeException.cs
│       └── LyricBridge.csproj
├── tests/
│   └── LyricBridge.Tests/
│       ├── Pipeline/
│       │   ├── TrackNormalizerTests.cs
│       │   ├── LrcParserTests.cs
│       │   └── FallbackOrchestratorTests.cs
│       ├── Providers/
│       │   ├── LrcLibTests.cs         # Mocked JSON responses + optional live integration tests
│       │   └── GeniusTests.cs
│       └── LyricBridge.Tests.csproj
├── .gitignore
├── LyricBridge.sln
├── README.md
└── ROADMAP.md
```

---

## Development Checkpoints

### Checkpoint 1: Foundation & Core Contracts
**Goal:** Establish the architectural skeleton so any provider can be plugged in without changing core logic.
- [ ] Initialize solution, `netstandard2.0` class library, and `xUnit` test project.
- [ ] Configure `PolySharp`, `Nullable`, and modern `LangVersion` in `.csproj`.
- [ ] Define `TrackQuery` (supporting `Title`, `Artist`, `Album`, `Duration`, `Isrc`, and `PreferSynced`).
- [ ] Define `LyricsResult` and `SyncedLine` (supporting plain text, line-synced LRC, and word-synced ELRC).
- [ ] Define `ILyricsProvider` with capability flags (`SupportsSynced`, `RequiresAuth`, `Priority`).
- [ ] Build `LrcParser` to convert raw `.lrc` strings into structured `List<SyncedLine>` and vice versa.
- [ ] **Milestone:** Solution compiles cleanly with zero warnings; `LrcParser` passes unit tests.

---

### Checkpoint 2: Fallback Engine & Query Normalization
**Goal:** Build the brain that queries providers in order, handles failures gracefully, and maximizes match accuracy.
- [ ] Build `TrackNormalizer` to clean dirty metadata (e.g., `"Song Name (2011 Remaster) [feat. Artist]"` $\rightarrow$ `"Song Name"`).
- [ ] Implement `LyricsClient` & `LyricsClientBuilder` (fluent builder pattern).
- [ ] Implement **Sequential Fallback Strategy** (try Provider A $\rightarrow$ if null/error/plain-only when synced requested $\rightarrow$ try Provider B).
- [ ] Implement **Duration Validation** (reject false-positive matches if track duration differs by more than $\pm 3$ seconds).
- [ ] Implement **Aggregated Diagnostics** (return list of `ProviderFailure` reasons if all providers fail).
- [ ] Add `CancellationToken` and per-provider timeout support.
- [ ] **Milestone:** Mocked unit tests prove the pipeline falls back automatically on timeouts, HTTP 404s, and duration mismatches.

---

### Checkpoint 3: First Wave of Providers (API-First)
**Goal:** Get real lyrics flowing end-to-end using reliable JSON APIs before tackling fragile HTML scrapers.
- [ ] Create `HttpLyricsProvider` base class (injectable `HttpClient`, proper `User-Agent` headers, safe JSON deserialization).
- [ ] **Provider 1 — LRCLIB (`LrcLibProvider`):** Implement exact match (`/api/get`) and fuzzy search fallback (`/api/search`).
- [ ] **Provider 2 — NetEase Cloud Music (`NetEaseProvider`):** Implement search + lyric endpoint for synced LRC & translations.
- [ ] Build `samples/LyricBridge.ConsoleSample` to test real songs interactively.
- [ ] **Milestone:** Fetch both synced and plain lyrics for real tracks from the CLI sample app.

---

### Checkpoint 4: Second Wave of Providers (Web Scrapers & Token APIs)
**Goal:** Expand catalog coverage to match commercial players by adding HTML scrapers and token-based providers.
- [ ] **Provider 3 — Genius (`GeniusProvider`):** Implement search API/scrape + `HtmlAgilityPack` DOM parsing for plain lyrics.
- [ ] **Provider 4 — Musixmatch (`MusixmatchProvider`):** Implement anonymous user-token acquisition, token caching, and subtitle/richsync fetching.
- [ ] **Provider 5 — AZLyrics (`AZLyricsProvider`):** Implement HTML scraping with polite rate-limiting/delays to prevent IP blocks.
- [ ] Add **Smart Upgrade Fallback** (e.g., if LRCLIB has no synced lyrics, check Musixmatch for synced; if none exist anywhere, return Genius plain lyrics).
- [ ] **Milestone:** High hit-rate across mainstream, indie, and international tracks.

---

### Checkpoint 5: Resilience, Caching & Performance
**Goal:** Make the library production-ready for desktop apps like MusicBee where speed and rate-limit safety matter.
- [ ] Implement `ILyricsCache` and default `InMemoryLyricsCache` (cache hits *and* negative hits so missing tracks aren't spammed).
- [ ] Add optional **Parallel Race Mode** (query top 2 providers simultaneously and pick the highest-scoring match).
- [ ] Implement **Circuit Breaker / Cooldown** (temporarily skip a provider for $N$ minutes if it returns HTTP 429 Too Many Requests or 403 Forbidden).
- [ ] Add fuzzy string matching score (Levenshtein / Jaro-Winkler) to rank search results accurately.
- [ ] **Milestone:** Repeated queries resolve in `<1ms` from cache; rate-limited providers automatically back off without slowing down the pipeline.

---

### Checkpoint 6: MusicBee Integration & NuGet Release (Finish Line)
**Goal:** Package the library for public consumption on NuGet and verify seamless integration in a `.NET Framework 4.8` MusicBee plugin.
- [ ] Test `LyricBridge.dll` inside a `.NET Framework 4.8` MusicBee plugin (`mb_Enhanced_Lyrics` or test plugin).
- [ ] Document `ILRepack` / single-DLL bundling steps in `docs/musicbee-integration.md`.
- [ ] Write comprehensive `README.md` with quickstart code snippets, provider table, and custom provider guide.
- [ ] Set up GitHub Actions CI (`ci.yml`) to run tests on every commit.
- [ ] Configure NuGet packaging (`SymbolPackageFormat=snupkg`, XML doc comments) and publish `Giingerr01.LyricBridge` `v1.0.0`.
- [ ] **Milestone:** `dotnet add package Giingerr01.LyricBridge` works out-of-the-box in both `.NET 4.8` and `.NET 8+` projects.
