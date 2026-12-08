using entity_library;
using Microsoft.EntityFrameworkCore;

namespace dao_library;

public class ProductoDao : IProductoDao
{
    private readonly AppDbContext _context;

    public ProductoDao(AppDbContext context)
    {
        _context = context;
    }

    public List<Producto> ObtenerTodos()
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .OrderBy(p => p.Nombre)
            .ToList();
    }

    // Consulta LINQ: solo productos activos
    public List<Producto> ObtenerActivos()
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToList();
    }

    public Producto? ObtenerPorId(long id)
    {
        return _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefault(p => p.Id == id);
    }

    public Producto? ObtenerPorNombre(string nombre)
    {
        return _context.Productos.FirstOrDefault(p => p.Nombre.ToLower() == nombre.ToLower());
    }

    public Producto Crear(Producto producto)
    {
        producto.Id = 0;
        producto.Categoria = null;
        _context.Productos.Add(producto);
        _context.SaveChanges();
        return producto;
    }

    public Producto? Actualizar(long id, Producto producto)
    {
        Producto? existente = _context.Productos.FirstOrDefault(p => p.Id == id);
        if (existente == null)
        {
            return null;
        }

        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Stock = producto.Stock;
        existente.CategoriaId = producto.CategoriaId;
        existente.Activo = producto.Activo;

        _context.SaveChanges();
        return existente;
    }

    public bool Eliminar(long id)
    {
        Producto? existente = _context.Productos.FirstOrDefault(p => p.Id == id);
        if (existente == null)
        {
            return false;
        }

        _context.Productos.Remove(existente);
        _context.SaveChanges();
        return true;
    }
}
