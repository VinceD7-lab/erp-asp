using System.Diagnostics;
using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Lait
        ViewBag.NbLaiteries = await db.Laiteries.CountAsync();
        ViewBag.NbEleveurs = await db.Eleveurs.CountAsync();
        ViewBag.NbTournees = await db.TourneesRamassage.CountAsync();
        ViewBag.NbEchantillonsLait = await db.Echantillons.CountAsync(e => e.Filiere == "Lait");
        ViewBag.NbLaitEnAttente = await db.Echantillons.CountAsync(e => e.Filiere == "Lait" && e.StatutAnalyse == "En attente");
        ViewBag.NbAlertesInhibiteurs = await db.ResultatsAnalyses.CountAsync(r => r.PresenceInhibiteurs == "Y");

        // Boissons
        ViewBag.NbEchantillonsBoissons = await db.Echantillons.CountAsync(e => e.Filiere == "Boisson");
        ViewBag.NbBoissonsEnAttente = await db.Echantillons.CountAsync(e => e.Filiere == "Boisson" && e.StatutAnalyse == "En attente");
        ViewBag.NbNonConformes = await db.ResultatsBoissons.CountAsync(r => r.ConformiteEtiquetage == "N");

        // Agronomie
        ViewBag.NbEchantillonsAgro = await db.Echantillons.CountAsync(e => e.Filiere == "Agronomie");
        ViewBag.NbAgroEnAttente = await db.Echantillons.CountAsync(e => e.Filiere == "Agronomie" && e.StatutAnalyse == "En attente");

        // Santé Animale
        ViewBag.NbEchantillonsSante = await db.Echantillons.CountAsync(e => e.Filiere == "Sante Animale");
        ViewBag.NbSanteEnAttente = await db.Echantillons.CountAsync(e => e.Filiere == "Sante Animale" && e.StatutAnalyse == "En attente");
        ViewBag.NbPositifs = await db.ResultatsSanteAnimale.CountAsync(r => r.InterpretationBiologiste == "Positif");

        // Derniers échantillons (toutes filières)
        var derniers = await db.Echantillons
            .Include(e => e.Eleveur)
            .Include(e => e.Client)
            .Include(e => e.TourneeRamassage)
            .Include(e => e.ResultatAnalyse)
            .Include(e => e.ResultatBoisson)
            .Include(e => e.ResultatSanteAnimale)
            .OrderByDescending(e => e.DatePrelevement)
            .Take(12)
            .ToListAsync();

        return View(derniers);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
