using Class08.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Class08.Data;

public static class SeedRoles
{
    public static async Task Seed(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // 1. Criar Roles (caso ainda não existam)
        string[] roleNames = { "Admin", "Client" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Criar Administrador Inicial (ID_criador = null)
        string adminEmail = "admin@trotinetes.pt";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Nome = "Administrador Principal",
                EmailConfirmed = true, // Confirmado para entrar logo
                DataCriacao = DateTime.Now,
                IdCriador = null
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 3. Criar País e Cidade iniciais (para haver opções no registo e no mapa)
        // 3. Criar País e Cidade iniciais (para haver opções no registo e no mapa)
        var adminNaBd = await userManager.FindByEmailAsync(adminEmail);
        if (adminNaBd != null && !await context.Paises.AnyAsync())
        {
            var portugal = new Pais
            {
                Nome = "Portugal",
                IdAdmin = adminNaBd.Id
            };
            context.Paises.Add(portugal);
            await context.SaveChangesAsync();

            var vilaReal = new Cidade
            {
                Nome = "Vila Real",
                Estado = true,
                IdPais = portugal.IdPais,
                IdAdmin = adminNaBd.Id
            };
            context.Cidades.Add(vilaReal);
            await context.SaveChangesAsync();
        }

        if (!await context.Paises.AnyAsync())
        {
            var portugal = new Pais
            {
                Nome = "Portugal",
                IdAdmin = adminUser.Id
            };
            context.Paises.Add(portugal);
            await context.SaveChangesAsync();

            var vilaReal = new Cidade
            {
                Nome = "Vila Real",
                Estado = true,
                IdPais = portugal.IdPais,
                IdAdmin = adminUser.Id
            };
            context.Cidades.Add(vilaReal);
            await context.SaveChangesAsync();
        }
    }
}