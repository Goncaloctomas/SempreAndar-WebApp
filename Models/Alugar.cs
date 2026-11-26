using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Alugar
{
    [Key]
    public int IdAlugar { get; set; }

    [Required]
    public DateTime DataHoraLevantamento { get; set; } = DateTime.Now;

    public DateTime? DataHoraEntrega { get; set; }

    [Range(0, 100)]
    public int Bateria { get; set; }

    public string? FotoEntrega { get; set; }

    [Required]
    public string IdUtilizador { get; set; } = string.Empty;
    [ForeignKey("IdUtilizador")]
    public ApplicationUser? Utilizador { get; set; }

    [Required]
    public int IdTrotinete { get; set; }
    [ForeignKey("IdTrotinete")]
    public Trotinete? Trotinete { get; set; }

    [Required]
    public int IdEstLevantamento { get; set; }
    [ForeignKey("IdEstLevantamento")]
    public Estacionamento? EstLevantamento { get; set; }

    public int? IdEstDeposito { get; set; }
    [ForeignKey("IdEstDeposito")]
    public Estacionamento? EstDeposito { get; set; }
}