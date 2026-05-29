using MediatR;

namespace ECommerce.Application.Features.Categorias.Commands.ActualizarCategoria;

public record ActualizarCategoriaCommand(
    Guid Id,
    string Nombre,
    string Descripcion) : IRequest;
