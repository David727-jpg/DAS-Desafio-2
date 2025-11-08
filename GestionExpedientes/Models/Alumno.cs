using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionExpedientes.Models
{
    public class Alumno
    {
        [Key]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; }

        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [Display(Name = "Correo Electrónico")]
        public string? Email { get; set; }

        [Display(Name = "Fecha de Registro")]
        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Propiedad de navegación (para la relación con Expedientes)
        public virtual ICollection<Expediente> Expedientes { get; set; } = new List<Expediente>();

        [Display(Name = "Nombre Completo")]
        [NotMapped] // Esta propiedad NO se guarda en la base de datos
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}