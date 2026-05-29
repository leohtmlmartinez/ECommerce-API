using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Productos.Commands.ActualizarProducto;

public class ActualizarProductoHandler : IRequestHandler<ActualizarProductoCommand>
{
    private readonly IProductoRepositorio _repo;
    private readonly ICategoriaRepositorio _categoriaRepo;

    public ActualizarProductoHandler(IProductoRepositorio repo, ICategoriaRepositorio categoriaRepo)
    {
        _repo = repo;
        _categoriaRepo = categoriaRepo;
    }

    public async Task Handle(ActualizarProductoCommand cmd, CancellationToken ct)
    {
        var producto = await _repo.ObtenerPorIdAsync(cmd.Id, ct)
            ?? throw new NotFoundException(nameof(Producto), cmd.Id);

        _ = await _categoriaRepo.ObtenerPorIdAsync(cmd.CategoriaId, ct)
            ?? throw new NotFoundException(nameof(Categoria), cmd.CategoriaId);

        // La regla de negocio vive en la entidad
        producto.Actualizar(cmd.Nombre, cmd.Precio, cmd.Stock, cmd.CategoriaId);

        await _repo.ActualizarAsync(producto, ct);
    }
}
