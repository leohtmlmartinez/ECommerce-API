namespace ECommerce.Application.Features.Categorias.Queries.GetCategorias;

public record CategoriaDto(
    Guid Id,
    string Nombre,
    string Descripcion);
