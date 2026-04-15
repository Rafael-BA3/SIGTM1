using System.ComponentModel.DataAnnotations;

namespace SIGTM.Models
{
    public class Proveedor
    {
        public int ProveedorID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Contacto { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }
    }
}