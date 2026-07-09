using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class Laiterie
{
    public int IdLaiterie { get; set; }

    [Required, MaxLength(100)]
    [Display(Name = "Raison sociale")]
    public string RaisonSociale { get; set; } = "";

    [Required, MaxLength(20)]
    [Display(Name = "Code d'agréage")]
    public string CodeAgreage { get; set; } = "";

    [MaxLength(200)]
    public string? Adresse { get; set; }

    [MaxLength(100)]
    [Display(Name = "Email contact")]
    public string? EmailContact { get; set; }

    public ICollection<Eleveur> Eleveurs { get; set; } = [];
}
