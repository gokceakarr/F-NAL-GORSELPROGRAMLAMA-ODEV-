using GokceMauiOdev.Models;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;

namespace GokceMauiOdev.Views;

public partial class KurlarSayfasi : ContentPage
{
    public ObservableCollection<Doviz> Kurlar { get; set; } = new();

    public KurlarSayfasi()
    {
        InitializeComponent();
        KurListesi.ItemsSource = Kurlar;
        VerileriYukle();
    }

    private async void Yenile_Tiklandi(object sender, EventArgs e)
    {
        await VerileriYukle();
    }

    private async Task VerileriYukle()
    {
        YuklemeEkrani.IsVisible = true;
        await Task.Delay(1000); // 1 saniye bekleyip sayfanın güncellendiğini göstermek amaçlı

        try
        {
            using var client = new HttpClient();
            string url = "https://finans.truncgil.com/today.json";
            var json = await client.GetStringAsync(url);
            
            var data = JObject.Parse(json);
            Kurlar.Clear();

            // --- ANA PARA BİRİMLERİ ---
            KuruEkle(data, "USD", "ABD Doları");
            KuruEkle(data, "EUR", "Euro");
            KuruEkle(data, "GBP", "İngiliz Sterlini");
            KuruEkle(data, "CHF", "İsviçre Frangı");
            KuruEkle(data, "CAD", "Kanada Doları");
            KuruEkle(data, "RUB", "Rus Rublesi");
            KuruEkle(data, "JPY", "Japon Yeni"); 
            KuruEkle(data, "AZN", "Azerbaycan Manatı");

            // --- ALTIN ve DEĞERLİ MADENLER ---
            KuruEkle(data, "GA", "Gram Altın");
            KuruEkle(data, "C", "Çeyrek Altın");
            KuruEkle(data, "GÜMÜŞ", "Gümüş");

            // --- KRİPTO PARALAR ---
            KuruEkle(data, "BTC", "Bitcoin");
            KuruEkle(data, "ETH", "Ethereum");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Veriler çekilemedi. İnternetini kontrol et.", "Tamam");
        }
        finally
        {
            YuklemeEkrani.IsVisible = false;
        }
    }

    private void KuruEkle(JObject data, string apiKey, string gorunenAd)
    {
        try 
        {
            // API'den gelen veriyi modele çevirir
            var item = data[apiKey]; 
            
            if (item != null)
            {
                Kurlar.Add(new Doviz 
                { 
                    Name = gorunenAd, 
                    Buying = item["Alış"]?.ToString(), 
                    Selling = item["Satış"]?.ToString(),
                    Change = "%" + item["Değişim"]?.ToString()
                });
            }
        }
        catch 
        {
            // Eğer bir kur bulunamazsa programım çökmesin diye, sadece o kuru atlar.
        }
    }
}