using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class TourneeRamassage
{
    public int IdTournee { get; set; }

    [Required, MaxLength(50)]
    [Display(Name = "Chauffeur")]
    public string NomChauffeur { get; set; } = "";

    [MaxLength(15)]
    [Display(Name = "Immatriculation")]
    public string? ImmatriculationCamion { get; set; }

    [Required]
    [Display(Name = "Date tournée")]
    public DateOnly DateTournee { get; set; }

    [MaxLength(20)]
    [Display(Name = "Statut température")]
    public string? StatutTemperature { get; set; }

    public ICollection<Echantillon> Echantillons { get; set; } = [];
}
