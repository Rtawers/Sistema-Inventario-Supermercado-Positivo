// ============================================================================================
//      Representa cada movimiento realizado sobre un producto dentro del inventario.
//      Un movimiento puede ser una entrada, salida, ajuste o entrada inicial. 
//
//      Esta entidad permite llevar un historial completo de:
//          - Cantidades ingresadas o retiradas.
//          - Precio de compra.
//          - Usuario que realizó la acción.
//          - Fecha del movimiento.
//          - Valor total del movimiento (calculado).
//
//      Está mapeada a la tabla "movimiento_inventario" en la base de datos.
// ============================================================================================

namespace InventarioApp.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("movimiento_inventario")]
    public class MovimientoInventario
    {
        // ------------------------------------------------------------------------------------
        // Propiedad: IdMovimiento
        // Tipo: int
        // Descripción:
        //      Identificador único del movimiento. Es la clave primaria en la tabla.
        // ------------------------------------------------------------------------------------
        [Key]
        [Column("idMovimiento")]
        public int IdMovimiento { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: FechaMovimiento
        // Tipo: DateTime
        // Descripción:
        //      Fecha y hora exacta en la que se registró el movimiento. Es obligatoria.
        // ------------------------------------------------------------------------------------
        [Required]
        [Column("fechaMovimiento")]
        public DateTime FechaMovimiento { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: Tipo
        // Tipo: string
        // Descripción:
        //      Indica el tipo de movimiento realizado.
        //      Ejemplos:
        //          - "Entrada Inicial"
        //          - "Entrada"
        //          - "Salida"
        //          - "Ajuste"
        //
        //      Se limita a 50 caracteres y es un campo obligatorio.
        // ------------------------------------------------------------------------------------
        [Required]
        [StringLength(50)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        // ------------------------------------------------------------------------------------
        // Propiedad: Cantidad
        // Tipo: int
        // Descripción:
        //      Cantidad de unidades ingresadas o retiradas del inventario. Obligatoria.
        // ------------------------------------------------------------------------------------
        [Required]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: PrecioCompraUnitario
        // Tipo: decimal(10,2)
        // Descripción:
        //      Precio unitario de compra del producto cuando se registra una entrada.
        //      Es obligatorio porque las entradas deben reflejar costo.
        //
        //      Para las salidas, este campo puede no usarse directamente, pero se mantiene
        //      como referencia de control contable.
        // ------------------------------------------------------------------------------------
        [Required]
        [Column("precioCompraUnitario", TypeName = "decimal(10,2)")]
        public decimal PrecioCompraUnitario { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad: FechaVencimiento
        // Tipo: DateTime?
        // Descripción:
        //      Fecha de expiración del lote ingresado. Puede ser nula si el producto
        //      no maneja fecha de vencimiento.
        // ------------------------------------------------------------------------------------
        [Column("fechaVencimiento")]
        public DateTime? FechaVencimiento { get; set; }

        // ------------------------------------------------------------------------------------
        // Clave foránea: IdProducto
        // Descripción:
        //      Identificador del producto asociado al movimiento.
        // ------------------------------------------------------------------------------------
        [Column("idProducto")]
        public int IdProducto { get; set; }

        // ------------------------------------------------------------------------------------
        // Clave foránea: IdUsuario
        // Descripción:
        //      Identificador del usuario que realizó el movimiento.
        // ------------------------------------------------------------------------------------
        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Producto
        // Descripción:
        //      Referencia al producto sobre el cual se realizó el movimiento.
        // ------------------------------------------------------------------------------------
        [ForeignKey("IdProducto")]
        public virtual Producto? Producto { get; set; }

        // ------------------------------------------------------------------------------------
        // Propiedad de navegación: Usuario
        // Descripción:
        //      Usuario responsable del movimiento registrado.
        // ------------------------------------------------------------------------------------
        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }


        // =====================================================================================
        // === PROPIEDADES CALCULADAS (NO SE GUARDAN EN LA BASE DE DATOS) ======================
        // =====================================================================================

        // ------------------------------------------------------------------------------------
        // Propiedad calculada: ValorUnitario
        // Tipo: decimal
        // Descripción:
        //      Determina el valor unitario del movimiento.
        //      - En entradas → usa PrecioCompraUnitario.
        //      - En salidas → usa el PrecioVenta del producto.
        //
        //      No se almacena en base de datos.
        // ------------------------------------------------------------------------------------
        [NotMapped]
        public decimal ValorUnitario
        {
            get
            {
                if (Tipo.StartsWith("Entrada"))
                {
                    return PrecioCompraUnitario;
                }

                // Si es salida, usa el precio de venta del producto asociado.
                return Producto?.PrecioVenta ?? 0;
            }
        }

        // ------------------------------------------------------------------------------------
        // Propiedad calculada: ValorTotalMovimiento
        // Tipo: decimal
        // Descripción:
        //      Representa el resultado de multiplicar la cantidad por el valor unitario.
        //
        //      Este valor es útil para reportes, análisis contable y valoraciones.
        // ------------------------------------------------------------------------------------
        [NotMapped]
        public decimal ValorTotalMovimiento
        {
            get
            {
                return Cantidad * ValorUnitario;
            }
        }
    }
}
