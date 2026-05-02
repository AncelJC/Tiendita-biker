using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class Salida
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El número de comprobante es obligatorio")]
        [StringLength(50)]
        public string NroComprobante { get; set; }

        [Required]
        public int ProductoId { get; set; }

        [ForeignKey("ProductoId")]
        public Producto? Producto { get; set; }
        public string? Codigo { get; set; }
        public string? Articulo { get; set; }
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        [NotMapped]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Total => Cantidad * PrecioVenta;

        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El estado de entrega es obligatorio")]
        public EstadoEntrega Estado { get; set; } = Models.EstadoEntrega.Pendiente;

        public int? VentaId { get; set; }

        [ForeignKey("VentaId")]
        public Venta? Venta { get; set; }
    }

    public enum EstadoEntrega
    {
        [Display(Name = "Pendiente")]
        Pendiente,

        [Display(Name = "En Camino")]
        EnCamino,

        [Display(Name = "Entregado")]
        Entregado,

        [Display(Name = "Cancelado")]
        Cancelado
    }
}