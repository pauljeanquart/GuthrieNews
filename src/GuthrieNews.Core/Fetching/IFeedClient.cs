namespace GuthrieNews.Core.Fetching;

public interface IFeedClient
{
    Task<string> GetStringAsync(string url, CancellationToken cancellationToken = default);
}
