using Microsoft.AspNetCore.Mvc;
using Actividad4LengProg3.Models;
using System.Collections.Generic;
using System.Linq;

namespace Actividad4LengProg3.Controllers
{
    public class RecintosController : Controller
    {
        private static List<RecintoViewModel> _recintos = new List<RecintoViewModel>();
        private static int _nextId = 1;

        // GET: Recintos
        public IActionResult Index()
        {
            return View(_recintos);
        }

        // GET: Recintos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Recintos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RecintoViewModel recinto)
        {
            if (ModelState.IsValid)
            {
                recinto.Codigo = _nextId++.ToString();
                _recintos.Add(recinto);
                return RedirectToAction(nameof(Index));
            }
            return View(recinto);
        }

        // GET: Recintos/Edit/5
        public IActionResult Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recinto = _recintos.FirstOrDefault(r => r.Codigo == id);
            if (recinto == null)
            {
                return NotFound();
            }
            return View(recinto);
        }

        // POST: Recintos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, RecintoViewModel recinto)
        {
            if (id != recinto.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingRecinto = _recintos.FirstOrDefault(r => r.Codigo == id);
                if (existingRecinto != null)
                {
                    existingRecinto.Nombre = recinto.Nombre;
                    existingRecinto.Direccion = recinto.Direccion;
                    existingRecinto.Descripcion = recinto.Descripcion;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(recinto);
        }

        // GET: Recintos/Delete/5
        public IActionResult Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recinto = _recintos.FirstOrDefault(r => r.Codigo == id);
            if (recinto == null)
            {
                return NotFound();
            }

            return View(recinto);
        }

        // POST: Recintos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var recinto = _recintos.FirstOrDefault(r => r.Codigo == id);
            if (recinto != null)
            {
                _recintos.Remove(recinto);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}