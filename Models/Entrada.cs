using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class Entrada
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El número de comprobante es obligatorio")]
        public string NumeroComprobante { get; set; }

        [Required]
        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }

        public string? Codigo { get; set; }
        public string? Articulo { get; set; }
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, 100000)]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }

        [NotMapped]
        public decimal Total => Cantidad * PrecioCompra;

        public string? Estado { get; set; } = "Registrado";
    }
}