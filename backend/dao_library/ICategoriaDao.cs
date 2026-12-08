using entity_library;

namespace dao_library;

public interface ICategoriaDao
{
    List<Categoria> ObtenerTodas();
    Categoria? ObtenerPorId(long id);
}
