using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Abogado : PersonaBase
    {
        [Required(ErrorMessage = "El numero de colegiado es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Numero de colegiado")]
        public string NumeroColegiado { get; set; }

        [StringLength(100)]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; }

        [Range(0, 70, ErrorMessage = "Los anios de experiencia deben estar entre 0 y 70.")]
        [Display(Name = "Anios de experiencia")]
        public int? AniosExperiencia { get; set; }
    }
}
