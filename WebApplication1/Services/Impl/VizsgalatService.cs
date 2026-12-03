using Contracts;
using OrvosApi.Exceptions;
using OrvosApi.Models;
using OrvosApi.Repositories;

namespace OrvosApi.Services.Impl;

public class VizsgalatService(
    IVizsgalatRepository vizsgalatRepository,
    IBetegRepository betegRepository) : IVizsgalatService
{
    public async Task<List<VizsgalatDto>> GetAllAsync()
    {
        var vizsgalatok = await vizsgalatRepository.GetAllAsync();
        var aktivDb = vizsgalatok.Count(v => v.Statusz != VizsgalatStatusz.Kivizsgalt);

        return vizsgalatok.Select(v => ToDto(v, aktivDb)).ToList();
    }

    public async Task<VizsgalatDto> GetByIdAsync(Guid id)
    {
        var vizsgalat = await vizsgalatRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"A(z) '{id}' azonosítójú vizsgálat nem található.");

        var aktivDb = await vizsgalatRepository.CountActiveAsync();
        return ToDto(vizsgalat, aktivDb);
    }

    public async Task<VizsgalatDto> CreateAsync(CreateVizsgalatRequestDto request)
    {
        var taj = request.BetegTajSzam.Trim();
        if (!await betegRepository.ExistsAsync(taj))
        {
            throw new BusinessRuleException($"Nem létezik beteg a megadott '{taj}' TAJ-számmal.");
        }

        var vizsgalat = new Vizsgalat
        {
            BetegTajSzam = taj,
            Kategoria = request.Kategoria,
            Sulyossag = request.Sulyossag,
            Statusz = VizsgalatStatusz.Felvett,
            Zarojelentes = string.IsNullOrWhiteSpace(request.Zarojelentes) ? null : request.Zarojelentes.Trim(),
            FelirtGyogyszerek = string.IsNullOrWhiteSpace(request.FelirtGyogyszerek) ? null : request.FelirtGyogyszerek.Trim()
        };

        vizsgalatRepository.Add(vizsgalat);
        await vizsgalatRepository.SaveChangesAsync();

        var aktivDb = await vizsgalatRepository.CountActiveAsync();
        return ToDto(vizsgalat, aktivDb);
    }

    public async Task UpdateAsync(Guid id, UpdateVizsgalatRequestDto request)
    {
        var vizsgalat = await vizsgalatRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"A(z) '{id}' azonosítójú vizsgálat nem található.");

        // 1. Státusz csak előre haladhat (Felvett -> VizsgalatAlatt -> Kivizsgalt)
        if (request.Statusz < vizsgalat.Statusz)
        {
            throw new BusinessRuleException(
                $"A vizsgálat státusza nem állítható vissza ({vizsgalat.Statusz} -> {request.Statusz}).");
        }

        // 2. Kivizsgált állapothoz kötelező a zárójelentés
        if (request.Statusz == VizsgalatStatusz.Kivizsgalt && string.IsNullOrWhiteSpace(request.Zarojelentes))
        {
            throw new BusinessRuleException("Kivizsgált állapothoz kötelező kitölteni a zárójelentést.");
        }

        vizsgalat.Kategoria = request.Kategoria;
        vizsgalat.Sulyossag = request.Sulyossag;
        vizsgalat.Statusz = request.Statusz;
        vizsgalat.Zarojelentes = string.IsNullOrWhiteSpace(request.Zarojelentes) ? null : request.Zarojelentes.Trim();
        vizsgalat.FelirtGyogyszerek = string.IsNullOrWhiteSpace(request.FelirtGyogyszerek) ? null : request.FelirtGyogyszerek.Trim();

        await vizsgalatRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var vizsgalat = await vizsgalatRepository.GetByIdAsync(id)
            ?? throw new EntityNotFoundException($"A(z) '{id}' azonosítójú vizsgálat nem található.");

        vizsgalatRepository.Delete(vizsgalat);
        await vizsgalatRepository.SaveChangesAsync();
    }

    public double CalculateEstimatedWaitTimeMinutes(
        VizsgalatKategoria kategoria,
        Sulyossag sulyossag,
        int aktivVizsgalatokSzama)
    {
        if (aktivVizsgalatokSzama < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aktivVizsgalatokSzama), "Az aktív vizsgálatok száma nem lehet negatív.");
        }

        double alapPerc = kategoria switch
        {
            VizsgalatKategoria.Altalanos => 15.0,
            VizsgalatKategoria.Kontroll => 10.0,
            VizsgalatKategoria.Reszletes => 30.0,
            _ => throw new ArgumentOutOfRangeException(nameof(kategoria))
        };

        double sulyozas = sulyossag switch
        {
            Sulyossag.Enyhe => 1.0,
            Sulyossag.Kozepes => 0.75,
            Sulyossag.Surgos => 0.25,
            _ => throw new ArgumentOutOfRangeException(nameof(sulyossag))
        };

        double leterheltseg = aktivVizsgalatokSzama switch
        {
            <= 2 => 1.0,
            <= 5 => 1.2,
            <= 7 => 1.4,
            _ => 2.0
        };

        return alapPerc * sulyozas * leterheltseg;
    }

    private VizsgalatDto ToDto(Vizsgalat v, int aktivVizsgalatokSzama) => new()
    {
        Id = v.Id,
        BetegTajSzam = v.BetegTajSzam,
        Kategoria = v.Kategoria,
        Sulyossag = v.Sulyossag,
        Statusz = v.Statusz,
        Zarojelentes = v.Zarojelentes,
        FelirtGyogyszerek = v.FelirtGyogyszerek,
        BecsultVarakozasiIdoPerc = v.Statusz == VizsgalatStatusz.Kivizsgalt
            ? 0
            : CalculateEstimatedWaitTimeMinutes(v.Kategoria, v.Sulyossag, aktivVizsgalatokSzama)
    };
}