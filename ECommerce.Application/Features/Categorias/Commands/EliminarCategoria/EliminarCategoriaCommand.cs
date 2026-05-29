using MediatR;

namespace ECommerce.Application.Features.Categorias.Commands.EliminarCategoria;

public record EliminarCategoriaCommand(Guid Id) : IRequest;
