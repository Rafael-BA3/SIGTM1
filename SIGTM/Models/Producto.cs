using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGTM.Models
{
    public class Producto
    {
        public int ProductoID { get; set; }

        [Required]
        [StringLength(50)]
        public string CodigoBarra { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Descuento { get; set; }

        public int CategoriaID { get; set; }
        public Categoria? Categoria { get; set; }

        public int ProveedorID { get; set; }
        public Proveedor? Proveedor { get; set; }
    }
}