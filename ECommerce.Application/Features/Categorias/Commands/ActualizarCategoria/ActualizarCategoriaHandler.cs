using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categorias.Commands.ActualizarCategoria;

public class ActualizarCategoriaHandler : IRequestHandler<ActualizarCategoriaCommand>
{
    private readonly ICategoriaRepositorio _repo;

    public ActualizarCategoriaHandler(ICategoriaRepositorio repo) => _repo = repo;

    public async Task Handle(ActualizarCategoriaCommand cmd, CancellationToken ct)
    {
        var categoria = await _repo.ObtenerPorIdAsync(cmd.Id, ct)
            ?? throw new NotFoundException(nameof(Categoria), cmd.Id);

        // La regla de negocio vive en la entidad
        categoria.Actualizar(cmd.Nombre, cmd.Descripcion);

        await _repo.ActualizarAsync(categoria, ct);
    }
}
