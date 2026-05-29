using ECommerce.Domain.Entities;

namespace ECommerce.Application.Contracts.Persistence;

public interface IProductoRepositorio
{
    Task<IEnumerable<Producto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<Producto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistePorNombreAsync(string nombre, CancellationToken ct = default);
    Task AgregarAsync(Producto producto, CancellationToken ct = default);
    Task ActualizarAsync(Producto producto, CancellationToken ct = default);
    Task EliminarAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Producto>> ObtenerPorCategoriaAsync(Guid categoriaId, CancellationToken ct = default);
}
