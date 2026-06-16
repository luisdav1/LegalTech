using System;
using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Admin : PersonaBase
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Entre 4 y 50 caracteres.")]
        [Display(Name = "Nombre de usuario")]
        public string NombreUsuario { get; set; }

        /// <summary>Contrasena en texto plano, solo para el formulario. No se almacena.</summary>
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contrasena debe tener al menos 8 caracteres.")]
        [Display(Name = "Contrasena")]
        public string Contrasena { get; set; }

        /// <summary>Hash PBKDF2 almacenado en la base de datos.</summary>
        public string ContrasenaHash { get; set; }

        [Display(Name = "Ultimo acceso")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime? UltimoAcceso { get; set; }
    }
}
