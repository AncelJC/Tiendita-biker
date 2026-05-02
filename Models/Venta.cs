using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class Venta
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El número de comprobante es obligatorio")]
        public string NroComprobante { get; set; }

        public string? Cliente { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        public string EstadoVenta { get; set; } = "PENDIENTE";

        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
    public enum EstadoVenta
    {
        [Display(Name = "Pendiente")]
        Pendiente = 0,
        [Display(Name = "Completada")]
        Completada = 1,
        [Display(Name = "Cancelada")]
        Cancelada = 2
    }
}