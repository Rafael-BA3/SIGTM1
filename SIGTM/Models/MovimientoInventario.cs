using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGTM.Models
{
    public class MovimientoInventario
    {
        public int MovimientoInventarioID { get; set; }

        [Required]
        [Display(Name = "Producto")]
        public int ProductoID { get; set; }

        [Required]
        [Display(Name = "Empleado")]
        public int EmpleadoID { get; set; }

        [Required]
        [Display(Name = "Fecha del movimiento")]
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        [Display(Name = "Tipo de movimiento")]
        public string TipoMovimiento { get; set; } = string.Empty; // Entrada / Salida

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        [StringLength(300)]
        public string? Observacion { get; set; }

        [ForeignKey("ProductoID")]
        public Producto? Producto { get; set; }

        [ForeignKey("EmpleadoID")]
        public Empleado? Empleado { get; set; }
    }
}