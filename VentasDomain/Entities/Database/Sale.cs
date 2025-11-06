using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VentasDomain.Entities.Database
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        [Column("ID_Venta")]
        public int IdVenta { get; set; }

        [Column("ID_Factura")]
        public int IdFactura { get; set; }

        [Column("ID_Producto")]
        public int IdProducto { get; set; }

        [Column("Cantidad")]
        public int Cantidad { get; set; }

        [Column("Precio_Unitario")]
        [Precision(18, 2)]
        public decimal PrecioUnitario { get; set; }

        [Column("Descuento_Linea")]
        [Precision(18, 2)]
        public decimal DescuentoLinea { get; set; }

        [Column("Total_Linea")]
        [Precision(18, 2)]
        public decimal TotalLinea { get; set; }

        [Column("Fecha_Venta")]
        public DateTime FechaVenta { get; set; }

        [Column("ID_Fuente")]
        public int IdFuente { get; set; }
    }
}