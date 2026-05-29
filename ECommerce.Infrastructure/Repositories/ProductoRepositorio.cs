using Microsoft.EntityFrameworkCore;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;

namespace ECommerce.Infrastructure.Repositories;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly ApplicationDbContext _ctx;

    public ProductoRepositorio(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Producto>> ObtenerTodosAsync(CancellationToken ct = default)
        => await _ctx.Productos.AsNoTracking().ToListAsync(ct);

    public async Task<Producto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Productos.FindAsync(new object[] { id }, ct);

    public async Task<bool> ExistePorNombreAsync(string nombre, CancellationToken ct = default)
        => await _ctx.Productos.AnyAsync(p => p.Nombre == nombre, ct);

    public async Task AgregarAsync(Producto producto, CancellationToken ct = default)
    {
        await _ctx.Productos.AddAsync(producto, ct);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(Producto producto, CancellationToken ct = default)
    {
        _ctx.Productos.Update(producto);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(Guid id, CancellationToken ct = default)
    {
        var producto = await _ctx.Productos.FindAsync(new object[] { id }, ct);
        if (producto is not null)
        {
            _ctx.Productos.Remove(producto);
            await _ctx.SaveChangesAsync(ct);
        }
    }

    public async Task<IEnumerable<Producto>> ObtenerPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default)
        => await _ctx.Productos.AsNoTracking().Where(p => p.CategoriaId == categoriaId).ToListAsync(ct);
}
