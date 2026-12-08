using dao_library;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaDao _categoriaDao;

    public CategoriasController(ICategoriaDao categoriaDao)
    {
        _categoriaDao = categoriaDao;
    }

    // GET api/categorias  -> alimenta el <select> del formulario de Angular
    [HttpGet]
    public IActionResult GetCategorias()
    {
        return Ok(_categoriaDao.ObtenerTodas());
    }
}
