using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Auditor : PersonaBase
    {
        [Required(ErrorMessage = "El numero de certificacion es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Numero de certificacion")]
        public string NumeroCertificacion { get; set; }

        [StringLength(100)]
        [Display(Name = "Tipo de auditoria")]
        public string TipoAuditoria { get; set; }

        [StringLength(150)]
        [Display(Name = "Entidad")]
        public string Entidad { get; set; }
    }
}
