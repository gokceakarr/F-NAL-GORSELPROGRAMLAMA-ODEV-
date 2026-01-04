using GokceMauiOdev.Models;
using Newtonsoft.Json.Linq;

namespace GokceMauiOdev.Views;

public partial class HaberlerSayfasi : ContentPage
{
    // varsayılan olarak manşet haberleri koydum.
    string varsayilanUrl = "https://www.trthaber.com/manset_articles.rss";

    public HaberlerSayfasi()
    {
        InitializeComponent();
        // Sayfa açılınca varsayılan(manşet) gelsin
        HaberleriYukle(varsayilanUrl);
    }

    // Haberleri yükleyen ana fonksiyon 
    private async void HaberleriYukle(string rssUrl)
    {
        Yukleniyor.IsVisible = true;
        Yukleniyor.IsRunning = true;
        HaberListesi.ItemsSource = null; 

        try 
        {
            string apiUrl = $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";
            
            using var client = new HttpClient();
            var json = await client.GetStringAsync(apiUrl);
            var data = JObject.Parse(json);
            
            var items = data["items"].ToObject<List<HaberOgesi>>();
            HaberListesi.ItemsSource = items;
        } 
        catch 
        {
            await DisplayAlert("Hata", "Haberler yüklenirken hata oluştu.", "Tamam");
        }
        finally
        {
            Yukleniyor.IsVisible = false;
            Yukleniyor.IsRunning = false;
        }
    }

    // Haberin üzerine tıklandığında detay sayfasına gidiliyor.
    private async void HaberSecildi(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is HaberOgesi secilen)
        {
            await Navigation.PushAsync(new HaberDetaySayfasi(secilen));
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    // Üstteki diğer kategorilere geçiş yapmak için
    private void KategoriDegistir(object sender, EventArgs e)
    {
        var buton = sender as Button;
        
        foreach (var child in ((HorizontalStackLayout)buton.Parent).Children)
        {
            if(child is Button b) b.BackgroundColor = Color.FromArgb("#333333");
        }

        // Tıklanan butonun rengi
        buton.BackgroundColor = Color.FromArgb("#dc66b7ff");

        // Butonun içindeki linki alıp ve yükler
        string yeniUrl = buton.CommandParameter.ToString();
        HaberleriYukle(yeniUrl);
    }
}