using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using appPetCare.Models;
using appPetCare.Services;
using appPetCare.ViewModels;

namespace appPetCare.Controllers
{
    [Authorize]
    public class TutoresController : Controller
    {
        private readonly dbPetShopContext _context;
        private readonly CpfCriptografiaService _cripto;

        public TutoresController(dbPetShopContext context, CpfCriptografiaService cripto)
        {
            _context = context;
            _cripto = cripto;
        }

        public async Task<IActionResult> Index(string? busca)
        {
            var tutores = await _context.Tutors.AsNoTracking().OrderBy(t => t.Nome).ToListAsync();

            var dados = tutores.Select(t => new { Tutor = t, Cpf = _cripto.Descriptografar(t.CpfCriptografado) });

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = TextoUtil.Normalizar(busca);
                var termoNumerico = CpfUtil.SomenteDigitos(busca);

                dados = dados.Where(d =>
                    TextoUtil.Normalizar(d.Tutor.Nome).Contains(termo) ||
                    TextoUtil.Normalizar(d.Tutor.Email).Contains(termo) ||
                    TextoUtil.Normalizar(d.Tutor.Endereco).Contains(termo) ||
                    (termoNumerico.Length > 0 &&
                        (CpfUtil.SomenteDigitos(d.Tutor.Telefone).Contains(termoNumerico) ||
                         d.Cpf.Contains(termoNumerico))));
            }

            var lista = dados.Select(d => new TutorListaItem
            {
                Codigo = d.Tutor.Codigo,
                Nome = d.Tutor.Nome,
                CpfMascarado = CpfUtil.Mascarar(d.Cpf),
                Telefone = d.Tutor.Telefone,
                Email = d.Tutor.Email,
                Endereco = d.Tutor.Endereco
            }).ToList();

            ViewData["Busca"] = busca;
            return View(lista);
        }
        public IActionResult Create() => View("Form", new TutorViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TutorViewModel model)
        {
            await ValidarCpfAsync(model);
            if (!ModelState.IsValid) return View("Form", model);

            _context.Tutors.Add(new Tutor
            {
                Nome = model.Nome.Trim(),
                CpfCriptografado = _cripto.Criptografar(model.Cpf),
                Telefone = model.Telefone.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                Endereco = string.IsNullOrWhiteSpace(model.Endereco) ? null : model.Endereco.Trim()
            });
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Tutor cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tutor = await _context.Tutors.AsNoTracking().FirstOrDefaultAsync(t => t.Codigo == id);
            if (tutor == null) return NotFound();

            return View("Form", new TutorViewModel
            {
                Codigo = tutor.Codigo,
                Nome = tutor.Nome,
                Cpf = CpfUtil.Formatar(_cripto.Descriptografar(tutor.CpfCriptografado)),
                Telefone = tutor.Telefone,
                Email = tutor.Email,
                Endereco = tutor.Endereco
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TutorViewModel model)
        {
            if (id != model.Codigo) return NotFound();

            await ValidarCpfAsync(model);
            if (!ModelState.IsValid) return View("Form", model);

            var tutor = await _context.Tutors.FindAsync(id);
            if (tutor == null) return NotFound();

            tutor.Nome = model.Nome.Trim();
            tutor.CpfCriptografado = _cripto.Criptografar(model.Cpf);
            tutor.Telefone = model.Telefone.Trim();
            tutor.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            tutor.Endereco = string.IsNullOrWhiteSpace(model.Endereco) ? null : model.Endereco.Trim();

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Dados do tutor atualizados com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidarCpfAsync(TutorViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Cpf)) return;

            if (!CpfUtil.Validar(model.Cpf))
            {
                ModelState.AddModelError(nameof(model.Cpf), "CPF inválido.");
                return;
            }

            var digitos = CpfUtil.SomenteDigitos(model.Cpf);
            var outros = await _context.Tutors.AsNoTracking()
                .Where(t => t.Codigo != model.Codigo)
                .Select(t => t.CpfCriptografado)
                .ToListAsync();

            if (outros.Any(c => _cripto.Descriptografar(c) == digitos))
                ModelState.AddModelError(nameof(model.Cpf), "Já existe um tutor cadastrado com este CPF.");
        }
    }
}