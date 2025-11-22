// ============================================================================
//      Representa una categoría dentro del sistema de inventario. Cada categoría
//      permite agrupar productos según su tipo o clasificación, facilitando la
//      organización y las consultas dentro de la aplicación.
//
//      Esta entidad está mapeada directamente a la tabla "categoria" en la base
//      de datos y utiliza anotaciones de Data Annotations para definir
//      restricciones, longitudes y claves primarias.
// ============================================================================

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioApp.Models
{
    // Indica que esta clase corresponde a la tabla "categoria" en la BD.
    [Table("categoria")]
    public class Categoria
    {
        // --------------------------------------------------------------------
        // Propiedad: IdCategoria
        // Tipo: int
        // Descripción:
        //      Llave primaria de la tabla. Identifica de manera única cada
        //      categoría dentro del inventario.
        // --------------------------------------------------------------------
        [Key]
        [Column("idCategoria")]
        public int IdCategoria { get; set; }

        // --------------------------------------------------------------------
        // Propiedad: Nombre
        // Tipo: string (requerido)
        // Descripción:
        //      Nombre de la categoría (ej. "Lácteos", "Aseo", "Tecnología").
        //      Tiene un límite de 100 caracteres y es un campo obligatorio.
        // --------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;


        // --------------------------------------------------------------------
        // Propiedad: Productos
        // Tipo: ICollection<Producto>
        // Descripción:
        //      Relación uno-a-muchos con la entidad Producto.
        //      Una categoría puede tener múltiples productos asociados, pero
        //      un producto pertenece a una sola categoría.
        //      El uso de "virtual" permite carga diferida (lazy loading).
        // --------------------------------------------------------------------
        public virtual ICollection<Producto>? Productos { get; set; }
    }
}
