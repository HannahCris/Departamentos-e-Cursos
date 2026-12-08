using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Curso
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Carga Horária")]
        public int CargaHoraria { get; set; }

        [Display(Name = "Departamento")]
        public long DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }
    }
}
