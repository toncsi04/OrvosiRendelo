using System.ComponentModel.DataAnnotations;

namespace Contracts;

public class VizsgalatDto
{
    public Guid Id { get; set; }
    public string BetegTajSzam { get; set; } = string.Empty;
    public VizsgalatKategoria Kategoria { get; set; }
    public Sulyossag Sulyossag { get; set; }
    public VizsgalatStatusz Statusz { get; set; }
    public string? Zarojelentes { get; set; }
    public string? FelirtGyogyszerek { get; set; }
    public double BecsultVarakozasiIdoPerc { get; set; }
}

public class CreateVizsgalatRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "A beteg TAJ-száma kötelező.")]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$", ErrorMessage = "A TAJ-szám formátuma XXX-XXX-XXX legyen.")]
    public string BetegTajSzam { get; set; } = string.Empty;

    [Required]
    public VizsgalatKategoria Kategoria { get; set; }

    [Required]
    public Sulyossag Sulyossag { get; set; }

    public string? Zarojelentes { get; set; }
    public string? FelirtGyogyszerek { get; set; }
}

public class UpdateVizsgalatRequestDto
{
    [Required]
    public VizsgalatKategoria Kategoria { get; set; }

    [Required]
    public Sulyossag Sulyossag { get; set; }

    [Required]
    public VizsgalatStatusz Statusz { get; set; }

    public string? Zarojelentes { get; set; }
    public string? FelirtGyogyszerek { get; set; }
}