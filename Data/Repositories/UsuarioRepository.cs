using InventarioApp.Data;
using InventarioApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace InventarioApp.Data.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar todas las operaciones de acceso a datos
    /// relacionadas con los usuarios del sistema.
    /// 
    /// Este repositorio permite:
    /// - Listar usuarios
    /// - Crear nuevos usuarios
    /// - Actualizar información de usuarios existentes
    /// - Eliminar usuarios por ID
    /// 
    /// Forma parte de la capa de datos, utilizando Entity Framework Core
    /// como ORM para interactuar con la base de datos.
    /// </summary>
    public class UsuarioRepository
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();

        /// <summary>
        /// Obtiene todos los usuarios registrados en el sistema.
        /// Los resultados se devuelven ordenados alfabéticamente por nombre.
        /// </summary>
        /// <returns>Lista de usuarios.</returns>
        public List<Usuario> ObtenerTodos()
        {
            return _context.Usuarios
                           .OrderBy(u => u.Nombre)
                           .ToList();
        }

        /// <summary>
        /// Crea un nuevo usuario en la base de datos.
        /// </summary>
        /// <param name="nuevoUsuario">Entidad Usuario con la información a registrar.</param>
        public void Crear(Usuario nuevoUsuario)
        {
            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza los datos de un usuario existente.
        /// Se asume que el objeto recibido contiene los valores ya modificados.
        /// </summary>
        /// <param name="usuarioAActualizar">Entidad Usuario con los datos actualizados.</param>
        public void Actualizar(Usuario usuarioAActualizar)
        {
            _context.Usuarios.Update(usuarioAActualizar);
            _context.SaveChanges();
        }

        /// <summary>
        /// Elimina un usuario de la base de datos según su ID.
        /// Si el usuario no existe, la operación simplemente no se realiza.
        /// </summary>
        /// <param name="idUsuario">ID del usuario que se desea eliminar.</param>
        public void Eliminar(int idUsuario)
        {
            var usuario = _context.Usuarios.Find(idUsuario);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
        }
    }
}
