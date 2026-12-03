using Contracts;
using Microsoft.EntityFrameworkCore;
using OrvosApi.Models;

namespace OrvosApi.Repositories.Impl;

public class VizsgalatRepository(AppDbContext context) : IVizsgalatRepository
{
    public Task<List<Vizsgalat>> GetAllAsync() =>
        context.Vizsgalatok.AsNoTracking().ToListAsync();

    public Task<Vizsgalat?> GetByIdAsync(Guid id) =>
        context.Vizsgalatok.FirstOrDefaultAsync(v => v.Id == id);

    public Task<int> CountActiveAsync() =>
        context.Vizsgalatok.CountAsync(v => v.Statusz != VizsgalatStatusz.Kivizsgalt);

    public void Add(Vizsgalat vizsgalat) => context.Vizsgalatok.Add(vizsgalat);

    public void Delete(Vizsgalat vizsgalat) => context.Vizsgalatok.Remove(vizsgalat);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}