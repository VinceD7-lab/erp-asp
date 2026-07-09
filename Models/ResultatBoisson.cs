using System.ComponentModel.DataAnnotations;

namespace ErpAsp.Models;

public class ResultatBoisson
{
    public int IdResBoisson { get; set; }

    [Display(Name = "Échantillon")]
    public int IdEchantillon { get; set; }
    public Echantillon? Echantillon { get; set; }

    [MaxLength(50)]
    [Display(Name = "Type de boisson")]
    public string? TypeBoisson { get; set; }

    [Display(Name = "Degré alcool (% Vol)")]
    public decimal? DegreAlcool { get; set; }

    [Display(Name = "Sucres résiduels (g/L)")]
    public decimal? TauxSucresResiduels { get; set; }

    [Display(Name = "Acidité totale (g/L)")]
    public decimal? AciditeTotale { get; set; }

    [Display(Name = "CO2 / Gazéification")]
    public decimal? PresenceCO2 { get; set; }

    [MaxLength(1)]
    [Display(Name = "Conformité étiquetage")]
    public string? ConformiteEtiquetage { get; set; }

    [Display(Name = "Date validation")]
    public DateTime? DateValidation { get; set; }
}
