using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Trotinete
{
    [Key]
    public int IdTrotinete { get; set; }

    [Required]
    [Range(0, 100, ErrorMessage = "A bateria tem de estar entre 0 e 100%.")]
    public int Bateria { get; set; } = 100;

    public bool Estado { get; set; } = true;

    public int? IdEstacionamento { get; set; }
    [ForeignKey("IdEstacionamento")]
    public Estacionamento? Estacionamento { get; set; }

    public string? IdAdmin { get; set; }
    [ForeignKey("IdAdmin")]
    public ApplicationUser? Admin { get; set; }

    public ICollection<Alugar> Alugueres { get; set; } = new List<Alugar>();
}