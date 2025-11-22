using InventarioApp.Data;
using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventarioApp.Data.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar todas las operaciones de persistencia
    /// relacionadas con la entidad <see cref="Producto"/>.
    /// </summary>
    /// <remarks>
    /// Esta clase utiliza Entity Framework Core para realizar consultas y manipular
    /// datos en la tabla de productos.  
    /// Incluye carga explícita de entidades relacionadas como proveedor, categoría,
    /// estado y movimientos de inventario.
    /// </remarks>
    public class ProductoRepository
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();

        /// <summary>
        /// Obtiene la lista completa de productos registrados en el sistema,
        /// incluyendo sus relaciones principales.
        /// </summary>
        /// <returns>
        /// Una lista de productos con proveedor, estado, categoría y movimientos cargados.
        /// </returns>
        public List<Producto> ObtenerTodos()
        {
            return _context.Productos
                           .Include(p => p.Proveedor)
                           .Include(p => p.Estado)
                           .Include(p => p.Categoria)
                           .Include(p => p.Movimientos)
                           .ToList();
        }

        /// <summary>
        /// Guarda un nuevo producto en la base de datos.
        /// </summary>
        /// <param name="nuevoProducto">Entidad del producto a registrar.</param>
        /// <returns>
        /// El producto guardado, incluyendo su nuevo identificador (<c>IdProducto</c>).
        /// </returns>
        /// <remarks>
        /// Este método agrega el producto al contexto y ejecuta <c>SaveChanges()</c>.
        /// </remarks>
        public Producto Guardar(Producto nuevoProducto)
        {
            _context.Productos.Add(nuevoProducto);
            _context.SaveChanges();
            return nuevoProducto;
        }

        /// <summary>
        /// Actualiza la información de un producto existente.
        /// </summary>
        /// <param name="productoConNuevosDatos">Objeto con los datos actualizados.</param>
        /// <exception cref="Exception">
        /// Se lanza si el producto no existe en la base de datos.
        /// </exception>
        /// <remarks>
        /// Solo actualiza los campos modificables.  
        /// No reemplaza la entidad completa para evitar problemas de tracking.
        /// </remarks>
        public void Actualizar(Producto productoConNuevosDatos)
        {
            var productoOriginal = _context.Productos.Find(productoConNuevosDatos.IdProducto);

            if (productoOriginal != null)
            {
                productoOriginal.Nombre = productoConNuevosDatos.Nombre;
                productoOriginal.Sku = productoConNuevosDatos.Sku;
                productoOriginal.Descripcion = productoConNuevosDatos.Descripcion;
                productoOriginal.PrecioVenta = productoConNuevosDatos.PrecioVenta;
                productoOriginal.StockMinimo = productoConNuevosDatos.StockMinimo;
                productoOriginal.ImagePath = productoConNuevosDatos.ImagePath;
                productoOriginal.IdProveedor = productoConNuevosDatos.IdProveedor;
                productoOriginal.IdCategoria = productoConNuevosDatos.IdCategoria;
                productoOriginal.IdEstado = productoConNuevosDatos.IdEstado;

                _context.SaveChanges();
            }
            else
            {
                throw new Exception("No se encontró el producto que se intentaba actualizar.");
            }
        }

        /// <summary>
        /// Elimina un producto de la base de datos mediante su identificador.
        /// </summary>
        /// <param name="idProducto">ID del producto a eliminar.</param>
        /// <remarks>
        /// Si el producto no existe, el método simplemente no realiza acción.
        /// </remarks>
        public void Eliminar(int idProducto)
        {
            var productoAEliminar = _context.Productos.Find(idProducto);
            if (productoAEliminar != null)
            {
                _context.Productos.Remove(productoAEliminar);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Obtiene un producto por su ID, incluyendo sus relaciones principales.
        /// </summary>
        /// <param name="idProducto">ID del producto a consultar.</param>
        /// <returns>
        /// El producto encontrado o <c>null</c> si no existe.
        /// </returns>
        public Producto? ObtenerPorId(int idProducto)
        {
            return _context.Productos
                .Include(p => p.Proveedor)
                .Include(p => p.Categoria)
                .Include(p => p.Estado)
                .FirstOrDefault(p => p.IdProducto == idProducto);
        }

        /// <summary>
        /// Busca productos mediante texto, categoría y/o proveedor.
        /// </summary>
        /// <param name="textoBusqueda">Texto a buscar en nombre o SKU.</param>
        /// <param name="idCategoria">ID de categoría para filtrar.</param>
        /// <param name="idProveedor">ID de proveedor para filtrar.</param>
        /// <returns>Lista de productos que cumplen con los criterios de búsqueda.</returns>
        /// <remarks>
        /// - La búsqueda por texto es insensible a mayúsculas.  
        /// - Incluye las relaciones principales del producto.  
        /// - Permite filtrar por múltiples criterios simultáneamente.
        /// </remarks>
        public List<Producto> Buscar(string? textoBusqueda, int? idCategoria, int? idProveedor)
        {
            var query = _context.Productos
                                .Include(p => p.Proveedor)
                                .Include(p => p.Estado)
                                .Include(p => p.Categoria)
                                .Include(p => p.Movimientos)
                                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                string texto = textoBusqueda.ToLower().Trim();
                query = query.Where(p =>
                    p.Nombre.ToLower().Contains(texto) ||
                    p.Sku.ToLower().Contains(texto));
            }

            if (idCategoria.HasValue && idCategoria > 0)
                query = query.Where(p => p.IdCategoria == idCategoria);

            if (idProveedor.HasValue && idProveedor > 0)
                query = query.Where(p => p.IdProveedor == idProveedor);

            return query.ToList();
        }
    }
}
