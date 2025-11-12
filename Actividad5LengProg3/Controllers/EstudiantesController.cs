
using Microsoft.AspNetCore.Mvc;
using Actividad5LengProg3.Models;
using Actividad5LengProg3.Data; // Add this using statement
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore; // Add this using statement

namespace Actividad5LengProg3.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Estudiantes/Index (Formulario de Registro)
        public async Task<IActionResult> Index()
        {
            ViewBag.Carreras = await GetCarreras();
            ViewBag.Recintos = await GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View();
        }

        // POST: Estudiantes/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar([Bind("NombreCompleto,Matricula,CarreraId,RecintoId,CorreoInstitucional,Celular,Telefono,Direccion,FechaNacimiento,Genero,Turno,EstaBecado,PorcentajeBeca")] Estudiante estudiante)
        {
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, reenviar al formulario con los errores
                ViewBag.Carreras = await GetCarreras();
                ViewBag.Recintos = await GetRecintos();
                ViewBag.Generos = GetGeneros();
                ViewBag.Turnos = GetTurnos();
                return View("Index", estudiante);
            }

            // Validar que la matrícula no exista
            if (await _context.Estudiantes.AnyAsync(e => e.Matricula.ToUpper() == estudiante.Matricula.ToUpper()))
            {
                ModelState.AddModelError("Matricula", "Ya existe un estudiante con esta matrícula.");
                ViewBag.Carreras = await GetCarreras();
                ViewBag.Recintos = await GetRecintos();
                ViewBag.Generos = GetGeneros();
                ViewBag.Turnos = GetTurnos();
                return View("Index", estudiante);
            }

            _context.Add(estudiante);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        // GET: Estudiantes/Lista
        public async Task<IActionResult> Lista()
        {
            var estudiantes = await _context.Estudiantes
                                            .Include(e => e.Carrera)
                                            .Include(e => e.Recinto)
                                            .ToListAsync();
            return View(estudiantes);
        }

        // GET: Estudiantes/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }

            ViewBag.Carreras = await GetCarreras();
            ViewBag.Recintos = await GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View(estudiante);
        }

        // POST: Estudiantes/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("Id,NombreCompleto,Matricula,CarreraId,RecintoId,CorreoInstitucional,Celular,Telefono,Direccion,FechaNacimiento,Genero,Turno,EstaBecado,PorcentajeBeca")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Lista));
            }

            ViewBag.Carreras = await GetCarreras();
            ViewBag.Recintos = await GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View(estudiante);
        }

        // GET: Estudiantes/Eliminar/5
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .Include(e => e.Recinto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // POST: Estudiantes/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Lista));
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }

        // Métodos privados para poblar los DropDownLists
        private async Task<List<SelectListItem>> GetCarreras()
        {
            return await _context.Carreras
                                 .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre })
                                 .ToListAsync();
        }

        private async Task<List<SelectListItem>> GetRecintos()
        {
            return await _context.Recintos
                                 .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Nombre })
                                 .ToListAsync();
        }

        private List<SelectListItem> GetGeneros()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Masculino", Text = "Masculino" },
                new SelectListItem { Value = "Femenino", Text = "Femenino" },
                new SelectListItem { Value = "Otro", Text = "Otro" }
            };
        }

        private List<SelectListItem> GetTurnos()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Mañana", Text = "Mañana" },
                new SelectListItem { Value = "Tarde", Text = "Tarde" },
                new SelectListItem { Value = "Noche", Text = "Noche" }
            };
        }
    }
}
