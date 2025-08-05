using Xunit;
using UrlShortenerProject;

public class UrlServiceTests
{
    [Fact]
    public void ShortenUrl_ShouldReturnShortLink()
    {
        var fakeRepo = new InMemoryUrlRepository();
        var service = new UrlShortener(fakeRepo);

        var originalUrl = "https://github.com";
        var shortUrl = service.Shorten(originalUrl);

        Assert.StartsWith("https://sho.rt/", shortUrl);
        Assert.NotNull(shortUrl);
    }

    [Fact]
    public void ResolveUrl_ShouldReturnOriginalUrl()
    {
        var repo = new InMemoryUrlRepository();
        var service = new UrlShortener(repo);

        var original = "https://github.com";
        var shortUrl = service.Shorten(original);
        var resolved = service.Expand(shortUrl);

        Assert.Equal(original, resolved);
    }
}
