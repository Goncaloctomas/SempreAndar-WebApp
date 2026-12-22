using Class08.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Class08.Controllers;

[Authorize(Roles = "Admin")]
public class AdminsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public AdminsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // GET: Admins
    public async Task<IActionResult> Index()
    {
        var admins = await _userManager.GetUsersInRoleAsync("Admin");
        var adminIds = admins.Select(a => a.Id).ToList();

        var adminsComCriador = await _context.Users
            .Include(u => u.Criador)
            .Where(u => adminIds.Contains(u.Id))
            .OrderByDescending(u => u.DataCriacao)
            .ToListAsync();

        return View(adminsComCriador);
    }

    // GET: Admins/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Admins/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string nome, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Preenche todos os campos obrigatórios.");
            return View();
        }

        var adminAtual = await _userManager.GetUserAsync(User);

        var novoAdmin = new ApplicationUser
        {
            UserName = email.Trim(),
            Email = email.Trim(),
            Nome = nome.Trim(),
            EmailConfirmed = true,
            IdCriador = adminAtual?.Id,
            DataCriacao = DateTime.Now
        };

        var resultado = await _userManager.CreateAsync(novoAdmin, password);

        if (resultado.Succeeded)
        {
            await _userManager.AddToRoleAsync(novoAdmin, "Admin");
            TempData["Sucesso"] = $"Administrador '{novoAdmin.Nome}' criado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        foreach (var erro in resultado.Errors)
        {
            ModelState.AddModelError("", erro.Description);
        }

        return View();
    }
}