using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Estacionamento
{
    [Key]
    public int IdEstacionamento { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [Range(1, 500, ErrorMessage = "A capacidade tem de ser superior a 0.")]
    public int Capacidade { get; set; }

    [Range(0, 500)]
    public int NAtual { get; set; } = 0;

    [Required]
    public double Latitude { get; set; }

    [Required]
    public double Longitude { get; set; }

    public bool Estado { get; set; } = true;

    [Required]
    public int IdCidade { get; set; }
    [ForeignKey("IdCidade")]
    public Cidade? Cidade { get; set; }

    public string? IdAdmin { get; set; }
    [ForeignKey("IdAdmin")]
    public ApplicationUser? Admin { get; set; }

    public ICollection<Trotinete> Trotinetes { get; set; } = new List<Trotinete>();
}