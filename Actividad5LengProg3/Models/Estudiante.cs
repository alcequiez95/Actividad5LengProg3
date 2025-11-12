using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Actividad5LengProg3.Models
{
    public class Estudiante
    {
        public int Id { get; set; } // Primary Key

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "La matrícula debe tener entre 6 y 15 caracteres.")]
        [Display(Name = "Matrícula")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "La carrera es obligatoria.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; } // Foreign Key
        public Carrera? Carrera { get; set; } // Navigation Property

        [Required(ErrorMessage = "El recinto es obligatorio.")]
        [Display(Name = "Recinto")]
        public int RecintoId { get; set; } // Foreign Key
        public Recinto? Recinto { get; set; } // Navigation Property

        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [Display(Name = "Correo institucional")]
        public string CorreoInstitucional { get; set; } = string.Empty;

        [Phone(ErrorMessage = "El formato del celular no es válido.")]
        [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
        public string? Celular { get; set; }

        [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
        [MinLength(10, ErrorMessage = "El teléfono debe tener al menos 10 dígitos.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, ErrorMessage = "La dirección no puede tener más de 200 caracteres.")]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "El formato de la fecha no es válido.")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El género es obligatorio.")]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El turno es obligatorio.")]
        public string Turno { get; set; } = string.Empty;

        [Display(Name = "¿Está becado?")]
        public bool EstaBecado { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje de beca debe estar entre 0 y 100.")]
        [Display(Name = "Porcentaje de beca")]
        public int? PorcentajeBeca { get; set; }
    }
}
