namespace GuthrieNews.Core.Fetching;

public sealed class HttpFeedClient : IFeedClient, IDisposable
{
    public const string UserAgent = "GuthrieNews/1.0 (Android; +https://github.com/pauljeanquart/GuthrieNews)";

    private readonly HttpClient _httpClient;
    private readonly bool _ownsClient;

    public HttpFeedClient(HttpClient? httpClient = null)
    {
        if (httpClient is null)
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(25)
            };
            _ownsClient = true;
        }
        else
        {
            _httpClient = httpClient;
        }

        if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
        {
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent);
        }

        if (!_httpClient.DefaultRequestHeaders.Accept.Any())
        {
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/rss+xml, application/xml, text/xml, text/html, application/javascript, */*");
        }
    }

    public async Task<string> GetStringAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }

    public void Dispose()
    {
        if (_ownsClient)
        {
            _httpClient.Dispose();
        }
    }
}
