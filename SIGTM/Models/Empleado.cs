using System.ComponentModel.DataAnnotations;

namespace SIGTM.Models
{
    public class Empleado
    {
        public int EmpleadoID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El puesto es obligatorio.")]
        [StringLength(50, ErrorMessage = "El puesto no puede exceder 50 caracteres.")]
        [Display(Name = "Puesto")]
        public string Puesto { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "El numero de cuenta no puede exceder 30 caracteres.")]
        [Display(Name = "Numero de cuenta")]
        public string? NumeroCuenta { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de ingreso")]
        public DateTime FechaIngreso { get; set; }
    }
}
