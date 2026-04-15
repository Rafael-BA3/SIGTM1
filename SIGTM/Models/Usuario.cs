using System.ComponentModel.DataAnnotations;

namespace SIGTM.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "El usuario debe tener entre 4 y 50 caracteres.")]
        [Display(Name = "Usuario")]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contrasena es obligatoria.")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "La contrasena debe tener entre 6 y 255 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contrasena")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol es obligatorio.")]
        [StringLength(20, ErrorMessage = "El rol no puede exceder 20 caracteres.")]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = string.Empty;
    }
}
