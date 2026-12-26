using GuthrieNews.Core.Models;
using GuthrieNews.Core.Parsing;

namespace GuthrieNews.Core.Tests;

public class RssAndHtmlParserTests
{
    [Fact]
    public void RssParser_ReadsTitleLinkDateAndSnippet()
    {
        var xml = File.ReadAllText(Path.Combine("Fixtures", "sample-rss.xml"));
        var items = RssFeedParser.Parse(xml, "gnp-news", "Guthrie News Page", NewsCategory.News, 10, false);

        Assert.Equal(2, items.Count);
        Assert.Equal("Guthrie council approves downtown lighting", items[0].Title);
        Assert.Equal("https://guthrienewspage.com/guthrie-council-approves-downtown-lighting/", items[0].Url);
        Assert.Equal(NewsCategory.News, items[0].Category);
        Assert.Contains("downtown lighting", items[0].Snippet);
        Assert.NotNull(items[0].PublishedUtc);
        Assert.Equal(NewsCategory.Obituary, items[1].Category);
    }

    [Fact]
    public void GuthrieNewsLeaderParser_ReadsObituariesHtml()
    {
        var html = File.ReadAllText(Path.Combine("Fixtures", "gnl-obituaries.html"));
        var items = GuthrieNewsLeaderParser.ParseArticles(
            html, "gnl-obits", "Guthrie News Leader", NewsCategory.Obituary, 21);

        Assert.Equal(2, items.Count);
        Assert.Equal("Herman Joseph Flasch", items[0].Title);
        Assert.Equal("https://www.guthrienewsleader.net/obituaries/herman-joseph-flasch", items[0].Url);
        Assert.Equal(NewsCategory.Obituary, items[0].Category);
        Assert.NotNull(items[0].PublishedUtc);
        Assert.Contains("passed away", items[0].Snippet);
    }

    [Fact]
    public void LoganCountyParser_ReadsNewsFlashHtml()
    {
        var html = File.ReadAllText(Path.Combine("Fixtures", "logan-newsflash.html"));
        var items = LoganCountyParser.ParseNewsFlash(html, "logan-county", "Logan County", 31);

        Assert.Single(items);
        Assert.Equal("Countywide Burn Ban Lifted", items[0].Title);
        Assert.Equal("https://www.logancountyok.com/m/newsflash/Home/Detail/181", items[0].Url);
        Assert.Equal(NewsCategory.Notice, items[0].Category);
        Assert.NotNull(items[0].PublishedUtc);
    }

    [Fact]
    public void CityOfGuthrieParser_FindsModuleAndReadsPosts()
    {
        var home = File.ReadAllText(Path.Combine("Fixtures", "city-home.html"));
        var moduleUrl = CityOfGuthrieParser.FindNewsModuleUrl(home);
        Assert.NotNull(moduleUrl);
        Assert.Contains("pt=N", moduleUrl);
        Assert.Contains("tn=cityofguthriecom", moduleUrl);

        var script = File.ReadAllText(Path.Combine("Fixtures", "city-posts.js"));
        var items = CityOfGuthrieParser.ParsePostsScript(script, "city-guthrie", "City of Guthrie", 30);
        Assert.Single(items);
        Assert.Equal("DBE Public Notice for Airport Projects June 2025", items[0].Title);
        Assert.Equal(CityOfGuthrieParser.HomeUrl, items[0].Url);
        Assert.Equal(NewsCategory.Notice, items[0].Category);
        Assert.NotNull(items[0].PublishedUtc);
    }
}
