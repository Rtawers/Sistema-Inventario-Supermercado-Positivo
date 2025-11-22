// ============================================================================================
//      Representa un producto dentro del sistema de inventario. Contiene toda la información
//      relevante para su identificación, clasificación, estado, proveedor, precios y relación
//      con movimientos de inventario.
//
//      Esta clase está asociada directamente a la tabla "producto" en la base de datos.
// ============================================================================================

namespace InventarioApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("producto")] // Mapea la clase a la tabla 'producto'
    public class Producto
    {
        // ------------------------------------------------------------------------------------
        // Propiedad: IdProducto
        // Tipo: int
        // Descripción:
        //      Identificador único del producto dentro de la base de datos.
        //      Es la clave primaria.
        // ------------------------------------------------------------------------------------
        [Key]
        [Column("idProducto")]
        public int IdProducto { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: Sku
        // Tipo: string
        // Descripción:
        //      Código único del producto dentro del inventario.
        //      Se usa para búsquedas rápidas y control interno.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(50)]
        [Column("sku")]
        public string Sku { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Nombre
        // Tipo: string
        // Descripción:
        //      Nombre comercial del producto. Es obligatorio y tiene máximo 100 caracteres.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Descripcion
        // Tipo: string?
        // Descripción:
        //      Descripción detallada del producto. Es opcional.
        //      Sirve para mostrar información adicional al usuario.
        // ------------------------------------------------------------------------------------
        [StringLength(255)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: PrecioVenta
        // Tipo: decimal(10,2)
        // Descripción:
        //      Precio unitario de venta del producto. 
        //      Se usa para cálculos de salida y reportes.
        // ------------------------------------------------------------------------------------
        [Column("precioVenta", TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: ImagePath
        // Tipo: string?
        // Descripción:
        //      Ruta donde se almacena la imagen del producto.
        //      Puede ser una URL o una ruta local en el servidor.
        // ------------------------------------------------------------------------------------
        [StringLength(500)]
        [Column("imagePath")]
        public string? ImagePath { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: IdCategoria
        // Tipo: int
        // Descripción:
        //      Relación con la categoría a la que pertenece el producto.
        // ------------------------------------------------------------------------------------
        [Column("idCategoria")]
        public int IdCategoria { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: StockMinimo
        // Tipo: int
        // Descripción:
        //      Cantidad mínima que debe existir en inventario antes de activar alertas.
        //      Por defecto es 0.
        // ------------------------------------------------------------------------------------
        [Column("stockMinimo")]
        public int StockMinimo { get; set; } = 0;


        // =====================================================================================
        // === CLAVES FORÁNEAS Y RELACIONES ====================================================
        // =====================================================================================

        // ------------------------------------------------------------------------------------
        // IdProveedor → Proveedor
        // El producto tiene un proveedor asignado.
        // ------------------------------------------------------------------------------------
        [Column("idProveedor")]
        public int IdProveedor { get; set; }

        // ------------------------------------------------------------------------------------
        // IdEstado → Estado
        // Indica el estado actual del producto (Activo, Inactivo, Por vencer, etc.)
        // ------------------------------------------------------------------------------------
        [Column("idEstado")]
        public int IdEstado { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Categoria
        // Descripción:
        //      Representa la categoría a la que pertenece este producto.
        // ------------------------------------------------------------------------------------
        [ForeignKey("IdCategoria")]
        public virtual Categoria? Categoria { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Proveedor
        // Descripción:
        //      Proveedor oficial que suministra el producto.
        // ------------------------------------------------------------------------------------
        [ForeignKey("IdProveedor")]
        public virtual Proveedor? Proveedor { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Estado
        // Descripción:
        //      Estado actual del producto en el inventario.
        // ------------------------------------------------------------------------------------
        [ForeignKey("IdEstado")]
        public virtual Estado? Estado { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Movimientos
        // Tipo: ICollection<MovimientoInventario>
        // Descripción:
        //      Lista de movimientos (entradas, salidas, ajustes) relacionados con este producto.
        //      Útil para reportes, historial e información detallada.
        // ------------------------------------------------------------------------------------
        public virtual ICollection<MovimientoInventario>? Movimientos { get; set; }
    }
}
