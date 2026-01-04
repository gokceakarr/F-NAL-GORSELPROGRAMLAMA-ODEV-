using Newtonsoft.Json; // Bu kütüphane gerekli

namespace GokceMauiOdev.Models;

public class HaberOgesi
{
    public string Title { get; set; }
    public string Link { get; set; }
    public string Description { get; set; }
    public string PubDate { get; set; }

    // API'den gelen 'thumbnail' verisini ImageUrl olarak kullanacağız
    [JsonProperty("thumbnail")] 
    public string ImageUrl { get; set; } 
}