using ECommerce.Domain.Entities;

namespace ECommerce.Application.Contracts.Persistence;

public interface ICategoriaRepositorio
{
    Task<IEnumerable<Categoria>> ObtenerTodasAsync(CancellationToken ct = default);
    Task<Categoria?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistePorNombreAsync(string nombre, CancellationToken ct = default);
    Task AgregarAsync(Categoria categoria, CancellationToken ct = default);
    Task ActualizarAsync(Categoria categoria, CancellationToken ct = default);
    Task EliminarAsync(Guid id, CancellationToken ct = default);
}
