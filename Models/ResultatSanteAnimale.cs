using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class ResultatSanteAnimale
{
    public int IdResSante { get; set; }

    [Display(Name = "Échantillon")]
    public int IdEchantillon { get; set; }
    public Echantillon? Echantillon { get; set; }

    [MaxLength(30)]
    [Display(Name = "Espèce cible")]
    public string? EspeceCible { get; set; } = "Bovin";

    [MaxLength(100)]
    [Display(Name = "Recherche pathogène")]
    public string? RecherchePathogene { get; set; }

    [MaxLength(50)]
    [Display(Name = "Méthode d'analyse")]
    public string? MethodeAnalyse { get; set; }

    [Display(Name = "Index sérologique")]
    public decimal? ValeurIndexSerologique { get; set; }

    [MaxLength(20)]
    [Display(Name = "Interprétation")]
    public string? InterpretationBiologiste { get; set; }

    [Display(Name = "Date validation")]
    public DateTime? DateValidation { get; set; }
}
