# GuthrieNews

GuthrieNews is a .NET 10 MAUI Android app that consolidates Guthrie, Oklahoma local news, official notices, and obituaries. The default report covers the last day in Central Time (`America/Chicago`) and links every item to the original source.

## What the app shows

- **News & Notices**: local stories and official city/county updates
- **Obituaries**: recent obituaries from Guthrie outlets
- **Last Day / Last 7 Days**: the header always names the active Central Time window
- Pull-to-refresh, light/dark theme support, and a source-status sheet
- Direct links that open the original article, notice, or obituary in the Android browser

## Sources

The report matches the Daily Guthrie local news mix:

1. **Guthrie News Page**
   - News: `https://guthrienewspage.com/feed/`
   - Obituaries: `https://guthrienewspage.com/category/obituary/feed/`
2. **Guthrie News Leader**
   - News RSS and homepage: `https://www.guthrienewsleader.net/rss.xml`, `https://www.guthrienewsleader.net/`
   - Obituaries: `https://www.guthrienewsleader.net/obituaries`
3. **OKC TV stations**, kept only when a story mentions Guthrie or Logan County communities
   - KOCO 5: `https://www.koco.com/local-news-rss`
   - News 9: `https://www.news9.com/oklahoma-city-news.rss`
   - KFOR: `https://kfor.com/news/local/feed/`
   - Fox 25: `https://okcfox.com/news/local.rss`
4. **Official local government**
   - City of Guthrie: `https://cityofguthrie.com/`
   - Logan County: `https://logancountyok.com/` and `https://www.logancountyok.com/m/newsflash`

A slow or failing source is recorded in the status sheet and does not block the rest of the report. Duplicate stories across outlets are collapsed, preferring the local original.

## Solution layout

- `src/GuthrieNews.Core` — fetchers, parsers, Central Time windowing, relevance filtering, and deduplication
- `src/GuthrieNews` — .NET 10 MAUI Android app
- `tests/GuthrieNews.Core.Tests` — unit tests for parsing, date windows, keyword filtering, and deduplication

## Local build and test

Requirements:

- .NET 10 SDK
- `maui-android` workload
- JDK 17
- Android SDK with API 36

```bash
dotnet workload install maui-android
dotnet test tests/GuthrieNews.Core.Tests/GuthrieNews.Core.Tests.csproj
dotnet publish src/GuthrieNews/GuthrieNews.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk
```

The Release APK is written under `src/GuthrieNews/bin/Release/net10.0-android/publish/`.

On a connected device or emulator:

```bash
dotnet build src/GuthrieNews/GuthrieNews.csproj -f net10.0-android -t:Run
```

## Cutting a release APK

GitHub Actions builds an installable APK for every tagged release.

1. Push a version tag:

   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   ```

2. The `Release APK` workflow builds `GuthrieNews-1.0.0.apk`, attaches it to the GitHub Release, and uploads it as a workflow artifact.

You can also publish a GitHub Release or run the workflow manually from the Actions tab.

### Optional signing secrets

If these repository secrets are set, the release APK is signed with your keystore:

- `ANDROID_KEYSTORE_BASE64`
- `ANDROID_KEYSTORE_PASSWORD`
- `ANDROID_KEY_ALIAS`
- `ANDROID_KEY_PASSWORD`

If they are not set, the workflow generates an ephemeral keystore so the APK is still directly installable on Android.

CI on `main` and pull requests runs the unit tests, builds a Release APK, and uploads that APK as a workflow artifact.
