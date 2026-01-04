namespace GokceMauiOdev.Models;

public class SehirHavaDurumu
{
    public string Name { get; set; }
    public string Source => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={FormatCityName(Name)}&basla=1&bitir=5&rC=111&rZ=fff";

    private string FormatCityName(string name)
    {
        return name.ToUpper()
            .Replace("Ç", "C").Replace("Ğ", "G").Replace("İ", "I")
            .Replace("Ö", "O").Replace("Ş", "S").Replace("Ü", "U");
    }
}