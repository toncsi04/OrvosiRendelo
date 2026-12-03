using OrvosApi.Models;

namespace OrvosApi.Repositories;

public interface IVizsgalatRepository
{
    Task<List<Vizsgalat>> GetAllAsync();
    Task<Vizsgalat?> GetByIdAsync(Guid id);
    Task<int> CountActiveAsync();
    void Add(Vizsgalat vizsgalat);
    void Delete(Vizsgalat vizsgalat);
    Task SaveChangesAsync();
}