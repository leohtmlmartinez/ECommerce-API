using MediatR;
using ECommerce.Application.Features.Categorias.Queries.GetCategorias;

namespace ECommerce.Application.Features.Categorias.Queries.GetCategoriaById;

public record GetCategoriaByIdQuery(Guid Id) : IRequest<CategoriaDto>;
