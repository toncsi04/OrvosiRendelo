namespace OrvosApi.Models;

public class Beteg
{
    public string TajSzam { get; set; } = string.Empty;
    public string Nev { get; set; } = string.Empty;
    public string Telefonszam { get; set; } = string.Empty;
    public DateOnly SzuletesiDatum { get; set; }
    public string Lakcim { get; set; } = string.Empty;

    public List<Vizsgalat> Vizsgalatok { get; set; } = new();
}