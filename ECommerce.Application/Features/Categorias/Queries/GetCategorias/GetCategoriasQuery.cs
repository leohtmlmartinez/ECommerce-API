using MediatR;

namespace ECommerce.Application.Features.Categorias.Queries.GetCategorias;

public record GetCategoriasQuery : IRequest<IEnumerable<CategoriaDto>>;
