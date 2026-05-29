using MediatR;

namespace ECommerce.Application.Features.Categorias.Commands.CrearCategoria;

public record CrearCategoriaCommand(
    string Nombre,
    string Descripcion) : IRequest<CrearCategoriaResponse>;
