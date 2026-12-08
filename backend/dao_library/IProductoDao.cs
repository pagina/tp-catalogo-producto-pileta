using entity_library;

namespace dao_library;

public interface IProductoDao
{
    List<Producto> ObtenerTodos();
    List<Producto> ObtenerActivos();
    Producto? ObtenerPorId(long id);
    Producto? ObtenerPorNombre(string nombre);
    Producto Crear(Producto producto);
    Producto? Actualizar(long id, Producto producto);
    bool Eliminar(long id);
}
