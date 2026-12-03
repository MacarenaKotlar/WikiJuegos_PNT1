using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WikiJuegos_PNT1.Context;
using WikiJuegos_PNT1.Models;

namespace WikiJuegos_PNT1.Controllers
{
    public class JuegoController : Controller
    {
        private readonly WikiJuegosDatabaseContext _context;

        public JuegoController(WikiJuegosDatabaseContext context)
        {
            _context = context;
        }

        // GET: Juego
        public async Task<IActionResult> Index()
        {
            var juegos = await _context.Juegos
                .Include(j => j.Comentarios)
                .ToListAsync();

            return View(juegos);
        }

        // GET: Juego/Buscar
        public async Task<IActionResult> Buscar(string? buscar)
        {
            ViewBag.Busqueda = buscar;

            if (!string.IsNullOrEmpty(buscar))
            {
                var lstJuegos = await _context.Juegos
                    .Include(j => j.Comentarios)
                    .Where(j => j.Nombre.ToUpper().Contains(buscar.ToUpper()))
                    .ToListAsync();

                return View("Index", lstJuegos);
            }

            return View("Index", await _context.Juegos.Include(j => j.Comentarios).ToListAsync());
        }

        // GET: Juego/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var juego = await _context.Juegos
                .Include(j => j.Comentarios)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (juego == null)
            {
                return NotFound();
            }

            ViewBag.NombresUsuarios = await _context.Set<Usuario>()
                .ToDictionaryAsync(u => u.Id, u => u.Nombre);

            return View(juego);
        }

        // GET: Juego/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Juego/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Desarrollador,Descripcion,FechaLanzamiento,Genero,ImagenUrl")] Juego juego)
        {
            // Quitamos Rating de la validación ya que el puntaje se calcula desde las reseñas de la comunidad
            ModelState.Remove("Rating");

            if (ModelState.IsValid)
            {
                // 1. VALIDACIÓN: Evitar fechas futuras
                if (juego.FechaLanzamiento > DateTime.Now)
                {
                    ModelState.AddModelError("FechaLanzamiento", "La fecha de lanzamiento no puede ser una fecha futura.");
                    return View(juego);
                }

                // 2. VALIDACIÓN: Evitar juegos duplicados (mismo nombre y desarrollador)
                bool yaExiste = await _context.Juegos.AnyAsync(j =>
                    j.Nombre.ToLower() == juego.Nombre.ToLower() &&
                    j.Desarrollador.ToLower() == juego.Desarrollador.ToLower());

                if (yaExiste)
                {
                    ModelState.AddModelError(string.Empty, "¡Error! Ya existe un juego registrado con ese mismo nombre y desarrollador.");
                    return View(juego);
                }

                juego.Rating = 0;
                _context.Add(juego);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(juego);
        }

        // GET: Juego/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var juego = await _context.Juegos.FindAsync(id);
            if (juego == null)
            {
                return NotFound();
            }
            return View(juego);
        }

        // POST: Juego/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Desarrollador,Descripcion,FechaLanzamiento,Genero,ImagenUrl")] Juego juego)
        {
            if (id != juego.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Rating");

            if (ModelState.IsValid)
            {
                try
                {
                    // VALIDACIÓN EN EDICIÓN: Evitar fecha futura
                    if (juego.FechaLanzamiento > DateTime.Now)
                    {
                        ModelState.AddModelError("FechaLanzamiento", "La fecha de lanzamiento no puede ser una fecha futura.");
                        return View(juego);
                    }

                    juego.Rating = 0;
                    _context.Update(juego);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JuegoExists(juego.Id))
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
            return View(juego);
        }

        // GET: Juego/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var juego = await _context.Juegos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (juego == null)
            {
                return NotFound();
            }

            return View(juego);
        }

        // POST: Juego/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var juego = await _context.Juegos.FindAsync(id);
            if (juego != null)
            {
                _context.Juegos.Remove(juego);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JuegoExists(int id)
        {
            return _context.Juegos.Any(e => e.Id == id);
        }
    }
}