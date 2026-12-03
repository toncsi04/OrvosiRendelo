using Microsoft.EntityFrameworkCore;
using OrvosApi.Models;

namespace OrvosApi.Repositories.Impl;

public class BetegRepository(AppDbContext context) : IBetegRepository
{
    public Task<List<Beteg>> GetAllAsync() =>
        context.Betegek.AsNoTracking().ToListAsync();

    public Task<Beteg?> GetByTajAsync(string tajSzam) =>
        context.Betegek.FirstOrDefaultAsync(b => b.TajSzam == tajSzam);

    public Task<bool> ExistsAsync(string tajSzam) =>
        context.Betegek.AnyAsync(b => b.TajSzam == tajSzam);

    public void Add(Beteg beteg) => context.Betegek.Add(beteg);

    public void Delete(Beteg beteg) => context.Betegek.Remove(beteg);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}