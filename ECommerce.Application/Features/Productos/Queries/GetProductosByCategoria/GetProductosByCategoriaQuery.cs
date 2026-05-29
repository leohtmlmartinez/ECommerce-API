using MediatR;
using ECommerce.Application.Features.Productos.Queries.GetProductos;

namespace ECommerce.Application.Features.Productos.Queries.GetProductosByCategoria;

public record GetProductosByCategoriaQuery(Guid CategoriaId) : IRequest<IEnumerable<ProductoDto>>;
