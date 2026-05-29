using MediatR;

namespace ECommerce.Application.Features.Productos.Queries.GetProductos;

public record GetProductosQuery : IRequest<IEnumerable<ProductoDto>>;
