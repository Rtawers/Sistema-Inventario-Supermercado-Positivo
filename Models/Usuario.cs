// ============================================================================================
//      Representa a los usuarios del sistema de inventario. Cada usuario posee un rol que
//      determina su nivel de acceso dentro de la aplicación, así como credenciales para
//      la autenticación. Esta clase se mapea directamente a la tabla "usuario" en la BD.
// ============================================================================================

namespace InventarioApp.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("usuario")] // Vincula la clase con la tabla 'usuario'
    public class Usuario
    {
        // ------------------------------------------------------------------------------------
        // Propiedad: IdUsuario
        // Tipo: int
        // Descripción:
        //      Identificador único del usuario dentro del sistema.
        //      Es la clave primaria de la tabla "usuario".
        // ------------------------------------------------------------------------------------
        [Key]
        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: Nombre
        // Tipo: string
        // Descripción:
        //      Nombre del usuario. Puede ser nombre completo o nombre de usuario.
        //      Se utiliza tanto para identificación como para mostrar información en la UI.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Rol
        // Tipo: string
        // Descripción:
        //      Define el nivel de acceso del usuario.
        //      Ejemplos: "Administrador", "Empleado", "Supervisor".
        //      Permite implementar autorizaciones basadas en rol.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(20)]
        [Column("rol")]
        public string Rol { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Password
        // Tipo: string
        // Descripción:
        //      Contraseña del usuario. En una implementación segura debe almacenarse un HASH
        //      y no la contraseña en texto plano.
        //      El campo permite hasta 100 caracteres para guardar hashes seguros.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(100)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;
    }
}
