using Contracts;

namespace OrvosApi.Services;

public interface IVizsgalatService
{
    Task<List<VizsgalatDto>> GetAllAsync();
    Task<VizsgalatDto> GetByIdAsync(Guid id);
    Task<VizsgalatDto> CreateAsync(CreateVizsgalatRequestDto request);
    Task UpdateAsync(Guid id, UpdateVizsgalatRequestDto request);
    Task DeleteAsync(Guid id);
    double CalculateEstimatedWaitTimeMinutes(VizsgalatKategoria kategoria, Sulyossag sulyossag, int aktivVizsgalatokSzama);
}