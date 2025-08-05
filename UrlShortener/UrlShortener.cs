using System;

namespace UrlShortenerProject;

public class UrlShortener
{
    private readonly IUrlMapDb _db;

    public UrlShortener(IUrlMapDb db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public string Shorten(string longUrl)
    {
        if (string.IsNullOrWhiteSpace(longUrl) || !Uri.IsWellFormedUriString(longUrl, UriKind.Absolute))
        {
            throw new ArgumentException("Invalid URL provided.");
        }

        var code = Guid.NewGuid().ToString("N")[..6];
        var shortUrl = $"https://sho.rt/{code}";

        _db.SaveUrlMapping(shortUrl, longUrl);

        return shortUrl;
    }

    public string Expand(string shortUrl)
    {
        if (string.IsNullOrWhiteSpace(shortUrl))
            throw new ArgumentException("Short URL cannot be empty.", nameof(shortUrl));

        var original = _db.GetLongUrl(shortUrl);

        if (original == null)
            throw new InvalidOperationException("Short URL not found.");

        return original;
    }
}
