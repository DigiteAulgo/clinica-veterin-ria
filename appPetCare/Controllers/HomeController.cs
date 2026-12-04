using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using appPetCare.Models;

namespace appPetCare.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly dbPetShopContext _context;

        public HomeController(dbPetShopContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalTutores = await _context.Tutors.CountAsync();
            ViewBag.TotalPets = await _context.Pets.CountAsync();
            ViewBag.TotalAgendamentos = await _context.Agendamentos
                .CountAsync(a => a.StatusServico == "Agendada");
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}