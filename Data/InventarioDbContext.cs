// InventarioApp/Data/InventarioDbContext.cs

using Microsoft.EntityFrameworkCore;
using InventarioApp.Models;

/// <summary>
/// Clase principal de acceso a datos que representa el contexto de Entity Framework.
/// 
/// Esta clase define:
/// - Las tablas de la base de datos mediante DbSet
/// - La cadena de conexión hacia MySQL
/// - Las relaciones entre las entidades del modelo
/// 
/// Toda interacción con la base de datos pasa por este contexto.
/// </summary>
public class InventarioDbContext : DbContext
{
    // ============================================================
    //                    DEFINICIÓN DE TABLAS
    // ============================================================

    /// <summary>
    /// Tabla de productos del inventario.
    /// </summary>
    public DbSet<Producto> Productos { get; set; }

    /// <summary>
    /// Tabla que almacena todos los movimientos de entrada y salida del inventario.
    /// </summary>
    public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

    /// <summary>
    /// Tabla de usuarios registrados del sistema.
    /// </summary>
    public DbSet<Usuario> Usuarios { get; set; }

    /// <summary>
    /// Tabla de proveedores asociados a los productos.
    /// </summary>
    public DbSet<Proveedor> Proveedores { get; set; }

    /// <summary>
    /// Tabla de estados (Activo, Inactivo, etc.) que puede tener un producto.
    /// </summary>
    public DbSet<Estado> Estados { get; set; }

    /// <summary>
    /// Tabla de categorías de productos.
    /// Cada categoría puede tener múltiples productos asociados.
    /// </summary>
    public DbSet<Categoria> Categorias { get; set; }


    // ============================================================
    //                    CONFIGURACIÓN DEL CONTEXTO
    // ============================================================

    /// <summary>
    /// Configura la cadena de conexión usada por EF Core.
    /// En este caso, se conecta a una base de datos MySQL.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost;Database=db_inventario;User=dev_invent;Password=neicy1971;";
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }


    // ============================================================
    //                    CONFIGURACIÓN DE RELACIONES
    // ============================================================

    /// <summary>
    /// Se definen explícitamente las relaciones entre las entidades del modelo.
    /// Esto permite a EF Core entender cómo se conectan las tablas entre sí.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ------------------------------------------------------------
        // PRODUCTO -> PROVEEDOR (Muchos a Uno)
        // Un producto tiene un proveedor.
        // Un proveedor puede tener muchos productos.
        // ------------------------------------------------------------
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Proveedor)
            .WithMany()  // Asumiendo que Proveedor no tiene lista Productos
            .HasForeignKey(p => p.IdProveedor);

        // ------------------------------------------------------------
        // PRODUCTO -> ESTADO (Muchos a Uno)
        // Un producto pertenece a un estado (Activo, Inactivo, etc.)
        // ------------------------------------------------------------
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Estado)
            .WithMany()
            .HasForeignKey(p => p.IdEstado);

        // ------------------------------------------------------------
        // MOVIMIENTO -> PRODUCTO (Muchos a Uno)
        // Un producto tiene muchos movimientos.
        // ------------------------------------------------------------
        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(m => m.Producto)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(m => m.IdProducto);

        // ------------------------------------------------------------
        // PRODUCTO -> CATEGORÍA (Muchos a Uno)
        // Una categoría tiene varios productos.
        // ------------------------------------------------------------
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.IdCategoria);
    }
}
