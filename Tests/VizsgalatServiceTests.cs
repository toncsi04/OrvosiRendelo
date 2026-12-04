using Contracts;
using NSubstitute;
using OrvosApi.Exceptions;
using OrvosApi.Models;
using OrvosApi.Repositories;
using OrvosApi.Services.Impl;

namespace Tests;

public class VizsgalatServiceTests
{
    private readonly IVizsgalatRepository _vizsgalatRepo = Substitute.For<IVizsgalatRepository>();
    private readonly IBetegRepository _betegRepo = Substitute.For<IBetegRepository>();
    private readonly VizsgalatService _service;

    public VizsgalatServiceTests()
    {
        _service = new VizsgalatService(_vizsgalatRepo, _betegRepo);
    }

    [Theory]
    // Kategória * Súlyosság * Leterheltség
    [InlineData(VizsgalatKategoria.Altalanos, Sulyossag.Enyhe, 0, 15.0 * 1.0 * 1.0)]     // 15 perc
    [InlineData(VizsgalatKategoria.Kontroll, Sulyossag.Kozepes, 2, 10.0 * 0.75 * 1.0)]   // 7.5 perc
    [InlineData(VizsgalatKategoria.Reszletes, Sulyossag.Surgos, 3, 30.0 * 0.25 * 1.2)]   // 9 perc
    [InlineData(VizsgalatKategoria.Altalanos, Sulyossag.Kozepes, 5, 15.0 * 0.75 * 1.2)]  // 13.5 perc
    [InlineData(VizsgalatKategoria.Reszletes, Sulyossag.Enyhe, 6, 30.0 * 1.0 * 1.4)]     // 42 perc
    [InlineData(VizsgalatKategoria.Kontroll, Sulyossag.Surgos, 7, 10.0 * 0.25 * 1.4)]    // 3.5 perc
    [InlineData(VizsgalatKategoria.Reszletes, Sulyossag.Enyhe, 8, 30.0 * 1.0 * 2.0)]     // 60 perc
    [InlineData(VizsgalatKategoria.Altalanos, Sulyossag.Surgos, 12, 15.0 * 0.25 * 2.0)]  // 7.5 perc
    public void CalculateEstimatedWaitTimeMinutes_ReturnsExpectedMinutes(
        VizsgalatKategoria kategoria,
        Sulyossag sulyossag,
        int aktivVizsgalatok,
        double elvartPerc)
    {
        // Act
        var eredmeny = _service.CalculateEstimatedWaitTimeMinutes(kategoria, sulyossag, aktivVizsgalatok);

        // Assert
        Assert.Equal(elvartPerc, eredmeny, precision: 2);
    }

    [Fact]
    public async Task CreateAsync_ThrowsBusinessRuleException_WhenPatientDoesNotExist()
    {
        // Arrange
        _betegRepo.ExistsAsync("123-456-789").Returns(false);
        var request = new CreateVizsgalatRequestDto
        {
            BetegTajSzam = "123-456-789",
            Kategoria = VizsgalatKategoria.Altalanos,
            Sulyossag = Sulyossag.Enyhe
        };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task UpdateAsync_ThrowsBusinessRuleException_WhenStatusMovesBackwards()
    {
        // Arrange
        var id = Guid.NewGuid();
        _vizsgalatRepo.GetByIdAsync(id).Returns(new Vizsgalat
        {
            Id = id,
            Statusz = VizsgalatStatusz.VizsgalatAlatt
        });

        var request = new UpdateVizsgalatRequestDto
        {
            Kategoria = VizsgalatKategoria.Altalanos,
            Sulyossag = Sulyossag.Enyhe,
            Statusz = VizsgalatStatusz.Felvett // Visszalépés tiltott!
        };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.UpdateAsync(id, request));
    }

    [Fact]
    public async Task UpdateAsync_ThrowsBusinessRuleException_WhenKivizsgaltWithoutZarojelentes()
    {
        // Arrange
        var id = Guid.NewGuid();
        _vizsgalatRepo.GetByIdAsync(id).Returns(new Vizsgalat
        {
            Id = id,
            Statusz = VizsgalatStatusz.VizsgalatAlatt
        });

        var request = new UpdateVizsgalatRequestDto
        {
            Kategoria = VizsgalatKategoria.Altalanos,
            Sulyossag = Sulyossag.Enyhe,
            Statusz = VizsgalatStatusz.Kivizsgalt,
            Zarojelentes = "   " // Üres / csak whitespace tiltott!
        };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.UpdateAsync(id, request));
    }

    [Fact]
    public async Task UpdateAsync_Succeeds_WhenKivizsgaltWithValidZarojelentes()
    {
        // Arrange
        var id = Guid.NewGuid();
        var letezo = new Vizsgalat
        {
            Id = id,
            Statusz = VizsgalatStatusz.VizsgalatAlatt
        };
        _vizsgalatRepo.GetByIdAsync(id).Returns(letezo);

        var request = new UpdateVizsgalatRequestDto
        {
            Kategoria = VizsgalatKategoria.Kontroll,
            Sulyossag = Sulyossag.Kozepes,
            Statusz = VizsgalatStatusz.Kivizsgalt,
            Zarojelentes = "Minden rendben, gyógyult."
        };

        // Act
        await _service.UpdateAsync(id, request);

        // Assert
        Assert.Equal(VizsgalatStatusz.Kivizsgalt, letezo.Statusz);
        Assert.Equal("Minden rendben, gyógyult.", letezo.Zarojelentes);
        await _vizsgalatRepo.Received(1).SaveChangesAsync();
    }
}