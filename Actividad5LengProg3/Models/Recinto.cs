using System.ComponentModel.DataAnnotations;

namespace Actividad5LengProg3.Models
{
    public class Recinto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del recinto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del recinto no puede exceder los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        // Propiedad de navegación para los estudiantes en este recinto
        public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
    }
}
