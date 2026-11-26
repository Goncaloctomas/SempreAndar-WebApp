using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Cidade
{
    [Key]
    public int IdCidade { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    public bool Estado { get; set; } = true;

    [Required]
    public int IdPais { get; set; }
    [ForeignKey("IdPais")]
    public Pais? Pais { get; set; }

    public string? IdAdmin { get; set; }
    [ForeignKey("IdAdmin")]
    public ApplicationUser? Admin { get; set; }

    public ICollection<Estacionamento> Estacionamentos { get; set; } = new List<Estacionamento>();
    public ICollection<ApplicationUser> Utilizadores { get; set; } = new List<ApplicationUser>();
}