using OrvosApi.Models;

namespace OrvosApi.Repositories;

public interface IBetegRepository
{
    Task<List<Beteg>> GetAllAsync();
    Task<Beteg?> GetByTajAsync(string tajSzam);
    Task<bool> ExistsAsync(string tajSzam);
    void Add(Beteg beteg);
    void Delete(Beteg beteg);
    Task SaveChangesAsync();
}