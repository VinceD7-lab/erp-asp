using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class ResultatAgronomie
{
    public int IdResAgro { get; set; }

    [Display(Name = "Échantillon")]
    public int IdEchantillon { get; set; }
    public Echantillon? Echantillon { get; set; }

    [MaxLength(50)]
    [Display(Name = "Type de support")]
    public string? TypeSupport { get; set; }

    [Display(Name = "pH sol")]
    public decimal? PhSol { get; set; }

    [Display(Name = "Matière organique (%)")]
    public decimal? MatiereOrganique { get; set; }

    [Display(Name = "Reliquat azote N (kg/ha)")]
    public decimal? ReliquatAzoteN { get; set; }

    [Display(Name = "Phosphore P2O5")]
    public decimal? PhosphoreP2O5 { get; set; }

    [Display(Name = "Potassium K2O")]
    public decimal? PotassiumK2O { get; set; }

    [Display(Name = "Valeur UCL fourrage")]
    public decimal? ValeurUclFourrage { get; set; }

    [Display(Name = "Date validation")]
    public DateTime? DateValidation { get; set; }
}
