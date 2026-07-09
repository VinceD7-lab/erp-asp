using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class Echantillon
{
    public int IdEchantillon { get; set; }

    [Required, MaxLength(50)]
    [Display(Name = "Code-barres")]
    public string CodeBarresAnonyme { get; set; } = "";

    [Required]
    [Display(Name = "Date prélèvement")]
    public DateTime DatePrelevement { get; set; }

    [Range(-10, 100)]
    [Display(Name = "Temp. réception (°C)")]
    public decimal? TemperatureReception { get; set; }

    [MaxLength(20)]
    [Display(Name = "Statut analyse")]
    public string StatutAnalyse { get; set; } = "En attente";

    [Required, MaxLength(30)]
    [Display(Name = "Filière")]
    public string Filiere { get; set; } = "Lait";

    // Lait uniquement (nullable pour les autres filières)
    [Display(Name = "Éleveur")]
    public int? IdEleveur { get; set; }
    public Eleveur? Eleveur { get; set; }

    [Display(Name = "Tournée")]
    public int? IdTournee { get; set; }
    public TourneeRamassage? TourneeRamassage { get; set; }

    // Autres filières (Boissons, Agronomie, Santé Animale)
    [Display(Name = "Client")]
    public int? IdClient { get; set; }
    public Client? Client { get; set; }

    // Résultats (1-à-1 selon filière)
    public ResultatAnalyse? ResultatAnalyse { get; set; }
    public ResultatBoisson? ResultatBoisson { get; set; }
    public ResultatAgronomie? ResultatAgronomie { get; set; }
    public ResultatSanteAnimale? ResultatSanteAnimale { get; set; }
}
