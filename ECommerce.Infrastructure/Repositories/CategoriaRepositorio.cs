using Microsoft.EntityFrameworkCore;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;

namespace ECommerce.Infrastructure.Repositories;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly ApplicationDbContext _ctx;

    public CategoriaRepositorio(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Categoria>> ObtenerTodasAsync(CancellationToken ct = default)
        => await _ctx.Categorias.AsNoTracking().ToListAsync(ct);

    public async Task<Categoria?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Categorias.FindAsync(new object[] { id }, ct);

    public async Task<bool> ExistePorNombreAsync(string nombre, CancellationToken ct = default)
        => await _ctx.Categorias.AnyAsync(c => c.Nombre == nombre, ct);

    public async Task AgregarAsync(Categoria categoria, CancellationToken ct = default)
    {
        await _ctx.Categorias.AddAsync(categoria, ct);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Categoria categoria, CancellationToken ct = default)
    {
        _ctx.Categorias.Update(categoria);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(Guid id, CancellationToken ct = default)
    {
        var categoria = await _ctx.Categorias.FindAsync(new object[] { id }, ct);
        if (categoria is not null)
        {
            _ctx.Categorias.Remove(categoria);
            await _ctx.SaveChangesAsync(ct);
        }
    }
}
