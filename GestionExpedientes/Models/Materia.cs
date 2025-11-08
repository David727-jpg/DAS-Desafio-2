using System.ComponentModel.DataAnnotations;

namespace GestionExpedientes.Models
{
    public class Materia
    {
        [Key]
        public int MateriaId { get; set; }

        [Required(ErrorMessage = "El nombre de la materia es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre de Materia")]
        public string Nombre { get; set; }

        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres")]
        [Display(Name = "Código")]
        public string? Codigo { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Range(1, 10, ErrorMessage = "Los créditos deben estar entre 1 y 10")]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; } = 3;

        // Propiedad de navegación (para la relación con Expedientes)
        public virtual ICollection<Expediente> Expedientes { get; set; } = new List<Expediente>();
    }
}