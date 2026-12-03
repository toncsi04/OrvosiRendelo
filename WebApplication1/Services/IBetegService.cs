using Contracts;

namespace OrvosApi.Services;

public interface IBetegService
{
    Task<List<BetegDto>> GetAllAsync();
    Task<BetegDto> GetByTajAsync(string tajSzam);
    Task<BetegDto> CreateAsync(CreateBetegRequestDto request);
    Task UpdateAsync(string tajSzam, UpdateBetegRequestDto request);
    Task DeleteAsync(string tajSzam);
}