using Class08.Data;
using Class08.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Class08.Controllers;

[Authorize(Roles = "Admin")]
public class EstacionamentosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EstacionamentosController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Estacionamentos
    public async Task<IActionResult> Index()
    {
        var estacionamentos = await _context.Estacionamentos
            .Include(e => e.Cidade)
                .ThenInclude(c => c!.Pais)
            .Include(e => e.Admin)
            .Include(e => e.Trotinetes)
            .OrderBy(e => e.Cidade!.Nome)
            .ThenBy(e => e.Nome)
            .ToListAsync();

        return View(estacionamentos);
    }

    // GET: Estacionamentos/Create
    public async Task<IActionResult> Create()
    {
        await CarregarCidadesAsync();
        return View();
    }

    // POST: Estacionamentos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Estacionamento estacionamento)
    {
        var adminAtual = await _userManager.GetUserAsync(User);
        estacionamento.IdAdmin = adminAtual?.Id;

        // Remover propriedades de navegação da validação do ModelState
        ModelState.Remove(nameof(Estacionamento.Cidade));
        ModelState.Remove(nameof(Estacionamento.Admin));
        ModelState.Remove(nameof(Estacionamento.Trotinetes));

        if (ModelState.IsValid)
        {
            _context.Estacionamentos.Add(estacionamento);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Estacionamento '{estacionamento.Nome}' criado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        await CarregarCidadesAsync(estacionamento.IdCidade);
        return View(estacionamento);
    }

    // GET: Estacionamentos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var estacionamento = await _context.Estacionamentos.FindAsync(id);
        if (estacionamento == null) return NotFound();

        await CarregarCidadesAsync(estacionamento.IdCidade);
        return View(estacionamento);
    }

    // POST: Estacionamentos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Estacionamento estacionamento)
    {
        if (id != estacionamento.IdEstacionamento) return NotFound();

        ModelState.Remove(nameof(Estacionamento.Cidade));
        ModelState.Remove(nameof(Estacionamento.Admin));
        ModelState.Remove(nameof(Estacionamento.Trotinetes));

        if (ModelState.IsValid)
        {
            var existente = await _context.Estacionamentos.FindAsync(id);
            if (existente == null) return NotFound();

            existente.Nome = estacionamento.Nome;
            existente.IdCidade = estacionamento.IdCidade;
            existente.Latitude = estacionamento.Latitude;
            existente.Longitude = estacionamento.Longitude;
            existente.Capacidade = estacionamento.Capacidade;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Estacionamento '{existente.Nome}' atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        await CarregarCidadesAsync(estacionamento.IdCidade);
        return View(estacionamento);
    }

    // POST: Estacionamentos/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var estacionamento = await _context.Estacionamentos
            .Include(e => e.Trotinetes)
            .FirstOrDefaultAsync(e => e.IdEstacionamento == id);

        if (estacionamento == null) return NotFound();

        if (estacionamento.Trotinetes != null && estacionamento.Trotinetes.Any())
        {
            TempData["Erro"] = $"Não é possível remover '{estacionamento.Nome}' porque ainda tem {estacionamento.Trotinetes.Count} trotinete(s) estacionada(s).";
            return RedirectToAction(nameof(Index));
        }

        _context.Estacionamentos.Remove(estacionamento);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Estacionamento '{estacionamento.Nome}' removido.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCidadesAsync(int? cidadeSelecionada = null)
    {
        var cidades = await _context.Cidades
            .Include(c => c.Pais)
            .Where(c => c.Estado)
            .OrderBy(c => c.Nome)
            .Select(c => new
            {
                c.IdCidade,
                Descricao = $"{c.Nome} ({c.Pais!.Nome})"
            })
            .ToListAsync();

        ViewBag.Cidades = new SelectList(cidades, "IdCidade", "Descricao", cidadeSelecionada);
    }
}