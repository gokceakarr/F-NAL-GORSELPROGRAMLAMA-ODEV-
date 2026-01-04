using GokceMauiOdev.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace GokceMauiOdev.Views;

public partial class HavaDurumuSayfasi : ContentPage
{
    public ObservableCollection<SehirHavaDurumu> Sehirler { get; set; } = new();
    string dosyaYolu = Path.Combine(FileSystem.Current.AppDataDirectory, "sehirler.json");

    public HavaDurumuSayfasi()
    {
        InitializeComponent();
        SehirListesi.ItemsSource = Sehirler;
        KayitliSehirleriYukle();
    }

    private void KayitliSehirleriYukle()
    {
        if (File.Exists(dosyaYolu))
        {
            var json = File.ReadAllText(dosyaYolu);
            var liste = JsonConvert.DeserializeObject<List<SehirHavaDurumu>>(json);
            foreach (var s in liste) Sehirler.Add(s);
        }
    }

    private void SehirEkle(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(SehirGiris.Text))
        {
            Sehirler.Add(new SehirHavaDurumu { Name = SehirGiris.Text });
            File.WriteAllText(dosyaYolu, JsonConvert.SerializeObject(Sehirler));
            SehirGiris.Text = "";
        }
    }
}