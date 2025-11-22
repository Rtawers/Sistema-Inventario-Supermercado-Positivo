// ============================================================================
//      Representa el estado actual de un producto dentro del sistema de
//      inventario. Esta entidad permite clasificar los productos según su
//      situación operativa, como "Activo", "Inactivo", "Por vencer",
//      "Vencido", entre otros.
//
//      La tabla asociada es "estado" y se emplean Data Annotations para
//      definir las restricciones, la longitud de los campos y la relación
//      con la base de datos.
// ============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioApp.Models
{
    // Indica que esta clase se mapeará a la tabla "estado" de la base de datos.
    [Table("estado")]
    public class Estado
    {
        // --------------------------------------------------------------------
        // Propiedad: IdEstado
        // Tipo: int
        // Descripción:
        //      Clave primaria de la entidad Estado. Identifica de forma única
        //      cada estado posible para los productos dentro del inventario.
        // --------------------------------------------------------------------
        [Key]
        [Column("idEstado")]
        public int IdEstado { get; set; }

        // --------------------------------------------------------------------
        // Propiedad: NombreEstado
        // Tipo: string (requerido)
        // Descripción:
        //      Nombre del estado que se asignará a los productos.
        //      Ejemplos: "Activo", "Inactivo", "Por Vencer", "Vencido".
        //      Tiene un límite de 50 caracteres y es obligatorio.
        // --------------------------------------------------------------------
        [Required]
        [StringLength(50)]
        [Column("nombreEstado")]
        public string NombreEstado { get; set; } = string.Empty;


        // --------------------------------------------------------------------
        // Propiedad: Productos
        // Tipo: ICollection<Producto>
        // Descripción:
        //      Relación uno-a-muchos con Producto. Un estado puede estar
        //      asociado a muchos productos, pero cada producto tiene un único
        //      estado asignado.
        //
        //      El uso de "virtual" permite carga diferida (lazy loading),
        //      mejorando el rendimiento cuando la lista no es necesaria.
        // --------------------------------------------------------------------
        public virtual ICollection<Producto>? Productos { get; set; }
    }
}
