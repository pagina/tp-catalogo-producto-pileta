using entity_library;

namespace dao_library;

public class CategoriaDao : ICategoriaDao
{
    private readonly AppDbContext _context;

    public CategoriaDao(AppDbContext context)
    {
        _context = context;
    }

    public List<Categoria> ObtenerTodas()
    {
        return _context.Categorias.OrderBy(c => c.Nombre).ToList();
    }

    public Categoria? ObtenerPorId(long id)
    {
        return _context.Categorias.FirstOrDefault(c => c.Id == id);
    }
}
