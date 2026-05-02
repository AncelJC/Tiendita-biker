using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class DetalleVenta
    {
        public int Id { get; set; }

        [Required]
        public int VentaId { get; set; }

        [Required]
        public int ProductoId { get; set; }

        public string? Codigo { get; set; }
        public string? Articulo { get; set; }
        public string? Modelo { get; set; }

        [Required]
        [Range(1, 100000)]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        [NotMapped]
        public decimal Subtotal => Cantidad * PrecioVenta;
        public Venta? Venta { get; set; }
        public Producto? Producto { get; set; }
    }
}