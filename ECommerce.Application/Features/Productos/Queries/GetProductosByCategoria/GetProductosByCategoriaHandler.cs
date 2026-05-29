using MediatR;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Application.Features.Productos.Queries.GetProductos;

namespace ECommerce.Application.Features.Productos.Queries.GetProductosByCategoria;

public class GetProductosByCategoriaHandler
    : IRequestHandler<GetProductosByCategoriaQuery, IEnumerable<ProductoDto>>
{
    private readonly IProductoRepositorio _repo;

    public GetProductosByCategoriaHandler(IProductoRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<ProductoDto>> Handle(
        GetProductosByCategoriaQuery request, CancellationToken ct)
    {
        var productos = await _repo.ObtenerPorCategoriaAsync(request.CategoriaId, ct);

        return productos.Select(p => new ProductoDto(p.Id, p.Nombre, p.Precio, p.Stock, p.CategoriaId));
    }
}
