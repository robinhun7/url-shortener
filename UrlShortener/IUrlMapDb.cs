using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrlShortenerProject
{
    public interface IUrlMapDb
    {
        string GetLongUrl(string shortUrl);
        void SaveUrlMapping(string shortUrl, string longUrl);
    }
}
