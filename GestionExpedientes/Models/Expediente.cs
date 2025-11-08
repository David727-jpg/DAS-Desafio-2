using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionExpedientes.Models
{
    public class Expediente
    {
        [Key]
        public int ExpedienteId { get; set; }

        [Required(ErrorMessage = "El alumno es requerido")]
        [Display(Name = "Alumno")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La materia es requerida")]
        [Display(Name = "Materia")]
        public int MateriaId { get; set; }

        [Required(ErrorMessage = "La nota final es obligatoria")]
        [Range(0, 100, ErrorMessage = "La nota debe estar entre 0 y 100")]
        [Display(Name = "Nota Final")]
        public decimal NotaFinal { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres")]
        [Display(Name = "Observaciones del Docente")]
        public string? Observaciones { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        [DataType(DataType.Date)]
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;

        [Display(Name = "Semestre")]
        [StringLength(20, ErrorMessage = "El semestre no puede exceder 20 caracteres")]
        public string? Semestre { get; set; }

        // CAMBIO IMPORTANTE: Hacer las propiedades de navegación NULLABLE
        [ForeignKey("AlumnoId")]
        public virtual Alumno? Alumno { get; set; }

        [ForeignKey("MateriaId")]
        public virtual Materia? Materia { get; set; }
    }
}