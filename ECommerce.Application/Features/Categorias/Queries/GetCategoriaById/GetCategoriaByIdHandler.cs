using MediatR;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Persistence;
using ECommerce.Application.Features.Categorias.Queries.GetCategorias;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categorias.Queries.GetCategoriaById;

public class GetCategoriaByIdHandler : IRequestHandler<GetCategoriaByIdQuery, CategoriaDto>
{
    private readonly ICategoriaRepositorio _repo;

    public GetCategoriaByIdHandler(ICategoriaRepositorio repo) => _repo = repo;

    public async Task<CategoriaDto> Handle(
        GetCategoriaByIdQuery request, CancellationToken cancellationToken)
    {
        var categoria = await _repo.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Categoria), request.Id);

        return new CategoriaDto(categoria.Id, categoria.Nombre, categoria.Descripcion);
    }
}
