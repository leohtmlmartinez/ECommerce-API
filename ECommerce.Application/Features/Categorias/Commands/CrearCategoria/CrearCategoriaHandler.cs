using MediatR;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categorias.Commands.CrearCategoria;

public class CrearCategoriaHandler : IRequestHandler<CrearCategoriaCommand, CrearCategoriaResponse>
{
    private readonly ICategoriaRepositorio _repo;

    public CrearCategoriaHandler(ICategoriaRepositorio repo) => _repo = repo;

    public async Task<CrearCategoriaResponse> Handle(
        CrearCategoriaCommand cmd, CancellationToken cancellationToken)
    {
        var categoria = Categoria.Crear(cmd.Nombre, cmd.Descripcion);

        await _repo.AgregarAsync(categoria, cancellationToken);

        return new CrearCategoriaResponse(categoria.Id, categoria.Nombre, categoria.Descripcion);
    }
}
