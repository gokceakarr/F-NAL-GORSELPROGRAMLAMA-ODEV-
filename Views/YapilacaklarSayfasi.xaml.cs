using GokceMauiOdev.Models;
using GokceMauiOdev.Services;
using System.Collections.ObjectModel;

namespace GokceMauiOdev.Views;

public partial class YapilacaklarSayfasi : ContentPage
{
    FirebaseServisi _servis = new FirebaseServisi();
    public ObservableCollection<YapilacakGorev> Gorevler { get; set; } = new();

    public YapilacaklarSayfasi()
    {
        InitializeComponent();
        GorevListesi.ItemsSource = Gorevler;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await VerileriYukle();
    }

    private async Task VerileriYukle()
    {
        // Listeyi temizleyip veritabanından güncel halini çekiyor
        var items = await _servis.GorevleriGetir();
        Gorevler.Clear();
        foreach (var i in items) Gorevler.Add(i);
    }

    // Yeni ekleme butonu
    private async void EkleTiklandi(object sender, EventArgs e)
    {
        // Parametre olarak 'null' gönderiyoruz ki yeni kayıt olduğunu anlasın
        await Navigation.PushAsync(new GorevDetaySayfasi(null));
    }

    // Listeden seçerek düzenleme
    private async void GorevSecildi(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is YapilacakGorev secilen)
        {
            // Seçilen görevi detay sayfasına gönderiyoruz
            await Navigation.PushAsync(new GorevDetaySayfasi(secilen));
            GorevListesi.SelectedItem = null;
        }
    }

    // yana kaydırınca silme 
    private async void Sil_Tiklandi(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        var gorev = swipeItem.CommandParameter as YapilacakGorev;

        bool cevap = await DisplayAlert("Silinsin mi?", "Bu görevi silmek istediğine emin misin?", "Evet", "Hayır");
        if (cevap)
        {
            await _servis.GorevSil(gorev.Key);
            await VerileriYukle();
        }
    }
}