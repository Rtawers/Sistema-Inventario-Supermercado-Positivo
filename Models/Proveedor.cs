// ============================================================================================
//      Representa la entidad proveedor dentro del sistema de inventario. Cada proveedor
//      es responsable del suministro de uno o varios productos y contiene información
//      básica como identificación tributaria (NIT), datos de contacto, estado y nombre.
//
//      Esta clase se mapea directamente a la tabla "proveedor" en la base de datos.
// ============================================================================================

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioApp.Models
{
    [Table("proveedor")] // Mapea la clase a la tabla 'proveedor'
    public class Proveedor
    {
        // ------------------------------------------------------------------------------------
        // Propiedad: IdProveedor
        // Tipo: int
        // Descripción:
        //      Identificador único del proveedor dentro de la base de datos.
        //      Es la clave primaria de la tabla.
        // ------------------------------------------------------------------------------------
        [Key]
        [Column("idProveedor")]
        public int IdProveedor { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: Nombre
        // Tipo: string
        // Descripción:
        //      Nombre legal o comercial del proveedor.
        //      Es obligatorio y tiene un máximo de 100 caracteres.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Nit
        // Tipo: string
        // Descripción:
        //      Número de Identificación Tributaria (NIT) del proveedor.
        //      Identifica de forma única al proveedor en términos fiscales.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(20)]
        [Column("nit")]
        public string Nit { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Gmail
        // Tipo: string
        // Descripción:
        //      Correo de contacto del proveedor.
        //      Se usa para comunicaciones y reportes.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("gmail")]
        public string Gmail { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Telefono
        // Tipo: string
        // Descripción:
        //      Número telefónico del proveedor.
        //      Útil para contactar en caso de pedidos o consultas.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(20)]
        [Column("telefono")]
        public string Telefono { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Estado
        // Tipo: string
        // Descripción:
        //      Indica si el proveedor está "Activo" o "Inactivo".
        //      Se utiliza para filtrar proveedores disponibles para compras.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(10)]
        [Column("estado")]
        public string Estado { get; set; } = "Activo";

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Productos
        // Tipo: ICollection<Producto>
        // Descripción:
        //      Lista de productos asociados a este proveedor.
        //      Permite identificar fácilmente qué artículos suministra cada proveedor.
        // ------------------------------------------------------------------------------------
        public virtual ICollection<Producto>? Productos { get; set; }
    }
}
