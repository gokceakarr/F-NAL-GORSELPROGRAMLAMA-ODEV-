namespace GokceMauiOdev.Views;
public partial class AyarlarSayfasi : ContentPage
{
    public AyarlarSayfasi() => InitializeComponent();
    private void TemaDegistir(object sender, ToggledEventArgs e)
    {
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }
}