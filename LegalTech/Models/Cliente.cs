using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Cliente : PersonaBase
    {
        [Required(ErrorMessage = "El tipo de cliente es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Tipo de cliente")]
        public string TipoCliente { get; set; }

        [StringLength(150)]
        [Display(Name = "Razon social")]
        public string RazonSocial { get; set; }

        [StringLength(100)]
        [Display(Name = "Ocupacion")]
        public string Ocupacion { get; set; }
    }
}
