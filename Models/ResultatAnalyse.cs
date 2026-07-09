using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class ResultatAnalyse
{
    public int IdResultat { get; set; }

    [Display(Name = "Échantillon")]
    public int IdEchantillon { get; set; }
    public Echantillon? Echantillon { get; set; }

    [Display(Name = "Taux butyreux (g/L)")]
    public decimal? TauxButyreux { get; set; }

    [Display(Name = "Taux protéique (g/L)")]
    public decimal? TauxProteique { get; set; }

    [Display(Name = "Cellules somatiques")]
    public int? CellulesSomatiques { get; set; }

    [Display(Name = "Germes totaux")]
    public int? GermesTotaux { get; set; }

    [MaxLength(1)]
    [Display(Name = "Inhibiteurs")]
    public string? PresenceInhibiteurs { get; set; }

    [Display(Name = "Point congélation (°C)")]
    public decimal? PointCongelation { get; set; }

    [Display(Name = "Date validation")]
    public DateTime? DateValidation { get; set; }
}
