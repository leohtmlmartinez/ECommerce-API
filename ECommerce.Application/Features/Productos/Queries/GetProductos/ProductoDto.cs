namespace ECommerce.Application.Features.Productos.Queries.GetProductos;

public record ProductoDto(
    Guid Id,
    string Nombre,
    decimal Precio,
    int Stock,
    Guid CategoriaId);
