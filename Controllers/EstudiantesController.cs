
using Microsoft.AspNetCore.Mvc;
using Actividad3LengProg3.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Actividad3LengProg3.Controllers
{
    public class EstudiantesController : Controller
    {
        private static List<EstudianteViewModel> _estudiantes = new List<EstudianteViewModel>();

        // GET: Estudiantes/Index (Formulario de Registro)
        public IActionResult Index()
        {
            ViewBag.Carreras = GetCarreras();
            ViewBag.Recintos = GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View();
        }

        // POST: Estudiantes/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registrar(EstudianteViewModel estudiante)
        {
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, reenviar al formulario con los errores
                ViewBag.Carreras = GetCarreras();
                ViewBag.Recintos = GetRecintos();
                ViewBag.Generos = GetGeneros();
                ViewBag.Turnos = GetTurnos();
                return View("Index", estudiante);
            }

            // Validar que la matrícula no exista
            if (_estudiantes.Any(e => e.Matricula.Equals(estudiante.Matricula, System.StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Matricula", "Ya existe un estudiante con esta matrícula.");
                ViewBag.Carreras = GetCarreras();
                ViewBag.Recintos = GetRecintos();
                ViewBag.Generos = GetGeneros();
                ViewBag.Turnos = GetTurnos();
                return View("Index", estudiante);
            }

            _estudiantes.Add(estudiante);
            return RedirectToAction(nameof(Lista));
        }

        // GET: Estudiantes/Lista
        public IActionResult Lista()
        {
            return View(_estudiantes);
        }

        // GET: Estudiantes/Editar/5
        public IActionResult Editar(string matricula)
        {
            if (string.IsNullOrEmpty(matricula))
            {
                return NotFound();
            }

            var estudiante = _estudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante == null)
            {
                return NotFound();
            }

            ViewBag.Carreras = GetCarreras();
            ViewBag.Recintos = GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View(estudiante);
        }

        // POST: Estudiantes/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(string id, EstudianteViewModel estudiante)
        {
            if (id != estudiante.Matricula)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingStudent = _estudiantes.FirstOrDefault(e => e.Matricula == estudiante.Matricula);
                if (existingStudent != null)
                {
                    existingStudent.NombreCompleto = estudiante.NombreCompleto;
                    existingStudent.Carrera = estudiante.Carrera;
                    existingStudent.Recinto = estudiante.Recinto;
                    existingStudent.CorreoInstitucional = estudiante.CorreoInstitucional;
                    existingStudent.Celular = estudiante.Celular;
                    existingStudent.Telefono = estudiante.Telefono;
                    existingStudent.Direccion = estudiante.Direccion;
                    existingStudent.FechaNacimiento = estudiante.FechaNacimiento;
                    existingStudent.Genero = estudiante.Genero;
                    existingStudent.Turno = estudiante.Turno;
                    existingStudent.EstaBecado = estudiante.EstaBecado;
                    existingStudent.PorcentajeBeca = estudiante.PorcentajeBeca;
                }
                return RedirectToAction(nameof(Lista));
            }

            ViewBag.Carreras = GetCarreras();
            ViewBag.Recintos = GetRecintos();
            ViewBag.Generos = GetGeneros();
            ViewBag.Turnos = GetTurnos();
            return View(estudiante);
        }

        // GET: Estudiantes/Eliminar/5
        public IActionResult Eliminar(string matricula)
        {
            if (string.IsNullOrEmpty(matricula))
            {
                return NotFound();
            }

            var estudiante = _estudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (estudiante == null)
            {
                return NotFound();
            }

            _estudiantes.Remove(estudiante);
            return RedirectToAction(nameof(Lista));
        }

        // Métodos privados para poblar los DropDownLists
        private List<SelectListItem> GetCarreras()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Ingeniería de Software", Text = "Ingeniería de Software" },
                new SelectListItem { Value = "Medicina", Text = "Medicina" },
                new SelectListItem { Value = "Derecho", Text = "Derecho" },
                new SelectListItem { Value = "Psicología", Text = "Psicología" }
            };
        }

        private List<SelectListItem> GetRecintos()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Santo Domingo", Text = "Santo Domingo" },
                new SelectListItem { Value = "Santiago", Text = "Santiago" },
                new SelectListItem { Value = "La Romana", Text = "La Romana" }
            };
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
