using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGTM.Models
{
    public class OrdenCompra
    {
        public int OrdenCompraID { get; set; }

        [Required]
        [Display(Name = "Proveedor")]
        public int ProveedorID { get; set; }

        [Required]
        [Display(Name = "Fecha de la orden")]
        public DateTime FechaOrden { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(300)]
        public string? Observaciones { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; } = 0;

        public Proveedor? Proveedor { get; set; }

        public ICollection<DetalleOrden>? DetallesOrden { get; set; }
    }
}