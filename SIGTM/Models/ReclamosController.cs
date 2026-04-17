using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIGTM.Data;
using SIGTM.Models;

namespace SIGTM.Controllers
{
    public class ReclamosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReclamosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reclamos
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Reclamos.Include(r => r.Empleado);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Reclamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reclamo = await _context.Reclamos
                .Include(r => r.Empleado)
                .FirstOrDefaultAsync(m => m.ReclamoID == id);

            if (reclamo == null)
            {
                return NotFound();
            }

            return View(reclamo);
        }

        // GET: Reclamos/Create
        public IActionResult Create()
        {
            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre");
            return View();
        }

        // POST: Reclamos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReclamoID,EmpleadoID,FechaReclamo,Motivo,Observacion,RutaAdjunto")] Reclamo reclamo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reclamo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Reclamo registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", reclamo.EmpleadoID);
            return View(reclamo);
        }

        // GET: Reclamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reclamo = await _context.Reclamos.FindAsync(id);
            if (reclamo == null)
            {
                return NotFound();
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", reclamo.EmpleadoID);
            return View(reclamo);
        }

        // POST: Reclamos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReclamoID,EmpleadoID,FechaReclamo,Motivo,Observacion,RutaAdjunto")] Reclamo reclamo)
        {
            if (id != reclamo.ReclamoID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reclamo);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Reclamo actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReclamoExists(reclamo.ReclamoID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", reclamo.EmpleadoID);
            return View(reclamo);
        }

        // GET: Reclamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reclamo = await _context.Reclamos
                .Include(r => r.Empleado)
                .FirstOrDefaultAsync(m => m.ReclamoID == id);

            if (reclamo == null)
            {
                return NotFound();
            }

            return View(reclamo);
        }

        // POST: Reclamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reclamo = await _context.Reclamos.FindAsync(id);
            if (reclamo != null)
            {
                _context.Reclamos.Remove(reclamo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Reclamo eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ReclamoExists(int id)
        {
            return _context.Reclamos.Any(e => e.ReclamoID == id);
        }
    }
}