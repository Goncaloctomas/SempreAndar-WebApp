using Class08.Data;
using Class08.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Class08.Controllers;

[Authorize(Roles = "Admin")]
public class TrotinetesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TrotinetesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Trotinetes
    public async Task<IActionResult> Index()
    {
        var trotinetes = await _context.Trotinetes
            .Include(t => t.Estacionamento)
                .ThenInclude(e => e!.Cidade)
            .Include(t => t.Admin)
            .OrderBy(t => t.IdTrotinete)
            .ToListAsync();

        return View(trotinetes);
    }

    // GET: Trotinetes/Create
    public async Task<IActionResult> Create()
    {
        await CarregarEstacionamentosAsync();
        return View(new Trotinete { Estado = true, Bateria = 100 });
    }

    // POST: Trotinetes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Trotinete trotinete)
    {
        var adminAtual = await _userManager.GetUserAsync(User);
        trotinete.IdAdmin = adminAtual?.Id;

        ModelState.Remove(nameof(Trotinete.Estacionamento));
        ModelState.Remove(nameof(Trotinete.Admin));
        ModelState.Remove(nameof(Trotinete.Alugueres));

        if (trotinete.IdEstacionamento.HasValue)
        {
            var est = await _context.Estacionamentos
                .Include(e => e.Trotinetes)
                .FirstOrDefaultAsync(e => e.IdEstacionamento == trotinete.IdEstacionamento.Value);

            if (est != null && (est.Trotinetes?.Count ?? 0) >= est.Capacidade)
            {
                ModelState.AddModelError(nameof(Trotinete.IdEstacionamento), $"O estacionamento '{est.Nome}' já atingiu a capacidade máxima ({est.Capacidade} lugares).");
            }
        }

        if (ModelState.IsValid)
        {
            _context.Trotinetes.Add(trotinete);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Trotinete #{trotinete.IdTrotinete} registada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        await CarregarEstacionamentosAsync(trotinete.IdEstacionamento);
        return View(trotinete);
    }

    // GET: Trotinetes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var trotinete = await _context.Trotinetes.FindAsync(id);
        if (trotinete == null) return NotFound();

        await CarregarEstacionamentosAsync(trotinete.IdEstacionamento);
        return View(trotinete);
    }

    // POST: Trotinetes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Trotinete trotinete)
    {
        if (id != trotinete.IdTrotinete) return NotFound();

        ModelState.Remove(nameof(Trotinete.Estacionamento));
        ModelState.Remove(nameof(Trotinete.Admin));
        ModelState.Remove(nameof(Trotinete.Alugueres));

        var existente = await _context.Trotinetes.FindAsync(id);
        if (existente == null) return NotFound();

        if (trotinete.IdEstacionamento.HasValue && trotinete.IdEstacionamento != existente.IdEstacionamento)
        {
            var est = await _context.Estacionamentos
                .Include(e => e.Trotinetes)
                .FirstOrDefaultAsync(e => e.IdEstacionamento == trotinete.IdEstacionamento.Value);

            if (est != null && (est.Trotinetes?.Count ?? 0) >= est.Capacidade)
            {
                ModelState.AddModelError(nameof(Trotinete.IdEstacionamento), $"O estacionamento '{est.Nome}' já está cheio.");
            }
        }

        if (ModelState.IsValid)
        {
            existente.Estado = trotinete.Estado;
            existente.Bateria = trotinete.Bateria;
            existente.IdEstacionamento = trotinete.IdEstacionamento;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Trotinete #{existente.IdTrotinete} atualizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        await CarregarEstacionamentosAsync(trotinete.IdEstacionamento);
        return View(trotinete);
    }

    // POST: Trotinetes/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var trotinete = await _context.Trotinetes
            .Include(t => t.Alugueres)
            .FirstOrDefaultAsync(t => t.IdTrotinete == id);

        if (trotinete == null) return NotFound();

        if (trotinete.Alugueres != null && trotinete.Alugueres.Any())
        {
            TempData["Erro"] = $"Não é possível eliminar a trotinete #{trotinete.IdTrotinete} porque possui histórico de viagens (desative-a em Editar).";
            return RedirectToAction(nameof(Index));
        }

        _context.Trotinetes.Remove(trotinete);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Trotinete #{trotinete.IdTrotinete} eliminada.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarEstacionamentosAsync(int? selecionado = null)
    {
        var lista = await _context.Estacionamentos
            .Include(e => e.Cidade)
            .Include(e => e.Trotinetes)
            .OrderBy(e => e.Cidade!.Nome)
            .ThenBy(e => e.Nome)
            .Select(e => new
            {
                e.IdEstacionamento,
                Descricao = $"{e.Cidade!.Nome} - {e.Nome} ({(e.Trotinetes != null ? e.Trotinetes.Count : 0)}/{e.Capacidade})"
            })
            .ToListAsync();

        ViewBag.Estacionamentos = new SelectList(lista, "IdEstacionamento", "Descricao", selecionado);
    }
}