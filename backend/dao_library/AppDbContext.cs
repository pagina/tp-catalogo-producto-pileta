using entity_library;
using Microsoft.EntityFrameworkCore;

namespace dao_library;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación: un Producto pertenece a una Categoria
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Categoria)
            .WithMany()
            .HasForeignKey(p => p.CategoriaId);

        // Datos iniciales: categorías de productos de pileta
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Alguicidas" },
            new Categoria { Id = 2, Nombre = "Clarificadores" },
            new Categoria { Id = 3, Nombre = "Reguladores de pH" },
            new Categoria { Id = 4, Nombre = "Cloro" }
        );

        // Datos iniciales: productos
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Alguicida de choque 1 L", Precio = 8500m, Stock = 25, CategoriaId = 1, Activo = true },
            new Producto { Id = 2, Nombre = "Alguicida mantenimiento 5 L", Precio = 21000m, Stock = 10, CategoriaId = 1, Activo = true },
            new Producto { Id = 3, Nombre = "Clarificador líquido 1 L", Precio = 7200m, Stock = 30, CategoriaId = 2, Activo = true },
            new Producto { Id = 4, Nombre = "pH Más 1 kg", Precio = 6400m, Stock = 40, CategoriaId = 3, Activo = true },
            new Producto { Id = 5, Nombre = "pH Menos 1 kg", Precio = 6100m, Stock = 35, CategoriaId = 3, Activo = true },
            new Producto { Id = 6, Nombre = "Cloro granulado 5 kg", Precio = 38000m, Stock = 12, CategoriaId = 4, Activo = true },
            new Producto { Id = 7, Nombre = "Pastillas de cloro 200 g (x10)", Precio = 45000m, Stock = 0, CategoriaId = 4, Activo = false }
        );
    }
}
