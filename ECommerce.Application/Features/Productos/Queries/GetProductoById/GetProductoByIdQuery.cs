using MediatR;
using ECommerce.Application.Features.Productos.Queries.GetProductos;

namespace ECommerce.Application.Features.Productos.Queries.GetProductoById;

public record GetProductoByIdQuery(Guid Id) : IRequest<ProductoDto>;
