using System.Collections.Generic;
using UrlShortenerProject;

public class InMemoryUrlRepository : IUrlMapDb
{
    private readonly Dictionary<string, string> _storage = new();

    public string GetLongUrl(string shortUrl)
    {
        _storage.TryGetValue(shortUrl, out var longUrl);
        return longUrl;
    }

    public void SaveUrlMapping(string shortUrl, string longUrl)
    {
        _storage[shortUrl] = longUrl;
    }
}
