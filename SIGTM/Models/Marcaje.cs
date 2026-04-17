using System.ComponentModel.DataAnnotations;

namespace SIGTM.Models
{
    public class Marcaje
    {
        public int MarcajeID { get; set; }

        [Required]
        [Display(Name = "Empleado")]
        public int EmpleadoID { get; set; }

        [Required]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaHora { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        [Display(Name = "Tipo de marcaje")]
        public string TipoMarcaje { get; set; } = string.Empty; // Entrada / Salida

        [StringLength(300)]
        public string? Observacion { get; set; }

        public Empleado? Empleado { get; set; }
    }
}