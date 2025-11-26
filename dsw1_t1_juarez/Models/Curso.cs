using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace dsw1_t1_juarez.Models
{
    [Table("cursos")]
    public class Curso
    {
        [Key]
        [Column("curso_id")]
        public int CursoId { get; set; }

        [Required(ErrorMessage = "El código del curso es obligatorio")]
        [StringLength(20)]
        [Column("codigo_curso")]
        public string CodigoCurso { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del curso es obligatorio")]
        [StringLength(200)]
        [Column("nombre_curso")]
        public string NombreCurso { get; set; } = string.Empty;

        [Column("creditos")]
        public int Creditos { get; set; }

        [Column("horas_semanales")]
        public int HorasSemanales { get; set; }

        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }

        [ForeignKey("NivelAcademicoId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public NivelAcademico? NivelAcademico { get; set; }
    }
}
