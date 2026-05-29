using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Application.Features.Productos.Queries.GetProductos;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Productos.Queries.GetProductoById;

public class GetProductoByIdHandler : IRequestHandler<GetProductoByIdQuery, ProductoDto>
{
    private readonly IProductoRepositorio _repo;

    public GetProductoByIdHandler(IProductoRepositorio repo) => _repo = repo;

    public async Task<ProductoDto> Handle(
        GetProductoByIdQuery request, CancellationToken cancellationToken)
    {
        var producto = await _repo.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Producto), request.Id);

        return new ProductoDto(producto.Id, producto.Nombre, producto.Precio, producto.Stock, producto.CategoriaId);
    }
}
