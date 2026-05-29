namespace ECommerce.Application.Features.Categorias.Commands.CrearCategoria;

public record CrearCategoriaResponse(
    Guid Id,
    string Nombre,
    string Descripcion);
