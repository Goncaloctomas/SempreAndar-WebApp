using Class08.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Class08.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Perfil> Perfils { get; set; }
    public DbSet<Pais> Paises { get; set; }
    public DbSet<Cidade> Cidades { get; set; }
    public DbSet<Estacionamento> Estacionamentos { get; set; }
    public DbSet<Trotinete> Trotinetes { get; set; }
    public DbSet<Alugar> Alugueres { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Alugar>()
            .HasOne(a => a.EstLevantamento)
            .WithMany()
            .HasForeignKey(a => a.IdEstLevantamento)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Alugar>()
            .HasOne(a => a.EstDeposito)
            .WithMany()
            .HasForeignKey(a => a.IdEstDeposito)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Alugar>()
            .HasOne(a => a.Utilizador)
            .WithMany(u => u.Alugueres)
            .HasForeignKey(a => a.IdUtilizador)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Cidade>()
            .HasOne(c => c.Pais)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.IdPais)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Estacionamento>()
            .HasOne(e => e.Cidade)
            .WithMany(c => c.Estacionamentos)
            .HasForeignKey(e => e.IdCidade)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Cidade)
            .WithMany(c => c.Utilizadores)
            .HasForeignKey(u => u.IdCidade)
            .OnDelete(DeleteBehavior.Restrict);
    }
}