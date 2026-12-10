using Class08.Data;
using Class08.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Class08.Controllers;

[Authorize]
public class AlugueresController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AlugueresController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // ==================== ÁREA DO CLIENTE ====================

    // GET: Alugueres/Iniciar?idEstacionamento=2
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Iniciar(int idEstacionamento)
    {
        var userId = _userManager.GetUserId(User);

        var jaTemAtivo = await _context.Alugueres
            .AnyAsync(a => a.IdUtilizador == userId && a.DataHoraEntrega == null);

        if (jaTemAtivo)
        {
            TempData["Erro"] = "Já tens uma viagem em curso. Termina-a antes de iniciar outra.";
            return RedirectToAction(nameof(Ativo));
        }

        var estacionamento = await _context.Estacionamentos
            .Include(e => e.Cidade)
            .Include(e => e.Trotinetes)
            .FirstOrDefaultAsync(e => e.IdEstacionamento == idEstacionamento);

        if (estacionamento == null) return NotFound();

        var disponiveis = estacionamento.Trotinetes?
            .Where(t => t.Estado)
            .OrderByDescending(t => t.Bateria)
            .ToList() ?? new List<Trotinete>();

        if (!disponiveis.Any())
        {
            TempData["Erro"] = $"O estacionamento '{estacionamento.Nome}' não tem trotinetes disponíveis neste momento.";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Estacionamento = estacionamento;
        return View(disponiveis);
    }

    // POST: Alugueres/ConfirmarInicio
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> ConfirmarInicio(int idEstacionamento, int idTrotinete)
    {
        var userId = _userManager.GetUserId(User)!;

        var jaTemAtivo = await _context.Alugueres
            .AnyAsync(a => a.IdUtilizador == userId && a.DataHoraEntrega == null);

        if (jaTemAtivo)
        {
            return RedirectToAction(nameof(Ativo));
        }

        var trotinete = await _context.Trotinetes
            .FirstOrDefaultAsync(t => t.IdTrotinete == idTrotinete && t.IdEstacionamento == idEstacionamento && t.Estado);

        if (trotinete == null)
        {
            TempData["Erro"] = "A trotinete selecionada já não está disponível.";
            return RedirectToAction("Index", "Home");
        }

        var aluguer = new Alugar
        {
            DataHoraLevantamento = DateTime.Now,
            Bateria = trotinete.Bateria,
            IdUtilizador = userId,
            IdTrotinete = trotinete.IdTrotinete,
            IdEstLevantamento = idEstacionamento
        };

        trotinete.Estado = false;
        trotinete.IdEstacionamento = null;

        _context.Alugueres.Add(aluguer);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Viagem iniciada com a trotinete #{trotinete.IdTrotinete}! Boa viagem.";
        return RedirectToAction(nameof(Ativo));
    }

    // GET: Alugueres/Ativo
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Ativo()
    {
        var userId = _userManager.GetUserId(User);

        var aluguerAtivo = await _context.Alugueres
            .Include(a => a.Trotinete)
            .Include(a => a.EstLevantamento)
                .ThenInclude(e => e!.Cidade)
            .FirstOrDefaultAsync(a => a.IdUtilizador == userId && a.DataHoraEntrega == null);

        if (aluguerAtivo == null)
        {
            TempData["Erro"] = "Não tens nenhuma viagem ativa neste momento.";
            return RedirectToAction("Index", "Home");
        }

        var estacionamentos = await _context.Estacionamentos
            .Include(e => e.Cidade)
            .Include(e => e.Trotinetes)
            .Where(e => e.Cidade!.Estado)
            .OrderBy(e => e.Cidade!.Nome)
            .ThenBy(e => e.Nome)
            .ToListAsync();

        var comVagas = estacionamentos
            .Where(e => (e.Trotinetes?.Count ?? 0) < e.Capacidade)
            .Select(e => new
            {
                e.IdEstacionamento,
                Descricao = $"{e.Cidade!.Nome} - {e.Nome} ({e.Capacidade - (e.Trotinetes?.Count ?? 0)} vagas livres)"
            })
            .ToList();

        ViewBag.EstacionamentosDestino = new SelectList(comVagas, "IdEstacionamento", "Descricao");
        return View(aluguerAtivo);
    }

    // POST: Alugueres/Terminar
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Terminar(int idAlugar, int idEstDeposito, int bateriaFinal, IFormFile? fotoEntrega)
    {
        var userId = _userManager.GetUserId(User);

        var aluguer = await _context.Alugueres
            .Include(a => a.Trotinete)
            .FirstOrDefaultAsync(a => a.IdAlugar == idAlugar && a.IdUtilizador == userId && a.DataHoraEntrega == null);

        if (aluguer == null) return NotFound();

        if (fotoEntrega == null || fotoEntrega.Length == 0)
        {
            TempData["Erro"] = "É obrigatório anexar uma fotografia da trotinete estacionada para terminar o aluguer.";
            return RedirectToAction(nameof(Ativo));
        }

        var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extensao = Path.GetExtension(fotoEntrega.FileName).ToLowerInvariant();
        if (!extensoesPermitidas.Contains(extensao))
        {
            TempData["Erro"] = "Formato de imagem inválido. Utiliza apenas JPG, PNG ou WEBP.";
            return RedirectToAction(nameof(Ativo));
        }

        var estDestino = await _context.Estacionamentos
            .Include(e => e.Trotinetes)
            .FirstOrDefaultAsync(e => e.IdEstacionamento == idEstDeposito);

        if (estDestino == null)
        {
            TempData["Erro"] = "Estacionamento de destino inválido.";
            return RedirectToAction(nameof(Ativo));
        }

        if ((estDestino.Trotinetes?.Count ?? 0) >= estDestino.Capacidade)
        {
            TempData["Erro"] = $"O estacionamento '{estDestino.Nome}' está cheio. Escolhe outro ponto de entrega.";
            return RedirectToAction(nameof(Ativo));
        }

        var pastaUploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "entregas");
        Directory.CreateDirectory(pastaUploads);

        var nomeFicheiro = $"entrega_{aluguer.IdAlugar}_{Guid.NewGuid():N}{extensao}";
        var caminhoCompleto = Path.Combine(pastaUploads, nomeFicheiro);

        using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
        {
            await fotoEntrega.CopyToAsync(stream);
        }

        aluguer.DataHoraEntrega = DateTime.Now;
        aluguer.IdEstDeposito = idEstDeposito;
        aluguer.Bateria = Math.Clamp(bateriaFinal, 0, 100);
        aluguer.FotoEntrega = $"/uploads/entregas/{nomeFicheiro}";

        if (aluguer.Trotinete != null)
        {
            aluguer.Trotinete.Bateria = aluguer.Bateria;
            aluguer.Trotinete.IdEstacionamento = idEstDeposito;
            aluguer.Trotinete.Estado = aluguer.Bateria > 10;
        }

        await _context.SaveChangesAsync();

        var minutos = Math.Max(1, (int)Math.Ceiling((aluguer.DataHoraEntrega.Value - aluguer.DataHoraLevantamento).TotalMinutes));
        var custo = (1.00m + (minutos * 0.15m)).ToString("F2");

        TempData["Sucesso"] = $"Viagem concluída em '{estDestino.Nome}' ({minutos} min — Total estimado: {custo} €).";
        return RedirectToAction(nameof(Historico));
    }

    // GET: Alugueres/Historico
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Historico()
    {
        var userId = _userManager.GetUserId(User);

        var viagens = await _context.Alugueres
            .Include(a => a.Trotinete)
            .Include(a => a.EstLevantamento)
            .Include(a => a.EstDeposito)
            .Where(a => a.IdUtilizador == userId)
            .OrderByDescending(a => a.DataHoraLevantamento)
            .ToListAsync();

        return View(viagens);
    }

    // ==================== ÁREA DO ADMINISTRADOR (BACKOFFICE) ====================

    // GET: Alugueres/Gerir?filtroEstado=ativos
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Gerir(string? filtroEstado)
    {
        var query = _context.Alugueres
            .Include(a => a.Utilizador)
            .Include(a => a.Trotinete)
            .Include(a => a.EstLevantamento)
                .ThenInclude(e => e!.Cidade)
            .Include(a => a.EstDeposito)
            .AsQueryable();

        if (filtroEstado == "ativos")
        {
            query = query.Where(a => a.DataHoraEntrega == null);
        }
        else if (filtroEstado == "concluidos")
        {
            query = query.Where(a => a.DataHoraEntrega != null);
        }

        var alugueres = await query
            .OrderByDescending(a => a.DataHoraLevantamento)
            .ToListAsync();

        ViewBag.FiltroEstado = filtroEstado ?? "todos";
        return View(alugueres);
    }

    // POST: Alugueres/ForcarEncerramento
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ForcarEncerramento(int idAlugar)
    {
        var aluguer = await _context.Alugueres
            .Include(a => a.Trotinete)
            .FirstOrDefaultAsync(a => a.IdAlugar == idAlugar && a.DataHoraEntrega == null);

        if (aluguer == null) return NotFound();

        // Devolver ao estacionamento de origem se tiver vaga, ou ao primeiro estacionamento disponível
        var estDestino = await _context.Estacionamentos
            .Include(e => e.Trotinetes)
            .FirstOrDefaultAsync(e => e.IdEstacionamento == aluguer.IdEstLevantamento && (e.Trotinetes!.Count < e.Capacidade))
            ?? await _context.Estacionamentos
                .Include(e => e.Trotinetes)
                .FirstOrDefaultAsync(e => e.Trotinetes!.Count < e.Capacidade);

        aluguer.DataHoraEntrega = DateTime.Now;
        aluguer.IdEstDeposito = estDestino?.IdEstacionamento ?? aluguer.IdEstLevantamento;

        if (aluguer.Trotinete != null)
        {
            aluguer.Trotinete.IdEstacionamento = aluguer.IdEstDeposito;
            aluguer.Trotinete.Estado = aluguer.Trotinete.Bateria > 10;
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Aluguer #{aluguer.IdAlugar} encerrado administrativamente e trotinete #{aluguer.IdTrotinete} recolhida.";
        return RedirectToAction(nameof(Gerir));
    }
}