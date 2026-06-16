using System.ComponentModel.DataAnnotations;

namespace LegalTech.Models
{
    public class Juez : PersonaBase
    {
        [Required(ErrorMessage = "La matricula judicial es obligatoria.")]
        [StringLength(20)]
        [Display(Name = "Matricula judicial")]
        public string MatriculaJudicial { get; set; }

        [StringLength(150)]
        [Display(Name = "Juzgado")]
        public string Juzgado { get; set; }

        [StringLength(80)]
        [Display(Name = "Categoria")]
        public string Categoria { get; set; }

        [StringLength(100)]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; }
    }
}
