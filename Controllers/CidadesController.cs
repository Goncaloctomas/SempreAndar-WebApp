using Class08.Data;
using Class08.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Class08.Controllers;

[Authorize(Roles = "Admin")]
public class CidadesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CidadesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Cidades
    public async Task<IActionResult> Index()
    {
        var cidades = await _context.Cidades
            .Include(c => c.Pais)
            .Include(c => c.Admin)
            .OrderBy(c => c.Pais!.Nome)
            .ThenBy(c => c.Nome)
            .ToListAsync();

        return View(cidades);
    }

    // GET: Cidades/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Paises = new SelectList(await _context.Paises.OrderBy(p => p.Nome).ToListAsync(), "IdPais", "Nome");
        return View();
    }

    // POST: Cidades/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string nomeCidade, int? idPaisExistente, string? novoPais, decimal precoBase = 1.00m, decimal precoMinuto = 0.15m)
    {
        var adminAtual = await _userManager.GetUserAsync(User);

        if (string.IsNullOrWhiteSpace(nomeCidade))
        {
            ModelState.AddModelError("nomeCidade", "O nome da cidade é obrigatório.");
        }

        if (precoBase <= 0)
        {
            ModelState.AddModelError("precoBase", "A tarifa base deve ser maior que 0 €.");
        }

        if (precoMinuto <= 0)
        {
            ModelState.AddModelError("precoMinuto", "O preço por minuto deve ser maior que 0 €.");
        }

        int idPaisFinal = 0;

        // Se o admin escreveu um novo país, cria ou reutiliza se já existir com o mesmo nome
        if (!string.IsNullOrWhiteSpace(novoPais))
        {
            var paisLimpo = novoPais.Trim();
            var paisNaBd = await _context.Paises
                .FirstOrDefaultAsync(p => p.Nome.ToLower() == paisLimpo.ToLower());

            if (paisNaBd == null)
            {
                paisNaBd = new Pais
                {
                    Nome = paisLimpo,
                    IdAdmin = adminAtual?.Id
                };
                _context.Paises.Add(paisNaBd);
                await _context.SaveChangesAsync();
            }
            idPaisFinal = paisNaBd.IdPais;
        }
        else if (idPaisExistente.HasValue && idPaisExistente.Value > 0)
        {
            idPaisFinal = idPaisExistente.Value;
        }
        else
        {
            ModelState.AddModelError("", "Selecione um país existente ou escreva o nome de um novo país.");
        }

        // Verificar duplicação da cidade no mesmo país
        if (idPaisFinal > 0 && !string.IsNullOrWhiteSpace(nomeCidade))
        {
            var cidadeExiste = await _context.Cidades.AnyAsync(c =>
                c.IdPais == idPaisFinal && c.Nome.ToLower() == nomeCidade.Trim().ToLower());

            if (cidadeExiste)
            {
                ModelState.AddModelError("nomeCidade", "Essa cidade já está registada nesse país.");
            }
        }

        if (ModelState.IsValid)
        {
            var novaCidade = new Cidade
            {
                Nome = nomeCidade.Trim(),
                IdPais = idPaisFinal,
                Estado = true,
                IdAdmin = adminAtual?.Id,
                PrecoBase = precoBase,
                PrecoMinuto = precoMinuto
            };

            _context.Cidades.Add(novaCidade);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Cidade '{novaCidade.Nome}' criada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Paises = new SelectList(await _context.Paises.OrderBy(p => p.Nome).ToListAsync(), "IdPais", "Nome", idPaisExistente);
        return View();
    }

    // GET: Cidades/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var cidade = await _context.Cidades
            .Include(c => c.Pais)
            .FirstOrDefaultAsync(c => c.IdCidade == id);

        if (cidade == null) return NotFound();

        return View(cidade);
    }

    // POST: Cidades/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, decimal precoBase, decimal precoMinuto)
    {
        var cidade = await _context.Cidades
            .Include(c => c.Pais)
            .FirstOrDefaultAsync(c => c.IdCidade == id);

        if (cidade == null) return NotFound();

        if (precoBase <= 0 || precoMinuto <= 0)
        {
            TempData["Erro"] = "A tarifa base e o preço por minuto devem ser superiores a 0 €.";
            return View(cidade);
        }

        cidade.PrecoBase = precoBase;
        cidade.PrecoMinuto = precoMinuto;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Tarifas da cidade '{cidade.Nome}' atualizadas ({precoBase:F2} € + {precoMinuto:F2} €/min).";
        return RedirectToAction(nameof(Index));
    }

    // POST: Cidades/AlternarEstado/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlternarEstado(int id)
    {
        var cidade = await _context.Cidades.FindAsync(id);
        if (cidade == null) return NotFound();

        cidade.Estado = !cidade.Estado;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Estado da cidade '{cidade.Nome}' alterado para {(cidade.Estado ? "Ativa" : "Inativa")}.";
        return RedirectToAction(nameof(Index));
    }
}