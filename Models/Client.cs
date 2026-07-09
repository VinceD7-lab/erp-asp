using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class Client
{
    public int IdClient { get; set; }

    [Required, MaxLength(100)]
    [Display(Name = "Nom / Raison sociale")]
    public string NomClient { get; set; } = "";

    [Required, MaxLength(30)]
    [Display(Name = "Type")]
    public string TypeClient { get; set; } = "";

    [MaxLength(200)]
    public string? Adresse { get; set; }

    [MaxLength(15)]
    public string? Telephone { get; set; }

    [MaxLength(100)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    public ICollection<Echantillon> Echantillons { get; set; } = [];
}
