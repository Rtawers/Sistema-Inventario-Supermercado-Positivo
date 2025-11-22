using InventarioApp.Data;
using InventarioApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventarioApp.Data.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar las operaciones relacionadas con los
    /// movimientos de inventario (entradas, salidas, ajustes, etc.).
    /// </summary>
    /// <remarks>
    /// Esta clase utiliza Entity Framework Core para realizar consultas y operaciones
    /// sobre la tabla <c>MovimientosInventario</c>. Proporciona métodos para crear
    /// movimientos, obtener registros por rango de fechas, obtener los últimos movimientos
    /// realizados, y detectar productos próximos a vencer.
    /// </remarks>
    public class MovimientoRepository
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();

        /// <summary>
        /// Crea un nuevo movimiento de inventario y lo guarda en la base de datos.
        /// </summary>
        /// <param name="nuevoMovimiento">Instancia del movimiento a registrar.</param>
        /// <remarks>
        /// Este método ejecuta un <c>Add</c> seguido de un <c>SaveChanges</c> para
        /// persistir el nuevo movimiento. También registra la fecha de movimiento 
        /// asignada desde la entidad.
        /// </remarks>
        public void Crear(MovimientoInventario nuevoMovimiento)
        {
            _context.MovimientosInventario.Add(nuevoMovimiento);
            _context.SaveChanges();
        }

        /// <summary>
        /// Obtiene una cantidad definida de los movimientos más recientes,
        /// opcionalmente filtrados por usuario.
        /// </summary>
        /// <param name="cantidad">Número de movimientos a recuperar.</param>
        /// <param name="idUsuario">
        /// ID del usuario para filtrar resultados.  
        /// Si es <c>null</c>, no se aplica filtro.
        /// </param>
        /// <returns>Lista de movimientos recientes ordenados por fecha descendente.</returns>
        /// <remarks>
        /// Incluye la relación <see cref="Producto"/> para evitar carga diferida.
        /// </remarks>
        public List<MovimientoInventario> ObtenerUltimos(int cantidad, int? idUsuario)
        {
            var query = _context.MovimientosInventario
                                .Include(m => m.Producto)
                                .AsQueryable();

            if (idUsuario.HasValue)
                query = query.Where(m => m.IdUsuario == idUsuario.Value);

            return query.OrderByDescending(m => m.FechaMovimiento)
                        .Take(cantidad)
                        .ToList();
        }

        /// <summary>
        /// Busca movimientos dentro de un rango de fechas determinado,
        /// con opción de filtrar por usuario.
        /// </summary>
        /// <param name="fechaInicio">Fecha inicial del rango.</param>
        /// <param name="fechaFin">Fecha final del rango.</param>
        /// <param name="idUsuario">ID del usuario para filtrar resultados.</param>
        /// <returns>Lista de movimientos ordenados por fecha descendente.</returns>
        /// <remarks>
        /// - Ajusta la fecha de fin para incluir todo el día (23:59:59).  
        /// - Incluye entidades relacionadas <c>Producto</c> y <c>Usuario</c>.  
        /// </remarks>
        public List<MovimientoInventario> BuscarPorFechas(DateTime fechaInicio, DateTime fechaFin, int? idUsuario)
        {
            var fechaFinAjustada = fechaFin.Date.AddDays(1).AddTicks(-1);

            var query = _context.MovimientosInventario
                                .Include(m => m.Producto)
                                .Include(m => m.Usuario)
                                .Where(m => m.FechaMovimiento >= fechaInicio.Date &&
                                            m.FechaMovimiento <= fechaFinAjustada)
                                .AsQueryable();

            if (idUsuario.HasValue)
                query = query.Where(m => m.IdUsuario == idUsuario.Value);

            return query.OrderByDescending(m => m.FechaMovimiento).ToList();
        }

        /// <summary>
        /// Obtiene una lista de entradas cuya fecha de vencimiento es antes o igual
        /// a una fecha límite especificada, permitiendo filtrar por usuario.
        /// </summary>
        /// <param name="fechaLimite">Fecha límite de vencimiento.</param>
        /// <param name="idUsuario">ID del usuario para filtrar resultados.</param>
        /// <returns>
        /// Lista de movimientos de entrada próximos a vencer, ordenados por fecha de vencimiento.
        /// </returns>
        /// <remarks>
        /// - Filtra únicamente movimientos cuyo <c>Tipo</c> comience con "Entrada".  
        /// - Solo toma movimientos con fecha de vencimiento válida.  
        /// - Incluye la entidad <c>Producto</c>.  
        /// </remarks>
        public List<MovimientoInventario> ObtenerEntradasProximasAVencer(DateTime fechaLimite, int? idUsuario)
        {
            var query = _context.MovimientosInventario
                                .Include(m => m.Producto)
                                .Where(m => m.Tipo.StartsWith("Entrada") &&
                                            m.FechaVencimiento.HasValue &&
                                            m.FechaVencimiento.Value.Date <= fechaLimite.Date)
                                .AsQueryable();

            if (idUsuario.HasValue)
                query = query.Where(m => m.IdUsuario == idUsuario.Value);

            return query.OrderBy(m => m.FechaVencimiento).ToList();
        }
    }
}
