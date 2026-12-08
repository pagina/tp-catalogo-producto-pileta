using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace entity_library;

public class Producto
{
    private long id;
    private string nombre = "";
    private decimal precio;
    private int stock;
    private long categoriaId;
    private bool activo = true;
    private Categoria? categoria;

    public long Id
    {
        get { return id; }
        set { id = value; }
    }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    [Range(0.01, 1000000, ErrorMessage = "El precio debe estar entre 0.01 y 1000000")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio
    {
        get { return precio; }
        set { precio = value; }
    }

    [Range(0, 10000, ErrorMessage = "El stock debe estar entre 0 y 10000")]
    public int Stock
    {
        get { return stock; }
        set { stock = value; }
    }

    // Clave foránea hacia Categoria
    public long CategoriaId
    {
        get { return categoriaId; }
        set { categoriaId = value; }
    }

    public bool Activo
    {
        get { return activo; }
        set { activo = value; }
    }

    // Propiedad de navegación (nullable para que no sea exigida en el POST/PUT)
    public Categoria? Categoria
    {
        get { return categoria; }
        set { categoria = value; }
    }
}
