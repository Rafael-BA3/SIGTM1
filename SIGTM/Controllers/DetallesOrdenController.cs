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
    public class DetallesOrdenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DetallesOrdenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DetallesOrden
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DetallesOrden
                .Include(d => d.OrdenCompra)
                .Include(d => d.Producto);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DetallesOrden/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrden = await _context.DetallesOrden
                .Include(d => d.OrdenCompra)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.DetalleOrdenID == id);

            if (detalleOrden == null)
            {
                return NotFound();
            }

            return View(detalleOrden);
        }

        // GET: DetallesOrden/Create
        public IActionResult Create()
        {
            ViewData["OrdenCompraID"] = new SelectList(_context.OrdenesCompra, "OrdenCompraID", "OrdenCompraID");
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion");
            return View();
        }

        // POST: DetallesOrden/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleOrdenID,OrdenCompraID,ProductoID,Cantidad,CostoUnitario")] DetalleOrden detalleOrden)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleOrden);
                await _context.SaveChangesAsync();

                await RecalcularTotalOrden(detalleOrden.OrdenCompraID);
                TempData["SuccessMessage"] = "Detalle agregado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ViewData["OrdenCompraID"] = new SelectList(_context.OrdenesCompra, "OrdenCompraID", "OrdenCompraID", detalleOrden.OrdenCompraID);
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion", detalleOrden.ProductoID);
            return View(detalleOrden);
        }

        // GET: DetallesOrden/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrden = await _context.DetallesOrden.FindAsync(id);
            if (detalleOrden == null)
            {
                return NotFound();
            }

            ViewData["OrdenCompraID"] = new SelectList(_context.OrdenesCompra, "OrdenCompraID", "OrdenCompraID", detalleOrden.OrdenCompraID);
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion", detalleOrden.ProductoID);
            return View(detalleOrden);
        }

        // POST: DetallesOrden/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleOrdenID,OrdenCompraID,ProductoID,Cantidad,CostoUnitario")] DetalleOrden detalleOrden)
        {
            if (id != detalleOrden.DetalleOrdenID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleOrden);
                    await _context.SaveChangesAsync();

                    await RecalcularTotalOrden(detalleOrden.OrdenCompraID);
                    TempData["SuccessMessage"] = "Detalle actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleOrdenExists(detalleOrden.DetalleOrdenID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["OrdenCompraID"] = new SelectList(_context.OrdenesCompra, "OrdenCompraID", "OrdenCompraID", detalleOrden.OrdenCompraID);
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion", detalleOrden.ProductoID);
            return View(detalleOrden);
        }

        // GET: DetallesOrden/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrden = await _context.DetallesOrden
                .Include(d => d.OrdenCompra)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.DetalleOrdenID == id);

            if (detalleOrden == null)
            {
                return NotFound();
            }

            return View(detalleOrden);
        }

        // POST: DetallesOrden/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleOrden = await _context.DetallesOrden.FindAsync(id);

            if (detalleOrden != null)
            {
                var ordenCompraID = detalleOrden.OrdenCompraID;

                _context.DetallesOrden.Remove(detalleOrden);
                await _context.SaveChangesAsync();

                await RecalcularTotalOrden(ordenCompraID);
                TempData["SuccessMessage"] = "Detalle eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DetalleOrdenExists(int id)
        {
            return _context.DetallesOrden.Any(e => e.DetalleOrdenID == id);
        }

        private async Task RecalcularTotalOrden(int ordenCompraID)
        {
            var total = await _context.DetallesOrden
                .Where(d => d.OrdenCompraID == ordenCompraID)
                .SumAsync(d => d.Cantidad * d.CostoUnitario);

            var orden = await _context.OrdenesCompra.FindAsync(ordenCompraID);
            if (orden != null)
            {
                orden.Total = total;
                _context.Update(orden);
                await _context.SaveChangesAsync();
            }
        }
    }
}