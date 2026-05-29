using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categorias.Commands.EliminarCategoria;

public class EliminarCategoriaHandler : IRequestHandler<EliminarCategoriaCommand>
{
    private readonly ICategoriaRepositorio _repo;

    public EliminarCategoriaHandler(ICategoriaRepositorio repo) => _repo = repo;

    public async Task Handle(EliminarCategoriaCommand cmd, CancellationToken cancellationToken)
    {
        var categoria = await _repo.ObtenerPorIdAsync(cmd.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Categoria), cmd.Id);

        await _repo.EliminarAsync(categoria.Id, cancellationToken);
    }
}
