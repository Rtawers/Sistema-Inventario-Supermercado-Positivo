// InventarioApp/Controller/POSIntegrationService.cs
using InventarioApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace InventarioApp.Controller
{
    /// <summary>
    /// Servicio encargado de integrar las ventas registradas en el sistema POS
    /// con el módulo de inventario del sistema.
    /// </summary>
    /// <remarks>
    /// Este servicio toma todas las ventas nuevas del POS, descuenta la cantidad en el inventario
    /// y marca dichas ventas como procesadas para evitar duplicidades.
    /// </remarks>
    public class POSIntegrationService
    {
        private readonly InventarioDbContext _context = new InventarioDbContext();
        private readonly InventarioService _inventarioService = new InventarioService();

        /// <summary>
        /// Sincroniza las ventas realizadas en el sistema POS con el inventario interno.
        /// </summary>
        /// <returns>
        /// Retorna la cantidad total de ventas procesadas exitosamente.
        /// </returns>
        /// <remarks>
        /// 
        /// **Proceso:**
        /// 1. Obtiene todas las ventas del POS donde <c>procesado_inventario = FALSE</c>.  
        /// 2. Por cada venta:
        ///    - Registra una salida de inventario con el motivo "Venta POS".
        ///    - Actualiza la venta en la base de datos remota para marcarla como procesada.
        /// 3. Maneja errores individuales para evitar que una falla bloquee el procesamiento de las demás ventas.
        /// 
        /// Este método debe ejecutarse periódicamente (por ejemplo, con un cron job o un Timer).
        /// </remarks>
        public int SincronizarVentasPOS()
        {
            int ventasProcesadas = 0;

            // 1. Buscar todas las ventas del POS que no han sido procesadas.
            var ventasNuevas = _context.Database.SqlQuery<VentaPOS>(
                $"SELECT * FROM ventas_pos WHERE procesado_inventario = FALSE"
            ).ToList();

            foreach (var venta in ventasNuevas)
            {
                try
                {
                    // 2. Registrar la salida de inventario en el sistema interno.
                    _inventarioService.RegistrarSalida(venta.IdProducto, venta.Cantidad, "Venta POS");

                    // 3. Marcar la venta como procesada en el sistema POS.
                    _context.Database.ExecuteSql(
                        $"UPDATE ventas_pos SET procesado_inventario = TRUE WHERE idVenta = {venta.IdVenta}"
                    );

                    ventasProcesadas++;
                }
                catch (Exception ex)
                {
                    // Registrar el error para análisis posterior.
                    Console.WriteLine($"Error al procesar venta ID {venta.IdVenta}: {ex.Message}");
                }
            }

            return ventasProcesadas;
        }
    }

    /// <summary>
    /// Modelo auxiliar usado para mapear registros de ventas provenientes del sistema POS.
    /// </summary>
    /// <remarks>
    /// Esta clase representa la estructura de la tabla <c>ventas_pos</c>.
    /// Se utiliza únicamente como DTO para consultas SQL directas.
    /// </remarks>
    public class VentaPOS
    {
        /// <summary>
        /// Identificador único de la venta realizada en el POS.
        /// </summary>
        public int IdVenta { get; set; }

        /// <summary>
        /// Identificador del producto vendido.
        /// </summary>
        public int IdProducto { get; set; }

        /// <summary>
        /// Cantidad de unidades vendidas registrada en el POS.
        /// </summary>
        public int Cantidad { get; set; }
    }
}
