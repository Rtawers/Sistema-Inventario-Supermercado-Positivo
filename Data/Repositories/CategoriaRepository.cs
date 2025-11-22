using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace InventarioApp.Data.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar las operaciones CRUD relacionadas
    /// con las categorías dentro del sistema de inventario.
    /// </summary>
    /// <remarks>
    /// Esta clase utiliza Entity Framework Core para interactuar con la base de datos.
    /// Incluye métodos para obtener, crear y actualizar categorías.
    /// Además, carga los productos asociados a cada categoría de forma explícita
    /// para evitar problemas de carga diferida.
    /// </remarks>
    public class CategoriaRepository
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();

        /// <summary>
        /// Obtiene todas las categorías registradas en el sistema,
        /// incluyendo sus productos asociados.
        /// </summary>
        /// <returns>
        /// Retorna una lista de categorías ordenadas alfabéticamente
        /// y con la colección de productos cargada mediante <c>Include()</c>.
        /// </returns>
        /// <remarks>
        /// Esta consulta realiza:
        /// - Carga explícita de productos relacionados mediante <c>.Include(c => c.Productos)</c>.  
        /// - Ordenamiento alfabético por el nombre de la categoría.  
        /// 
        /// El uso de Include evita múltiples llamadas a la base de datos (problema N+1).
        /// </remarks>
        public List<Categoria> ObtenerTodas()
        {
            return _context.Categorias
                           .Include(c => c.Productos)
                           .OrderBy(c => c.Nombre)
                           .ToList();
        }

        /// <summary>
        /// Registra una nueva categoría en la base de datos.
        /// </summary>
        /// <param name="nuevaCategoria">Objeto de tipo <see cref="Categoria"/> que se desea almacenar.</param>
        /// <remarks>
        /// Este método realiza un <c>Add</c> seguido de un <c>SaveChanges</c> para
        /// persistir la categoría en la base de datos.
        /// </remarks>
        public void Crear(Categoria nuevaCategoria)
        {
            _context.Categorias.Add(nuevaCategoria);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza la información de una categoría existente.
        /// </summary>
        /// <param name="categoria">Categoría con los datos modificados.</param>
        /// <remarks>
        /// Utiliza <c>Update</c> para reemplazar los valores y <c>SaveChanges</c>
        /// para persistirlos en la base de datos.
        /// </remarks>
        public void Actualizar(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            _context.SaveChanges();
        }
    }
}
