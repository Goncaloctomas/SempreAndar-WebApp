using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Data;

namespace Class08.Models;

public class Pais
{
    [Key]
    public int IdPais { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    public string? IdAdmin { get; set; }
    [ForeignKey("IdAdmin")]
    public ApplicationUser? Admin { get; set; }

    public ICollection<Cidade> Cidades { get; set; } = new List<Cidade>();
}