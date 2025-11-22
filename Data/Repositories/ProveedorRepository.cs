// InventarioApp/Data/Repositories/ProveedorRepository.cs

using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace InventarioApp.Data.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar todas las operaciones de acceso a datos
    /// relacionadas con los proveedores. Permite crear, listar, actualizar,
    /// eliminar y validar asociaciones con productos.
    /// </summary>
    public class ProveedorRepository
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();

        /// <summary>
        /// Obtiene todos los proveedores registrados en la base de datos,
        /// ordenados alfabéticamente por nombre.
        /// </summary>
        /// <returns>Lista de proveedores.</returns>
        public List<Proveedor> ObtenerTodos()
        {
            return _context.Proveedores
                           .OrderBy(p => p.Nombre)
                           .ToList();
        }

        /// <summary>
        /// Crea un nuevo proveedor en la base de datos.
        /// </summary>
        /// <param name="nuevoProveedor">Entidad proveedor con los datos a registrar.</param>
        public void Crear(Proveedor nuevoProveedor)
        {
            _context.Proveedores.Add(nuevoProveedor);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza los datos de un proveedor existente.
        /// Se asume que la entidad ya contiene los valores actualizados.
        /// </summary>
        /// <param name="proveedorAActualizar">Proveedor con los nuevos datos.</param>
        public void Actualizar(Proveedor proveedorAActualizar)
        {
            _context.Proveedores.Update(proveedorAActualizar);
            _context.SaveChanges();
        }


        /// <summary>
        /// Verifica si un proveedor tiene productos asociados.
        /// Esto es útil para evitar eliminar proveedores que aún
        /// están en uso dentro del inventario.
        /// </summary>
        /// <param name="idProveedor">ID del proveedor que se desea evaluar.</param>
        /// <returns>
        /// true si tiene uno o más productos asociados;
        /// false en caso contrario.
        /// </returns>
        public bool TieneProductosAsociados(int idProveedor)
        {
            return _context.Productos.Any(p => p.IdProveedor == idProveedor);
        }

        /// <summary>
        /// Elimina un proveedor según su ID si este existe.
        /// Nota: No valida si tiene productos asociados; se espera
        /// que la lógica externa haga la verificación previa.
        /// </summary>
        /// <param name="idProveedor">ID del proveedor que se desea eliminar.</param>
        public void Eliminar(int idProveedor)
        {
            var proveedor = _context.Proveedores.Find(idProveedor);
            if (proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
                _context.SaveChanges();
            }
        }
    }
}
