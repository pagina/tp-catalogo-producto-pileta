using dao_library;
using entity_library;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly ILogger<ProductosController> _logger;
    private readonly IProductoDao _productoDao;
    private readonly ICategoriaDao _categoriaDao;

    public ProductosController(ILogger<ProductosController> logger, IProductoDao productoDao, ICategoriaDao categoriaDao)
    {
        _logger = logger;
        _productoDao = productoDao;
        _categoriaDao = categoriaDao;
    }

    // GET api/productos            -> todos
    // GET api/productos?soloActivos=true -> solo los activos (consulta LINQ en el DAO)
    [HttpGet]
    public IActionResult GetProductos([FromQuery] bool soloActivos = false)
    {
        List<Producto> productos = soloActivos ? _productoDao.ObtenerActivos() : _productoDao.ObtenerTodos();
        return Ok(productos);
    }

    // GET api/productos/5
    [HttpGet("{id}")]
    public IActionResult GetProducto(long id)
    {
        Producto? producto = _productoDao.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound();
        }
        return Ok(producto);
    }

    // POST api/productos
    // Si el body no cumple las Data Annotations, [ApiController] responde 400 solo.
    [HttpPost]
    public IActionResult CreateProducto([FromBody] Producto producto)
    {
        // Reglas de negocio: no se pueden resolver con Data Annotations porque necesitan consultar la BD
        if (_categoriaDao.ObtenerPorId(producto.CategoriaId) == null)
        {
            return BadRequest("La categoría indicada no existe");
        }
        if (_productoDao.ObtenerPorNombre(producto.Nombre) != null)
        {
            return BadRequest("Ya existe un producto con ese nombre");
        }

        Producto creado = _productoDao.Crear(producto);
        return Created($"/api/productos/{creado.Id}", creado);
    }

    // PUT api/productos/5
    [HttpPut("{id}")]
    public IActionResult UpdateProducto(long id, [FromBody] Producto producto)
    {
        if (_productoDao.ObtenerPorId(id) == null)
        {
            return NotFound();
        }
        if (_categoriaDao.ObtenerPorId(producto.CategoriaId) == null)
        {
            return BadRequest("La categoría indicada no existe");
        }

        Producto? mismoNombre = _productoDao.ObtenerPorNombre(producto.Nombre);
        if (mismoNombre != null && mismoNombre.Id != id)
        {
            return BadRequest("Ya existe otro producto con ese nombre");
        }

        Producto? actualizado = _productoDao.Actualizar(id, producto);
        return Ok(actualizado);
    }

    // DELETE api/productos/5
    [HttpDelete("{id}")]
    public IActionResult DeleteProducto(long id)
    {
        bool eliminado = _productoDao.Eliminar(id);
        if (!eliminado)
        {
            return NotFound();
        }
        return Ok();
    }
}
