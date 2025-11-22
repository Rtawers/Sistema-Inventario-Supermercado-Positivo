using InventarioApp.Data;
using InventarioApp.Data.Repositories;
using InventarioApp.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Controller
{
    /// <summary>
    /// Servicio principal encargado de gestionar toda la lógica de negocio
    /// relacionada con productos, movimientos de inventario, proveedores,
    /// categorías y usuarios.
    /// </summary>
    /// <remarks>
    /// Esta clase actúa como puente entre la capa de presentación (UI) y 
    /// la capa de datos (repositorios), aplicando reglas de negocio y 
    /// validaciones necesarias antes de ejecutar operaciones CRUD.
    /// </remarks>
    public class InventarioService
    {
        private readonly ProductoRepository _productoRepo = new ProductoRepository();
        private readonly MovimientoRepository _movimientoRepo = new MovimientoRepository();
        private readonly ProveedorRepository _proveedorRepo = new ProveedorRepository();
        private readonly CategoriaRepository _categoriaRepo = new CategoriaRepository();
        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();

        /// <summary>
        /// Obtiene el ID del usuario con rol Auxiliar para filtrar resultados.
        /// </summary>
        /// <returns>
        /// ID del usuario logueado si es Auxiliar; de lo contrario, <c>null</c>.
        /// </returns>
        private int? ObtenerIdFiltroUsuario()
        {
            if (AuthService.UsuarioLogueado?.Rol == "Auxiliar")
                return AuthService.UsuarioLogueado.IdUsuario;

            return null;
        }

        /// <summary>
        /// Calcula el stock actual de un producto basado en sus entradas y salidas.
        /// </summary>
        /// <param name="idProducto">ID del producto a evaluar.</param>
        /// <returns>Cantidad disponible en inventario.</returns>
        public int CalcularStockActual(int idProducto)
        {
            using (var context = new InventarioDbContext())
            {
                var entradas = context.MovimientosInventario
                    .Where(m => m.IdProducto == idProducto && m.Tipo.StartsWith("Entrada"))
                    .Sum(m => (int?)m.Cantidad) ?? 0;

                var salidas = context.MovimientosInventario
                    .Where(m => m.IdProducto == idProducto && m.Tipo.StartsWith("Salida"))
                    .Sum(m => (int?)m.Cantidad) ?? 0;

                return entradas - salidas;
            }
        }

        /// <summary>
        /// Obtiene todos los productos registrados.
        /// </summary>
        public List<Producto> ObtenerTodosLosProductos() => _productoRepo.ObtenerTodos();

        /// <summary>
        /// Busca y obtiene un producto por su ID.
        /// </summary>
        public Producto? ObtenerProductoPorId(int idProducto) => _productoRepo.ObtenerPorId(idProducto);

        /// <summary>
        /// Realiza una búsqueda filtrada de productos.
        /// </summary>
        /// <param name="texto">Texto de búsqueda.</param>
        /// <param name="idCat">ID de categoría.</param>
        /// <param name="idProv">ID de proveedor.</param>
        public List<Producto> BuscarProductos(string? texto, int? idCat, int? idProv)
            => _productoRepo.Buscar(texto, idCat, idProv);

        /// <summary>
        /// Obtiene todos los productos cuyo stock está igual o por debajo del mínimo.
        /// </summary>
        public List<Producto> ObtenerProductosBajoStock()
        {
            var todos = _productoRepo.ObtenerTodos();
            var alerta = new List<Producto>();

            foreach (var producto in todos)
            {
                int stock = CalcularStockActual(producto.IdProducto);
                if (stock <= producto.StockMinimo)
                    alerta.Add(producto);
            }

            return alerta;
        }

        /// <summary>
        /// Registra un nuevo producto junto con su entrada inicial en inventario.
        /// </summary>
        public void RegistrarNuevoProductoConStockInicial(Producto nuevoProducto, MovimientoInventario entradaInicial)
        {
            if (string.IsNullOrWhiteSpace(nuevoProducto.Nombre))
                throw new Exception("El producto debe tener un nombre.");

            var productoGuardado = _productoRepo.Guardar(nuevoProducto);

            entradaInicial.IdProducto = productoGuardado.IdProducto;
            entradaInicial.Tipo = "Entrada Inicial";
            entradaInicial.IdUsuario = AuthService.UsuarioLogueado?.IdUsuario ?? 1;

            _movimientoRepo.Crear(entradaInicial);
        }

        /// <summary>
        /// Actualiza la información de un producto existente.
        /// </summary>
        public void ActualizarProducto(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new Exception("El nombre del producto no puede estar vacío.");

            _productoRepo.Actualizar(producto);
        }

        /// <summary>
        /// Elimina un producto validando que no tenga stock disponible.
        /// </summary>
        public void EliminarProducto(int idProducto)
        {
            if (CalcularStockActual(idProducto) > 0)
                throw new InvalidOperationException("No se puede eliminar el producto porque todavía tiene stock.");

            _productoRepo.Eliminar(idProducto);
        }

        /// <summary>
        /// Realiza un ajuste de inventario comparando conteo físico con el stock del sistema.
        /// </summary>
        public void AjustarStock(int idProducto, int conteoFisico)
        {
            if (conteoFisico < 0) throw new Exception("El conteo físico no puede ser negativo.");

            int stockActual = CalcularStockActual(idProducto);
            int diferencia = conteoFisico - stockActual;

            if (diferencia == 0) return;

            var movimiento = new MovimientoInventario
            {
                IdProducto = idProducto,
                Cantidad = Math.Abs(diferencia),
                Tipo = (diferencia > 0) ? "Entrada (Ajuste)" : "Salida (Ajuste)",
                FechaMovimiento = DateTime.Now,
                PrecioCompraUnitario = 0,
                IdUsuario = AuthService.UsuarioLogueado?.IdUsuario ?? 1
            };

            _movimientoRepo.Crear(movimiento);
        }

        /// <summary>
        /// Registra una entrada de producto al inventario.
        /// </summary>
        public void RegistrarEntrada(int idProducto, int cantidad, DateTime? fechaVencimiento, decimal precioCompra)
        {
            if (cantidad <= 0) throw new Exception("La cantidad debe ser mayor a cero.");

            var entrada = new MovimientoInventario
            {
                IdProducto = idProducto,
                Cantidad = cantidad,
                Tipo = "Entrada",
                FechaMovimiento = DateTime.Now,
                FechaVencimiento = fechaVencimiento,
                PrecioCompraUnitario = precioCompra,
                IdUsuario = AuthService.UsuarioLogueado?.IdUsuario ?? 1
            };

            _movimientoRepo.Crear(entrada);
        }

        /// <summary>
        /// Registra una salida de inventario por un motivo especificado.
        /// </summary>
        public void RegistrarSalida(int idProducto, int cantidadASacar, string motivo)
        {
            if (cantidadASacar <= 0) throw new Exception("La cantidad debe ser mayor a cero.");
            if (string.IsNullOrWhiteSpace(motivo)) throw new Exception("Debe especificar un motivo.");

            int stock = CalcularStockActual(idProducto);

            if (cantidadASacar > stock)
                throw new Exception($"No se puede registrar la salida. Solo hay {stock} unidades.");

            var salida = new MovimientoInventario
            {
                IdProducto = idProducto,
                Cantidad = cantidadASacar,
                Tipo = $"Salida ({motivo})",
                FechaMovimiento = DateTime.Now,
                PrecioCompraUnitario = 0,
                IdUsuario = AuthService.UsuarioLogueado?.IdUsuario ?? 1
            };

            _movimientoRepo.Crear(salida);
        }

        /// <summary>
        /// Obtiene movimientos de inventario dentro de un rango de fechas.
        /// </summary>
        public List<MovimientoInventario> ObtenerMovimientosPorFechas(DateTime inicio, DateTime fin)
            => _movimientoRepo.BuscarPorFechas(inicio, fin, ObtenerIdFiltroUsuario());

        /// <summary>
        /// Obtiene los últimos movimientos registrados.
        /// </summary>
        public List<MovimientoInventario> ObtenerUltimosMovimientos(int cantidad = 5)
            => _movimientoRepo.ObtenerUltimos(cantidad, ObtenerIdFiltroUsuario());

        /// <summary>
        /// Obtiene productos cuya fecha de vencimiento está próxima.
        /// </summary>
        public List<MovimientoInventario> ObtenerProductosProximosAVencer(int diasDeAnticipacion = 30)
        {
            DateTime limite = DateTime.Now.AddDays(diasDeAnticipacion);
            return _movimientoRepo.ObtenerEntradasProximasAVencer(limite, ObtenerIdFiltroUsuario());
        }

        /// <summary>
        /// Obtiene todos los proveedores registrados.
        /// </summary>
        public List<Proveedor> ObtenerTodosLosProveedores() => _proveedorRepo.ObtenerTodos();

        /// <summary>
        /// Obtiene los proveedores cuyo estado es "Activo".
        /// </summary>
        public List<Proveedor> ObtenerProveedoresActivos()
            => _proveedorRepo.ObtenerTodos().Where(p => p.Estado == "Activo").ToList();

        /// <summary>
        /// Guarda (crea o actualiza) un proveedor.
        /// </summary>
        public void GuardarProveedor(Proveedor proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new Exception("El proveedor debe tener un nombre.");

            if (proveedor.IdProveedor == 0)
                _proveedorRepo.Crear(proveedor);
            else
                _proveedorRepo.Actualizar(proveedor);
        }

        /// <summary>
        /// Elimina un proveedor validando que no tenga productos asociados.
        /// </summary>
        public void EliminarProveedor(int idProveedor)
        {
            if (_proveedorRepo.TieneProductosAsociados(idProveedor))
                throw new InvalidOperationException(
                    "No se puede eliminar el proveedor porque tiene productos asociados."
                );

            _proveedorRepo.Eliminar(idProveedor);
        }

        /// <summary>
        /// Obtiene todas las categorías registradas.
        /// </summary>
        public List<Categoria> ObtenerTodasLasCategorias() => _categoriaRepo.ObtenerTodas();

        /// <summary>
        /// Guarda (crea o actualiza) una categoría.
        /// </summary>
        public void GuardarCategoria(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new Exception("El nombre de la categoría no puede estar vacío.");

            if (categoria.IdCategoria == 0)
                _categoriaRepo.Crear(categoria);
            else
                _categoriaRepo.Actualizar(categoria);
        }

        /// <summary>
        /// Obtiene todos los usuarios del sistema.
        /// </summary>
        public List<Usuario> ObtenerTodosLosUsuarios() => _usuarioRepo.ObtenerTodos();

        /// <summary>
        /// Guarda (crea o actualiza) un usuario.
        /// </summary>
        public void GuardarUsuario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new Exception("El nombre de usuario no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(usuario.Rol))
                throw new Exception("Se debe asignar un rol.");

            if (usuario.IdUsuario == 0)
                _usuarioRepo.Crear(usuario);
            else
                _usuarioRepo.Actualizar(usuario);
        }

        /// <summary>
        /// Elimina un usuario del sistema.
        /// </summary>
        public void EliminarUsuario(int idUsuario)
        {
            if (idUsuario == 1)
                throw new Exception("No se puede eliminar el usuario administrador principal.");

            _usuarioRepo.Eliminar(idUsuario);
        }

        /// <summary>
        /// Calcula el stock total general del inventario.
        /// </summary>
        public int CalcularStockTotalGeneral()
        {
            using (var context = new InventarioDbContext())
            {
                var entradas = context.MovimientosInventario
                    .Where(m => m.Tipo.StartsWith("Entrada"))
                    .Sum(m => (int?)m.Cantidad) ?? 0;

                var salidas = context.MovimientosInventario
                    .Where(m => m.Tipo.StartsWith("Salida"))
                    .Sum(m => (int?)m.Cantidad) ?? 0;

                return entradas - salidas;
            }
        }

        /// <summary>
        /// Calcula el valor monetario total del inventario.
        /// </summary>
        public decimal CalcularValorTotalInventario()
        {
            decimal total = 0;
            var productos = _productoRepo.ObtenerTodos();

            foreach (var prod in productos)
            {
                int stock = CalcularStockActual(prod.IdProducto);
                total += stock * prod.PrecioVenta;
            }

            return total;
        }

        /// <summary>
        /// Obtiene un resumen de stock total agrupado por categoría.
        /// </summary>
        /// <returns>
        /// Diccionario donde la clave es el nombre de la categoría y el valor 
        /// es el stock total sumado.
        /// </returns>
        public Dictionary<string, int> ObtenerStockAgrupadoPorCategoria()
        {
            var resultado = new Dictionary<string, int>();
            var categorias = _categoriaRepo.ObtenerTodas();

            foreach (var cat in categorias)
            {
                int total = 0;

                if (cat.Productos != null)
                {
                    foreach (var prod in cat.Productos)
                        total += CalcularStockActual(prod.IdProducto);
                }

                resultado[cat.Nombre] = total;
            }

            return resultado;
        }
    }
}
