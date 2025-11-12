using System.ComponentModel.DataAnnotations;

namespace Actividad5LengProg3.Models
{
    public class Carrera
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la carrera es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la carrera no puede exceder los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        // Propiedad de navegación para los estudiantes en esta carrera
        public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
    }
}
