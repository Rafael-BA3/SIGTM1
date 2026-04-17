using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGTM.Models
{
    public class Reclamo
    {
        public int ReclamoID { get; set; }

        [Required]
        [Display(Name = "Empleado")]
        public int EmpleadoID { get; set; }

        [Required]
        [Display(Name = "Fecha del reclamo")]
        public DateTime FechaReclamo { get; set; } = DateTime.Now;

        [Required]
        [StringLength(150)]
        public string Motivo { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Observacion { get; set; }

        [StringLength(200)]
        [Display(Name = "Ruta del adjunto")]
        public string? RutaAdjunto { get; set; }

        public Empleado? Empleado { get; set; }
    }
}