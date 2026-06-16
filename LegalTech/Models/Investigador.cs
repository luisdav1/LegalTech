using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Investigador : PersonaBase
    {
        [Required(ErrorMessage = "El numero de licencia es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Numero de licencia")]
        public string NumeroLicencia { get; set; }

        [StringLength(100)]
        [Display(Name = "Area de especializacion")]
        public string AreaEspecializacion { get; set; }

        [StringLength(150)]
        [Display(Name = "Organismo")]
        public string Organismo { get; set; }
    }
}
