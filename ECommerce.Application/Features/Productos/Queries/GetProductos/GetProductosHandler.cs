using MediatR;
using ECommerce.Application.Contracts.Persistence;

namespace ECommerce.Application.Features.Productos.Queries.GetProductos;

public class GetProductosHandler : IRequestHandler<GetProductosQuery, IEnumerable<ProductoDto>>
{
    private readonly IProductoRepositorio _repo;

    public GetProductosHandler(IProductoRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<ProductoDto>> Handle(
        GetProductosQuery request, CancellationToken cancellationToken)
    {
        var productos = await _repo.ObtenerTodosAsync(cancellationToken);

        return productos.Select(p => new ProductoDto(p.Id, p.Nombre, p.Precio, p.Stock, p.CategoriaId));
    }
}
