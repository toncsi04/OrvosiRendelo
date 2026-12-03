using System.ComponentModel.DataAnnotations;

namespace Contracts;

public class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateOnly date)
        {
            return date <= DateOnly.FromDateTime(DateTime.Today);
        }
        return true;
    }
}

public class BetegDto
{
    public string TajSzam { get; set; } = string.Empty;
    public string Nev { get; set; } = string.Empty;
    public string Telefonszam { get; set; } = string.Empty;
    public DateOnly SzuletesiDatum { get; set; }
    public string Lakcim { get; set; } = string.Empty;
}

public class CreateBetegRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "A TAJ-szám megadása kötelező.")]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$", ErrorMessage = "A TAJ-szám formátuma XXX-XXX-XXX legyen.")]
    public string TajSzam { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "A név megadása kötelező.")]
    public string Nev { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "A telefonszám megadása kötelező.")]
    public string Telefonszam { get; set; } = string.Empty;

    [Required(ErrorMessage = "A születési dátum megadása kötelező.")]
    [NotFutureDate(ErrorMessage = "A születési dátum nem lehet jövőbeli.")]
    public DateOnly? SzuletesiDatum { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "A lakcím megadása kötelező.")]
    public string Lakcim { get; set; } = string.Empty;
}

public class UpdateBetegRequestDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "A név megadása kötelező.")]
    public string Nev { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "A telefonszám megadása kötelező.")]
    public string Telefonszam { get; set; } = string.Empty;

    [Required(ErrorMessage = "A születési dátum megadása kötelező.")]
    [NotFutureDate(ErrorMessage = "A születési dátum nem lehet jövőbeli.")]
    public DateOnly? SzuletesiDatum { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "A lakcím megadása kötelező.")]
    public string Lakcim { get; set; } = string.Empty;
}