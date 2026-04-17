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
    public class MarcajesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MarcajesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Marcajes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Marcajes.Include(m => m.Empleado);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Marcajes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marcaje = await _context.Marcajes
                .Include(m => m.Empleado)
                .FirstOrDefaultAsync(m => m.MarcajeID == id);

            if (marcaje == null)
            {
                return NotFound();
            }

            return View(marcaje);
        }

        // GET: Marcajes/Create
        public IActionResult Create()
        {
            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre");
            return View();
        }

        // POST: Marcajes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MarcajeID,EmpleadoID,FechaHora,TipoMarcaje,Observacion")] Marcaje marcaje)
        {
            if (ModelState.IsValid)
            {
                _context.Add(marcaje);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Marcaje registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", marcaje.EmpleadoID);
            return View(marcaje);
        }

        // GET: Marcajes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marcaje = await _context.Marcajes.FindAsync(id);
            if (marcaje == null)
            {
                return NotFound();
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", marcaje.EmpleadoID);
            return View(marcaje);
        }

        // POST: Marcajes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MarcajeID,EmpleadoID,FechaHora,TipoMarcaje,Observacion")] Marcaje marcaje)
        {
            if (id != marcaje.MarcajeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(marcaje);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Marcaje actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MarcajeExists(marcaje.MarcajeID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", marcaje.EmpleadoID);
            return View(marcaje);
        }

        // GET: Marcajes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marcaje = await _context.Marcajes
                .Include(m => m.Empleado)
                .FirstOrDefaultAsync(m => m.MarcajeID == id);

            if (marcaje == null)
            {
                return NotFound();
            }

            return View(marcaje);
        }

        // POST: Marcajes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var marcaje = await _context.Marcajes.FindAsync(id);
            if (marcaje != null)
            {
                _context.Marcajes.Remove(marcaje);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Marcaje eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MarcajeExists(int id)
        {
            return _context.Marcajes.Any(e => e.MarcajeID == id);
        }
    }
}