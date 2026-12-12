using Adopciones.Application.Interfaces;
using Adopciones.Domain.Entities;
using Adopciones.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Adopciones.Infrastructure.Repositories;

// Lee el catálogo de especies y consulta especies por identificador mediante AppDbContext.
internal sealed class EspecieRepository : IEspecieRepository
{
    private readonly AppDbContext _db;

    public EspecieRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Especie>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Especies
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync(cancellationToken);

    public Task<Especie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Especies
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Especies.AnyAsync(e => e.Id == id, cancellationToken);
}
