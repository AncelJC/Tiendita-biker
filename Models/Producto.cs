using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "El artículo es obligatorio")]
        public string Articulo { get; set; }

        public string? Modelo { get; set; }

        [Required(ErrorMessage = "El precio de compra es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }

        [Required(ErrorMessage = "El precio de venta es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        public int Stock { get; set; } = 0;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser 'Activo' o 'Inactivo'")]
        public string EstadoProducto { get; set; } = "Activo";
        public List<Entrada> Entradas { get; set; } = new List<Entrada>();
        public List<Salida> Salidas { get; set; } = new List<Salida>();
        public List<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();
    }

    public enum EstadoProducto
    {
        Activo = 0,
        Inactivo = 1
    }
}