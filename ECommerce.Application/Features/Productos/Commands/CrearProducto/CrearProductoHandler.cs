using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Productos.Commands.CrearProducto;

public class CrearProductoHandler : IRequestHandler<CrearProductoCommand, CrearProductoResponse>
{
    private readonly IProductoRepositorio _repo;
    private readonly ICategoriaRepositorio _categoriaRepo;

    public CrearProductoHandler(IProductoRepositorio repo, ICategoriaRepositorio categoriaRepo)
    {
        _repo = repo;
        _categoriaRepo = categoriaRepo;
    }

    public async Task<CrearProductoResponse> Handle(
        CrearProductoCommand cmd, CancellationToken cancellationToken)
    {
        // Verificar que la categoría existe
        _ = await _categoriaRepo.ObtenerPorIdAsync(cmd.CategoriaId, cancellationToken)
            ?? throw new NotFoundException(nameof(Categoria), cmd.CategoriaId);

        // La regla de negocio vive en la entidad
        var producto = Producto.Crear(cmd.Nombre, cmd.Precio, cmd.Stock, cmd.CategoriaId);

        await _repo.AgregarAsync(producto, cancellationToken);

        return new CrearProductoResponse(
            producto.Id,
            producto.Nombre,
            producto.Precio,
            producto.Stock,
            producto.CategoriaId);
    }
}
