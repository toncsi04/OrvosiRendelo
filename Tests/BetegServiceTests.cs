using Contracts;
using NSubstitute;
using OrvosApi.Exceptions;
using OrvosApi.Models;
using OrvosApi.Repositories;
using OrvosApi.Services.Impl;
using Xunit;

namespace Tests;

public class BetegServiceTests
{
    private readonly IBetegRepository _betegRepo = Substitute.For<IBetegRepository>();
    private readonly BetegService _service;

    public BetegServiceTests()
    {
        _service = new BetegService(_betegRepo);
    }

    [Fact]
    public async Task CreateAsync_ThrowsBusinessRuleException_WhenTajAlreadyExists()
    {
        // Arrange
        _betegRepo.ExistsAsync("111-222-333").Returns(true);
        var request = new CreateBetegRequestDto
        {
            TajSzam = "111-222-333",
            Nev = "Teszt Elek",
            Telefonszam = "+36301234567",
            SzuletesiDatum = new DateOnly(1990, 5, 10),
            Lakcim = "Debrecen, Egyetem tér 1."
        };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetByTajAsync_ThrowsEntityNotFoundException_WhenPatientDoesNotExist()
    {
        // Arrange
        _betegRepo.GetByTajAsync("999-999-999").Returns((Beteg?)null);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _service.GetByTajAsync("999-999-999"));
    }
}