using System.ComponentModel.DataAnnotations;

namespace entity_library;

public class Categoria
{
    private long id;
    private string nombre = "";

    public long Id
    {
        get { return id; }
        set { id = value; }
    }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
    [StringLength(50)]
    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }
}
