using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Departamento
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Instituição")]
        public long InstituicaoId { get; set; }
        public Instituicao? Instituicao { get; set; }

        public virtual ICollection<Curso>? Cursos { get; set; }
    }
}
