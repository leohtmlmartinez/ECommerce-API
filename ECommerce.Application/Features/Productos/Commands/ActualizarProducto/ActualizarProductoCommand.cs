using MediatR;

namespace ECommerce.Application.Features.Productos.Commands.ActualizarProducto;

public record ActualizarProductoCommand(
    Guid Id,
    string Nombre,
    decimal Precio,
    int Stock,
    Guid CategoriaId) : IRequest;
