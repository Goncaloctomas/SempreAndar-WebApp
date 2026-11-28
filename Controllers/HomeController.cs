using Class08.Data;
using Class08.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Class08.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int? idCidade)
        {
            // Se o utilizador estiver autenticado e não escolheu filtro manual, usar a cidade do seu perfil
            if (!idCidade.HasValue && User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.IdCidade != null)
                {
                    idCidade = user.IdCidade;
                }
            }

            var cidadesAtivas = await _context.Cidades
                .Include(c => c.Pais)
                .Where(c => c.Estado)
                .OrderBy(c => c.Nome)
                .Select(c => new
                {
                    c.IdCidade,
                    Descricao = $"{c.Nome} ({c.Pais!.Nome})"
                })
                .ToListAsync();

            ViewBag.Cidades = new SelectList(cidadesAtivas, "IdCidade", "Descricao", idCidade);
            ViewBag.CidadeSelecionada = idCidade;

            var queryEstacionamentos = _context.Estacionamentos
                .Include(e => e.Cidade)
                .Include(e => e.Trotinetes)
                .Where(e => e.Cidade!.Estado)
                .AsQueryable();

            if (idCidade.HasValue)
            {
                queryEstacionamentos = queryEstacionamentos.Where(e => e.IdCidade == idCidade.Value);
            }

            var estacionamentos = await queryEstacionamentos
                .OrderBy(e => e.Nome)
                .ToListAsync();

            // Verificar se o cliente atual tem um aluguer em curso (DataHoraEntrega == null)
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                var aluguerAtivo = await _context.Alugueres
                    .Include(a => a.Trotinete)
                    .Include(a => a.EstLevantamento)
                    .FirstOrDefaultAsync(a => a.IdUtilizador == userId && a.DataHoraEntrega == null);

                ViewBag.AluguerAtivo = aluguerAtivo;
            }

            return View(estacionamentos);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult OnlyAdmins()
        {
            return View();
        }

        [Authorize(Roles = "Client")]
        public IActionResult OnlyClients()
        {
            return View();
        }

        [Authorize(Roles = "Admin, Client")]
        public IActionResult OnlyAdminsAndClients()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}