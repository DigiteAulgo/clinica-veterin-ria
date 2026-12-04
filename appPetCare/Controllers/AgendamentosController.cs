using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using appPetCare.Models;
using appPetCare.Services;
using appPetCare.ViewModels;

namespace appPetCare.Controllers
{
    [Authorize]
    public class AgendamentosController : Controller
    {
        private readonly dbPetShopContext _context;
        private readonly CpfCriptografiaService _cripto;

        public AgendamentosController(dbPetShopContext context, CpfCriptografiaService cripto)
        {
            _context = context;
            _cripto = cripto;
        }

        public async Task<IActionResult> Index()
        {
            var agendamentos = await _context.Agendamentos
                .AsNoTracking()
                .Include(a => a.Pet)
                    .ThenInclude(p => p.Tutor)
                .OrderBy(a => a.DataHora)
                .ToListAsync();

            var lista = agendamentos.Select(a => new AgendamentoListaItem
            {
                Codigo = a.Codigo,
                DataHora = a.DataHora,
                Servico = a.Servico,
                StatusServico = a.StatusServico,

                PetNome = a.Pet.Nome,
                PetEspecie = a.Pet.Especie,
                PetRaca = a.Pet.Raca,
                PetDataNascimento = a.Pet.DataNascimento,

                TutorNome = a.Pet.Tutor.Nome,
                TutorCpfMascarado = CpfUtil.Mascarar(_cripto.Descriptografar(a.Pet.Tutor.CpfCriptografado)),
                TutorTelefone = a.Pet.Tutor.Telefone,
                TutorEmail = a.Pet.Tutor.Email,
                TutorEndereco = a.Pet.Tutor.Endereco
            }).ToList();

            return View(lista);
        }
        public async Task<IActionResult> EditarData(int id)
        {
            var model = await MontarEditarDataAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarData(int id, EditarDataViewModel model)
        {
            if (id != model.Codigo) return NotFound();

            if (!ModelState.IsValid)
            {
                var recarregado = await MontarEditarDataAsync(id);
                if (recarregado == null) return NotFound();
                recarregado.NovaData = model.NovaData;
                return View(recarregado);
            }

            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null) return NotFound();

            agendamento.DataHora = model.NovaData!.Value.Date + agendamento.DataHora.TimeOfDay;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Data do agendamento atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Create()
        {
            await CarregarPetsAsync(null);
            return View(new AgendamentoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AgendamentoViewModel model)
        {
            if (model.PetId.HasValue && !await _context.Pets.AnyAsync(p => p.Codigo == model.PetId.Value))
                ModelState.AddModelError(nameof(model.PetId), "Pet não encontrado.");

            if (!ModelState.IsValid)
            {
                await CarregarPetsAsync(model.PetId);
                return View(model);
            }

            _context.Agendamentos.Add(new Agendamento
            {
                PetId = model.PetId!.Value,
                UsuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                DataHora = model.DataHora!.Value,
                Servico = model.Servico.Trim(),
                StatusServico = "Agendada"
            });
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Agendamento cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<EditarDataViewModel?> MontarEditarDataAsync(int id)
        {
            var a = await _context.Agendamentos.AsNoTracking()
                .Include(x => x.Pet).ThenInclude(p => p.Tutor)
                .FirstOrDefaultAsync(x => x.Codigo == id);
            if (a == null) return null;

            return new EditarDataViewModel
            {
                Codigo = a.Codigo,
                Descricao = $"{a.Servico} — pet {a.Pet.Nome} (tutor: {a.Pet.Tutor.Nome}) às {a.DataHora:HH:mm}",
                DataAtual = a.DataHora,
                NovaData = a.DataHora.Date
            };
        }

        private async Task CarregarPetsAsync(int? selecionado)
        {
            var pets = await _context.Pets.AsNoTracking()
                .OrderBy(p => p.Nome)
                .Select(p => new { p.Codigo, Texto = p.Nome + " (tutor: " + p.Tutor.Nome + ")" })
                .ToListAsync();
            ViewBag.Pets = new SelectList(pets, "Codigo", "Texto", selecionado);
        }
    }
}