using Adopciones.Application.Common;
using Adopciones.Application.DTOs;
using Adopciones.Application.Interfaces;
using Adopciones.Domain.Entities;
using Adopciones.Domain.Enums;
using Adopciones.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Adopciones.Infrastructure.Repositories;

// Acceso a la tabla Mascotas con Entity Framework Core.
// Hace las consultas (por Id y listado con filtros y paginación) y guarda
// las altas, ediciones y bajas en SQL Server. Implementa IMascotaRepository.
internal sealed class MascotaRepository : IMascotaRepository
{
    private readonly AppDbContext _db;

    public MascotaRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Mascota?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Mascotas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public Task<Mascota?> GetByIdWithEspecieAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Mascotas
            .AsNoTracking()
            .Include(m => m.Especie)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task<PagedResult<Mascota>> GetPagedAsync(
        MascotaQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Clamp(query.Page, 1, MascotaQuery.PaginaMaxima);
        var pageSize = Math.Clamp(query.PageSize, 1, MascotaQuery.TamanoPaginaMaximo);

        IQueryable<Mascota> consulta = _db.Mascotas
            .AsNoTracking()
            .Include(m => m.Especie);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var texto = query.Search.Trim();
            consulta = consulta.Where(m =>
                m.Nombre.Contains(texto) ||
                m.Raza.Contains(texto) ||
                m.Historia.Contains(texto));
        }

        if (query.EspecieId.HasValue)
        {
            consulta = consulta.Where(m => m.EspecieId == query.EspecieId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Tamano) &&
            Enum.TryParse<Tamano>(query.Tamano.Trim(), ignoreCase: true, out var tamano))
        {
            consulta = consulta.Where(m => m.Tamano == tamano);
        }

        var textoEstado = string.IsNullOrWhiteSpace(query.Estado)
            ? nameof(EstadoMascota.Disponible)
            : query.Estado.Trim();

        if (!Enum.TryParse<EstadoMascota>(textoEstado, ignoreCase: true, out var estado))
        {
            estado = EstadoMascota.Disponible;
        }

        consulta = consulta.Where(m => m.Estado == estado);

        var total = await consulta.CountAsync(cancellationToken);
        var items = await consulta
            .OrderBy(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Mascota>(items, page, pageSize, total);
    }

    public async Task<Mascota> AddAsync(Mascota mascota, CancellationToken cancellationToken = default)
    {
        await _db.Mascotas.AddAsync(mascota, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return mascota;
    }

    public async Task UpdateAsync(Mascota mascota, CancellationToken cancellationToken = default)
    {
        if (_db.Entry(mascota).State == EntityState.Detached)
        {
            _db.Attach(mascota);
        }

        _db.Entry(mascota).State = EntityState.Modified;

        if (mascota.Especie is not null)
        {
            _db.Entry(mascota.Especie).State = EntityState.Unchanged;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Mascota mascota, CancellationToken cancellationToken = default)
    {
        _db.Mascotas.Remove(mascota);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Mascotas.AnyAsync(m => m.Id == id, cancellationToken);
}
