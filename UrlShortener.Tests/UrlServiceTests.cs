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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Shorten_ShouldThrow_WhenOriginalUrlIsInvalid(string invalidUrl)
    {
        var service = new UrlShortener(new InMemoryUrlRepository());

        var ex = Assert.Throws<ArgumentException>(() => service.Shorten(invalidUrl));
        Assert.Contains("Long URL cannot be empty", ex.Message);
    }

    [Fact]
    public void Resolve_ShouldThrow_WhenShortUrlNotFound()
    {
        var service = new UrlShortener(new InMemoryUrlRepository());

        var ex = Assert.Throws<InvalidOperationException>(() => service.Expand("https://sho.rt/abacus"));
        Assert.Equal("Short URL not found.", ex.Message);
    }


}
