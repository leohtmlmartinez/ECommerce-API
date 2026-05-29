using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Productos.Commands.EliminarProducto;

public class EliminarProductoHandler : IRequestHandler<EliminarProductoCommand>
{
    private readonly IProductoRepositorio _repo;

    public EliminarProductoHandler(IProductoRepositorio repo) => _repo = repo;

    public async Task Handle(EliminarProductoCommand cmd, CancellationToken cancellationToken)
    {
        var producto = await _repo.ObtenerPorIdAsync(cmd.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Producto), cmd.Id);

        await _repo.EliminarAsync(producto.Id, cancellationToken);
    }
}
