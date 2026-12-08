using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Instituicao
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        public string Nome { get; set; } = string.Empty;

        public string? Endereco { get; set; }

        public virtual ICollection<Departamento>? Departamentos { get; set; }
    }
}
