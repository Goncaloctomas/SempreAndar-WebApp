using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Cidade
{
    [Key]
    public int IdCidade { get; set; }

    [Required(ErrorMessage = "A tarifa base é obrigatória.")]
    [Range(0.01, 100.00, ErrorMessage = "O valor deve estar entre 0,01 € e 100,00 €.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Tarifa Base (€)")]
    public decimal PrecoBase { get; set; } = 1.00m;

    [Required(ErrorMessage = "O preço por minuto é obrigatório.")]
    [Range(0.01, 50.00, ErrorMessage = "O valor deve estar entre 0,01 € e 50,00 €.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Preço por Minuto (€/min)")]
    public decimal PrecoMinuto { get; set; } = 0.01m;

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