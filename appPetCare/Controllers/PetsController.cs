using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using appPetCare.Models;
using appPetCare.ViewModels;

namespace appPetCare.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly dbPetShopContext _context;

        public PetsController(dbPetShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pets = await _context.Pets
                .AsNoTracking()
                .Include(p => p.Tutor)
                .OrderBy(p => p.Nome)
                .ToListAsync();
            return View(pets);
        }

        public async Task<IActionResult> Create()
        {
            await CarregarTutoresAsync(null);
            return View(new PetViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetViewModel model)
        {
            if (model.TutorId.HasValue && !await _context.Tutors.AnyAsync(t => t.Codigo == model.TutorId.Value))
                ModelState.AddModelError(nameof(model.TutorId), "Tutor não encontrado.");

            if (!ModelState.IsValid)
            {
                await CarregarTutoresAsync(model.TutorId);
                return View(model);
            }

            _context.Pets.Add(new Pet
            {
                Nome = model.Nome.Trim(),
                Especie = model.Especie.Trim(),
                Raca = string.IsNullOrWhiteSpace(model.Raca) ? null : model.Raca.Trim(),
                DataNascimento = model.DataNascimento.HasValue ? DateOnly.FromDateTime(model.DataNascimento.Value) : null,
                TutorId = model.TutorId!.Value
            });
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Pet cadastrado e associado ao tutor.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CarregarTutoresAsync(int? selecionado)
        {
            var tutores = await _context.Tutors.AsNoTracking().OrderBy(t => t.Nome).ToListAsync();
            ViewBag.Tutores = new SelectList(tutores, "Codigo", "Nome", selecionado);
        }
    }
}