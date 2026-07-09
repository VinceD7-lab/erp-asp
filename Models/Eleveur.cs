using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class Eleveur
{
    public int IdEleveur { get; set; }

    [Required, MaxLength(20)]
    [Display(Name = "N° cheptel")]
    public string NumeroCheptel { get; set; } = "";

    [Required, MaxLength(100)]
    [Display(Name = "Nom exploitation")]
    public string NomExploitation { get; set; } = "";

    [Required, MaxLength(50)]
    [Display(Name = "Responsable")]
    public string NomResponsable { get; set; } = "";

    [Required, MaxLength(200)]
    public string Adresse { get; set; } = "";

    [MaxLength(15)]
    public string? Telephone { get; set; }

    [Display(Name = "Laiterie")]
    public int IdLaiterie { get; set; }
    public Laiterie? Laiterie { get; set; }

    public ICollection<Echantillon> Echantillons { get; set; } = [];
}
