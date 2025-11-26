using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace dsw1_t1_juarez.Models
{
    [Table("niveles_academicos")]
    public class NivelAcademico
    {
        [Key]
        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(100)]
        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
    }
}
