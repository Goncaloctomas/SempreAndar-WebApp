using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Class08.Models;
using Microsoft.AspNetCore.Identity;

namespace Class08.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [DataType(DataType.Date)]
    public DateTime? Birthday { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    // Campos específicos de Utilizador (Cliente) - ficam null se for Admin
    public int? IdCidade { get; set; }

    [ForeignKey("IdCidade")]
    public Cidade? Cidade { get; set; }

    // Campos específicos de Administrador - ficam null se for Client
    public DateTime? DataCriacao { get; set; }

    public string? IdCriador { get; set; }

    [ForeignKey("IdCriador")]
    public ApplicationUser? Criador { get; set; }

    // Navegação para os alugueres do utilizador
    public ICollection<Alugar> Alugueres { get; set; } = new List<Alugar>();
}