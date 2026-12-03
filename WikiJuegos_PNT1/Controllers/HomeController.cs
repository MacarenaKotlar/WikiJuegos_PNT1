using System.Diagnostics;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WikiJuegos_PNT1.Context;
using WikiJuegos_PNT1.Models;

namespace WikiJuegos_PNT1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly WikiJuegosDatabaseContext _context;

        public HomeController(ILogger<HomeController> logger, WikiJuegosDatabaseContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var juegos = await _context.Juegos
                .Include(j => j.Comentarios)
                .ToListAsync();

            ViewBag.TotalJuegos = juegos.Count;
            ViewBag.TotalComentarios = await _context.Set<Comentario>().CountAsync();
            ViewBag.TotalUsuarios = await _context.Set<Usuario>().CountAsync();

            var destacados = juegos
                .OrderByDescending(j => (j.Comentarios != null && j.Comentarios.Any())
                    ? j.Comentarios.Average(c => c.Puntaje)
                    : j.Rating)
                .ThenByDescending(j => j.Comentarios?.Count ?? 0)
                .Take(3)
                .ToList();

            return View(destacados);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> Cerrar()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Acceso");
        }
    }
}