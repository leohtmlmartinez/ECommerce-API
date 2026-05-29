using MediatR;

namespace ECommerce.Application.Features.Productos.Commands.EliminarProducto;

public record EliminarProductoCommand(Guid Id) : IRequest;
