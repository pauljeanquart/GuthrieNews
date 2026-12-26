using GuthrieNews.Core.Models;
using GuthrieNews.Core.Time;

namespace GuthrieNews.ViewModels;

public sealed class NewsItemViewModel
{
    public NewsItemViewModel(NewsItem item)
    {
        Item = item;
    }

    public NewsItem Item { get; }
    public string Title => Item.Title;
    public string SourceName => Item.SourceName;
    public string CategoryLabel => Item.Category switch
    {
        NewsCategory.Obituary => "Obituary",
        NewsCategory.Notice => "Notice",
        _ => "News"
    };
    public string PublishedLabel => CentralTime.Format(Item.PublishedUtc);
    public string? Snippet => Item.Snippet;
    public bool HasSnippet => !string.IsNullOrWhiteSpace(Item.Snippet);
    public string Url => Item.Url;
}
