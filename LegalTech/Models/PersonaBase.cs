using System;
using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    /// <summary>
    /// Campos comunes a todas las personas del sistema. Cada entidad
    /// (Abogado, Cliente, Juez, ...) hereda de esta clase y agrega sus
    /// campos propios. Las validaciones siguen formatos de Colombia.
    /// </summary>
    public abstract class PersonaBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(100, ErrorMessage = "Maximo 100 caracteres.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100, ErrorMessage = "Maximo 100 caracteres.")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La cedula es obligatoria.")]
        [StringLength(20)]
        [RegularExpression(@"^\d{6,10}$", ErrorMessage = "La cedula debe tener entre 6 y 10 digitos numericos.")]
        [Display(Name = "Cedula")]
        public string Identificacion { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(150)]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato valido.")]
        [Display(Name = "Correo electronico")]
        public string Email { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^3\d{9}$", ErrorMessage = "El celular debe tener 10 digitos y empezar por 3.")]
        [Display(Name = "Telefono")]
        public string Telefono { get; set; }

        [StringLength(200, ErrorMessage = "Maximo 200 caracteres.")]
        [Display(Name = "Direccion")]
        public string Direccion { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Display(Name = "Fecha de registro")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}")]
        public DateTime FechaRegistro { get; set; }
    }
}
