using MediatR;

namespace ECommerce.Application.Features.Productos.Commands.CrearProducto;

public record CrearProductoCommand(
    string Nombre,
    decimal Precio,
    int Stock,
    Guid CategoriaId) : IRequest<CrearProductoResponse>;
