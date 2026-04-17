using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGTM.Models
{
    public class DetalleOrden
    {
        public int DetalleOrdenID { get; set; }

        [Required]
        [Display(Name = "Orden de compra")]
        public int OrdenCompraID { get; set; }

        [Required]
        [Display(Name = "Producto")]
        public int ProductoID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Costo unitario")]
        public decimal CostoUnitario { get; set; }

        public OrdenCompra? OrdenCompra { get; set; }
        public Producto? Producto { get; set; }
    }
}