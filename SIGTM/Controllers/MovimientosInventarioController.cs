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
    public class MovimientosInventarioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovimientosInventarioController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MovimientosInventario
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.MovimientosInventario.Include(m => m.Empleado).Include(m => m.Producto);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: MovimientosInventario/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientosInventario
                .Include(m => m.Empleado)
                .Include(m => m.Producto)
                .FirstOrDefaultAsync(m => m.MovimientoInventarioID == id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }

            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Create
        public IActionResult Create()
        {
            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre");
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion");
            return View();
        }

        // POST: MovimientosInventario/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovimientoInventarioID,ProductoID,EmpleadoID,FechaMovimiento,TipoMovimiento,Cantidad,Observacion")] MovimientoInventario movimientoInventario)
        {
            if (ModelState.IsValid)
            {
                var producto = await _context.Productos.FindAsync(movimientoInventario.ProductoID);

                if (producto == null)
                {
                    ModelState.AddModelError("", "El producto no existe.");
                }
                else
                {
                    if (movimientoInventario.TipoMovimiento == "Entrada")
                    {
                        producto.Stock += movimientoInventario.Cantidad;
                    }
                    else if (movimientoInventario.TipoMovimiento == "Salida")
                    {
                        if (producto.Stock < movimientoInventario.Cantidad)
                        {
                            ModelState.AddModelError("", "No hay suficiente stock para realizar la salida.");
                        }
                        else
                        {
                            producto.Stock -= movimientoInventario.Cantidad;
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        _context.Add(movimientoInventario);
                        _context.Update(producto);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Movimiento registrado correctamente.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", movimientoInventario.EmpleadoID);
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion", movimientoInventario.ProductoID);
            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientosInventario.FindAsync(id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }
            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre");
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion");
            return View(movimientoInventario);
        }

        // POST: MovimientosInventario/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovimientoInventarioID,ProductoID,EmpleadoID,FechaMovimiento,TipoMovimiento,Cantidad,Observacion")] MovimientoInventario movimientoInventario)
        {
            if (id != movimientoInventario.MovimientoInventarioID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var movimientoAnterior = await _context.MovimientosInventario.AsNoTracking()
                    .FirstOrDefaultAsync(m => m.MovimientoInventarioID == id);

                if (movimientoAnterior == null)
                {
                    return NotFound();
                }

                var productoAnterior = await _context.Productos.FindAsync(movimientoAnterior.ProductoID);
                var productoNuevo = await _context.Productos.FindAsync(movimientoInventario.ProductoID);

                if (productoAnterior == null || productoNuevo == null)
                {
                    ModelState.AddModelError("", "No se encontró el producto asociado.");
                }
                else
                {
                    if (movimientoAnterior.TipoMovimiento == "Entrada")
                        productoAnterior.Stock -= movimientoAnterior.Cantidad;
                    else if (movimientoAnterior.TipoMovimiento == "Salida")
                        productoAnterior.Stock += movimientoAnterior.Cantidad;

                    if (productoAnterior.Stock < 0)
                    {
                        ModelState.AddModelError("", "La reversión del movimiento anterior dejaría stock negativo.");
                    }
                    else
                    {
                        if (movimientoInventario.TipoMovimiento == "Entrada")
                        {
                            productoNuevo.Stock += movimientoInventario.Cantidad;
                        }
                        else if (movimientoInventario.TipoMovimiento == "Salida")
                        {
                            if (productoNuevo.Stock < movimientoInventario.Cantidad)
                            {
                                ModelState.AddModelError("", "No hay suficiente stock para realizar la salida.");
                            }
                            else
                            {
                                productoNuevo.Stock -= movimientoInventario.Cantidad;
                            }
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        try
                        {
                            _context.Update(movimientoInventario);
                            _context.Update(productoAnterior);

                            if (productoAnterior.ProductoID != productoNuevo.ProductoID)
                                _context.Update(productoNuevo);

                            await _context.SaveChangesAsync();
                            TempData["SuccessMessage"] = "Movimiento actualizado correctamente.";
                            return RedirectToAction(nameof(Index));
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            if (!MovimientoInventarioExists(movimientoInventario.MovimientoInventarioID))
                                return NotFound();
                            else
                                throw;
                        }
                    }
                }
            }

            ViewData["EmpleadoID"] = new SelectList(_context.Empleados, "EmpleadoID", "Nombre", movimientoInventario.EmpleadoID);
            ViewData["ProductoID"] = new SelectList(_context.Productos, "ProductoID", "Descripcion", movimientoInventario.ProductoID);
            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientosInventario
                .Include(m => m.Empleado)
                .Include(m => m.Producto)
                .FirstOrDefaultAsync(m => m.MovimientoInventarioID == id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }

            return View(movimientoInventario);
        }

        // POST: MovimientosInventario/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimientoInventario = await _context.MovimientosInventario.FindAsync(id);
            if (movimientoInventario != null)
            {
                var producto = await _context.Productos.FindAsync(movimientoInventario.ProductoID);

                if (producto != null)
                {
                    if (movimientoInventario.TipoMovimiento == "Entrada")
                    {
                        if (producto.Stock < movimientoInventario.Cantidad)
                        {
                            TempData["ErrorMessage"] = "No se puede eliminar este movimiento porque dejaría stock negativo.";
                            return RedirectToAction(nameof(Index));
                        }

                        producto.Stock -= movimientoInventario.Cantidad;
                    }
                    else if (movimientoInventario.TipoMovimiento == "Salida")
                    {
                        producto.Stock += movimientoInventario.Cantidad;
                    }

                    _context.Productos.Update(producto);
                }

                _context.MovimientosInventario.Remove(movimientoInventario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Movimiento eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
        private bool MovimientoInventarioExists(int id)
        {
            return _context.MovimientosInventario.Any(e => e.MovimientoInventarioID == id);
        }
    }
}