using InventarioApp.Data;
using InventarioApp.Models;
using System.Linq;

namespace InventarioApp.Controller
{
    /// <summary>
    /// Servicio estático encargado de gestionar la autenticación del usuario
    /// dentro del sistema de inventario.
    /// </summary>
    /// <remarks>
    /// Mantiene en memoria el usuario actualmente autenticado y expone
    /// métodos para iniciar y cerrar sesión.
    /// </remarks>
    public static class AuthService
    {
        /// <summary>
        /// Obtiene el usuario actualmente autenticado en el sistema.
        /// </summary>
        /// <remarks>
        /// Será <c>null</c> cuando no hay un usuario logueado.
        /// </remarks>
        public static Usuario? UsuarioLogueado { get; private set; }

        /// <summary>
        /// Intenta autenticar un usuario mediante su nombre de usuario
        /// y contraseña.
        /// </summary>
        /// <param name="nombreUsuario">Nombre de usuario ingresado.</param>
        /// <param name="password">Contraseña correspondiente al usuario.</param>
        /// <returns>
        /// <c>true</c> si las credenciales son correctas; de lo contrario, <c>false</c>.
        /// </returns>
        /// <remarks>
        /// - La comparación del nombre de usuario no distingue mayúsculas.  
        /// - La contraseña se compara directamente (texto plano).
        /// </remarks>
        public static bool Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            using (var context = new InventarioDbContext())
            {
                var usuario = context.Usuarios
                                     .FirstOrDefault(u => u.Nombre.ToLower() == nombreUsuario.ToLower().Trim());

                if (usuario != null && usuario.Password == password)
                {
                    UsuarioLogueado = usuario;
                    return true;
                }
            }

            UsuarioLogueado = null;
            return false;
        }

        /// <summary>
        /// Cierra la sesión del usuario actualmente autenticado.
        /// </summary>
        /// <remarks>
        /// Después de llamar este método, <see cref="UsuarioLogueado"/> 
        /// será <c>null</c>.
        /// </remarks>
        public static void Logout()
        {
            UsuarioLogueado = null;
        }
    }
}
