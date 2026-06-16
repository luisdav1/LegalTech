using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Secretario : PersonaBase
    {
        [Required(ErrorMessage = "El numero de empleado es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Numero de empleado")]
        public string NumeroEmpleado { get; set; }

        [StringLength(100)]
        [Display(Name = "Departamento")]
        public string Departamento { get; set; }
    }
}
