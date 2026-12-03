using Contracts;
using OrvosApi.Exceptions;
using OrvosApi.Models;
using OrvosApi.Repositories;

namespace OrvosApi.Services.Impl;

public class BetegService(IBetegRepository betegRepository) : IBetegService
{
    public async Task<List<BetegDto>> GetAllAsync()
    {
        var betegek = await betegRepository.GetAllAsync();
        return betegek.Select(ToDto).ToList();
    }

    public async Task<BetegDto> GetByTajAsync(string tajSzam)
    {
        var beteg = await betegRepository.GetByTajAsync(tajSzam)
            ?? throw new EntityNotFoundException($"A(z) '{tajSzam}' TAJ-számú beteg nem található.");

        return ToDto(beteg);
    }

    public async Task<BetegDto> CreateAsync(CreateBetegRequestDto request)
    {
        var taj = request.TajSzam.Trim();
        if (await betegRepository.ExistsAsync(taj))
        {
            throw new BusinessRuleException($"A(z) '{taj}' TAJ-szám már létezik a rendszerben.");
        }

        var beteg = new Beteg
        {
            TajSzam = taj,
            Nev = request.Nev.Trim(),
            Telefonszam = request.Telefonszam.Trim(),
            SzuletesiDatum = request.SzuletesiDatum!.Value,
            Lakcim = request.Lakcim.Trim()
        };

        betegRepository.Add(beteg);
        await betegRepository.SaveChangesAsync();

        return ToDto(beteg);
    }

    public async Task UpdateAsync(string tajSzam, UpdateBetegRequestDto request)
    {
        var beteg = await betegRepository.GetByTajAsync(tajSzam)
            ?? throw new EntityNotFoundException($"A(z) '{tajSzam}' TAJ-számú beteg nem található.");

        beteg.Nev = request.Nev.Trim();
        beteg.Telefonszam = request.Telefonszam.Trim();
        beteg.SzuletesiDatum = request.SzuletesiDatum!.Value;
        beteg.Lakcim = request.Lakcim.Trim();

        await betegRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(string tajSzam)
    {
        var beteg = await betegRepository.GetByTajAsync(tajSzam)
            ?? throw new EntityNotFoundException($"A(z) '{tajSzam}' TAJ-számú beteg nem található.");

        betegRepository.Delete(beteg);
        await betegRepository.SaveChangesAsync();
    }

    private static BetegDto ToDto(Beteg b) => new()
    {
        TajSzam = b.TajSzam,
        Nev = b.Nev,
        Telefonszam = b.Telefonszam,
        SzuletesiDatum = b.SzuletesiDatum,
        Lakcim = b.Lakcim
    };
}