using GokceMauiOdev.Models;
using GokceMauiOdev.Services;

namespace GokceMauiOdev.Views;

public partial class GorevDetaySayfasi : ContentPage
{
    YapilacakGorev _gorev;
    FirebaseServisi _servis = new FirebaseServisi();
    bool _yeniKayitMi;

    public GorevDetaySayfasi(YapilacakGorev gorev)
    {
        InitializeComponent();
        
        if (gorev == null)
        {
            // Yeni görev ekleme
            _gorev = new YapilacakGorev { Date = DateTime.Now };
            _yeniKayitMi = true;
        }
        else
        {
            // Düzenleme yapılabilmesi için:
            _gorev = gorev;
            _yeniKayitMi = false;
        }

        BindingContext = _gorev; // görevi firebasede oluşturduğum database'e aktarması için
    }

    private async void Kaydet_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_gorev.Title))
        {
            await DisplayAlert("Hata", "Lütfen bir başlık girin", "Tamam");
            return;
        }

        if (_yeniKayitMi)
            await _servis.GorevEkle(_gorev);
        else
            await _servis.GorevGuncelle(_gorev);

        await Navigation.PopAsync();
    }
}