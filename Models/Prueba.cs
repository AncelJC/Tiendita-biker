using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tiendita_biker.Models
{
    public class Prueba
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El número de comprobante es obligatorio")]
        [StringLength(50)]
        [Display(Name = "N° Comprobante")]
        public string NroComprobante { get; set; }

        [Required(ErrorMessage = "El código del producto es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Código")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "El artículo es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Artículo")]
        public string Articulo { get; set; }

        [StringLength(100)]
        [Display(Name = "Modelo")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio de compra es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0")]
        [Display(Name = "Precio Compra")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal PrecioCompra { get; set; }

        [Display(Name = "Total")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Total => Cantidad * PrecioCompra;

        [DataType(DataType.DateTime)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey("Codigo")]
        public virtual Producto Producto { get; set; }
    }
}