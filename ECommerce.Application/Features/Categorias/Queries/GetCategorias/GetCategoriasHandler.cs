using MediatR;
using ECommerce.Application.Contracts.Persistence;

namespace ECommerce.Application.Features.Categorias.Queries.GetCategorias;

public class GetCategoriasHandler : IRequestHandler<GetCategoriasQuery, IEnumerable<CategoriaDto>>
{
    private readonly ICategoriaRepositorio _repo;

    public GetCategoriasHandler(ICategoriaRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<CategoriaDto>> Handle(
        GetCategoriasQuery request, CancellationToken cancellationToken)
    {
        var categorias = await _repo.ObtenerTodasAsync(cancellationToken);

        return categorias.Select(c => new CategoriaDto(c.Id, c.Nombre, c.Descripcion));
    }
}
