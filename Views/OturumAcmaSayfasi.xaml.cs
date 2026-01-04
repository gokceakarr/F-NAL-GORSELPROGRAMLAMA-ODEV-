using GokceMauiOdev.Services;

namespace GokceMauiOdev.Views;

public partial class OturumAcmaSayfasi : ContentPage
{
    FirebaseServisi _servis = new FirebaseServisi();

    public OturumAcmaSayfasi()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string token = await _servis.LoginAsync(EmailEntry.Text, PasswordEntry.Text);
        if (!string.IsNullOrEmpty(token))
        {
            Application.Current.MainPage = new AppShell(); 
        }
        else
            await DisplayAlert("Hata", "Giriş başarısız", "Tamam");
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string token = await _servis.RegisterAsync(EmailEntry.Text, PasswordEntry.Text);
        if (!string.IsNullOrEmpty(token))
            await DisplayAlert("Başarılı", "Kayıt olundu, giriş yapabilirsiniz", "Tamam");
        else
            await DisplayAlert("Hata", "Kayıt başarısız", "Tamam");
    }
}