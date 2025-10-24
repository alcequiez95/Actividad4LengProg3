using Microsoft.AspNetCore.Mvc;
using Actividad4LengProg3.Models;
using System.Collections.Generic;
using System.Linq;

namespace Actividad4LengProg3.Controllers
{
    public class CarrerasController : Controller
    {
        private static List<CarreraViewModel> _carreras = new List<CarreraViewModel>();
        private static int _nextId = 1;

        // GET: Carreras
        public IActionResult Index()
        {
            return View(_carreras);
        }

        // GET: Carreras/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Carreras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CarreraViewModel carrera)
        {
            if (ModelState.IsValid)
            {
                carrera.Codigo = _nextId++.ToString();
                _carreras.Add(carrera);
                return RedirectToAction(nameof(Index));
            }
            return View(carrera);
        }

        // GET: Carreras/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carrera = _carreras.FirstOrDefault(c => c.Codigo == id);
            if (carrera == null)
            {
                return NotFound();
            }
            return View(carrera);
        }

        // POST: Carreras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, CarreraViewModel carrera)
        {
            if (id != carrera.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingCarrera = _carreras.FirstOrDefault(c => c.Codigo == id);
                if (existingCarrera != null)
                {
                    existingCarrera.Nombre = carrera.Nombre;
                    existingCarrera.CantidadCreditos = carrera.CantidadCreditos;
                    existingCarrera.CantidadMaterias = carrera.CantidadMaterias;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(carrera);
        }

        // GET: Carreras/Delete/5
        public IActionResult Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carrera = _carreras.FirstOrDefault(c => c.Codigo == id);
            if (carrera == null)
            {
                return NotFound();
            }

            return View(carrera);
        }

        // POST: Carreras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var carrera = _carreras.FirstOrDefault(c => c.Codigo == id);
            if (carrera != null)
            {
                _carreras.Remove(carrera);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}