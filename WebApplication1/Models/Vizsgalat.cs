using Contracts;

namespace OrvosApi.Models;

public class Vizsgalat
{
    public Guid Id { get; set; }
    public string BetegTajSzam { get; set; } = string.Empty;
    public VizsgalatKategoria Kategoria { get; set; }
    public Sulyossag Sulyossag { get; set; }
    public VizsgalatStatusz Statusz { get; set; }
    public string? Zarojelentes { get; set; }
    public string? FelirtGyogyszerek { get; set; }

    public Beteg? Beteg { get; set; }
}