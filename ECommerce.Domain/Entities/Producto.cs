using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities;

public class Producto
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }
    public Guid CategoriaId { get; private set; }

    private Producto() { }

    public static Producto Crear(string nombre, decimal precio, int stock, Guid categoriaId)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto no puede estar vacío.");
        if (precio <= 0)
            throw new DomainException("El precio debe ser mayor a cero.");
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");
        if (categoriaId == Guid.Empty)
            throw new DomainException("La categoría es requerida.");

        return new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = nombre.Trim(),
            Precio = precio,
            Stock = stock,
            CategoriaId = categoriaId
        };
    }

    public void Actualizar(string nombre, decimal precio, int stock, Guid categoriaId)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del producto no puede estar vacío.");
        if (precio <= 0)
            throw new DomainException("El precio debe ser mayor a cero.");
        if (stock < 0)
            throw new DomainException("El stock no puede ser negativo.");
        if (categoriaId == Guid.Empty)
            throw new DomainException("La categoría es requerida.");

        Nombre = nombre.Trim();
        Precio = precio;
        Stock = stock;
        CategoriaId = categoriaId;
    }
}
