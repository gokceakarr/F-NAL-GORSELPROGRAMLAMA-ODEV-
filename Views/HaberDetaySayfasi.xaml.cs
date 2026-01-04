using GokceMauiOdev.Models;
using Microsoft.Maui.ApplicationModel.DataTransfer; 

namespace GokceMauiOdev.Views;

public partial class HaberDetaySayfasi : ContentPage
{
    HaberOgesi _haber;

    public HaberDetaySayfasi(HaberOgesi haber)
    {
        InitializeComponent();
        _haber = haber;
        BindingContext = _haber;
    }

    private async void PaylasButon_Clicked(object sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _haber.Link,
            Title = _haber.Title
        });
    }
}