namespace GokceMauiOdev;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Uygulama ilk açıldığında direkt AppShell (Menüler) yerine
        // önce Oturum Açma sayfasını başlatıyoruz.
        MainPage = new Views.OturumAcmaSayfasi();
    }
}