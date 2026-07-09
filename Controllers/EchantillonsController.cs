using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class EchantillonsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? filiere)
    {
        ViewBag.Filiere = filiere;
        var q = db.Echantillons
            .Include(e => e.Eleveur)
            .Include(e => e.Client)
            .Include(e => e.TourneeRamassage)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filiere))
            q = q.Where(e => e.Filiere == filiere);

        return View(await q.OrderByDescending(e => e.DatePrelevement).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var e = await db.Echantillons
            .Include(x => x.Eleveur).ThenInclude(el => el!.Laiterie)
            .Include(x => x.Client)
            .Include(x => x.TourneeRamassage)
            .Include(x => x.ResultatAnalyse)
            .Include(x => x.ResultatBoisson)
            .Include(x => x.ResultatAgronomie)
            .Include(x => x.ResultatSanteAnimale)
            .FirstOrDefaultAsync(x => x.IdEchantillon == id);
        if (e == null) return NotFound();
        return View(e);
    }

    public async Task<IActionResult> Create(string filiere = "Lait")
    {
        ViewBag.Filiere = filiere;
        ViewBag.Eleveurs = new SelectList(await db.Eleveurs.ToListAsync(), "IdEleveur", "NomExploitation");
        ViewBag.Tournees = new SelectList(await db.TourneesRamassage.ToListAsync(), "IdTournee", "NomChauffeur");
        ViewBag.Clients = new SelectList(await db.Clients.ToListAsync(), "IdClient", "NomClient");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Echantillon echantillon)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Filiere = echantillon.Filiere;
            ViewBag.Eleveurs = new SelectList(await db.Eleveurs.ToListAsync(), "IdEleveur", "NomExploitation");
            ViewBag.Tournees = new SelectList(await db.TourneesRamassage.ToListAsync(), "IdTournee", "NomChauffeur");
            ViewBag.Clients = new SelectList(await db.Clients.ToListAsync(), "IdClient", "NomClient");
            return View(echantillon);
        }
        db.Echantillons.Add(echantillon);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { filiere = echantillon.Filiere });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var echantillon = await db.Echantillons.FindAsync(id);
        if (echantillon == null) return NotFound();
        ViewBag.Eleveurs = new SelectList(await db.Eleveurs.ToListAsync(), "IdEleveur", "NomExploitation", echantillon.IdEleveur);
        ViewBag.Tournees = new SelectList(await db.TourneesRamassage.ToListAsync(), "IdTournee", "NomChauffeur", echantillon.IdTournee);
        ViewBag.Clients = new SelectList(await db.Clients.ToListAsync(), "IdClient", "NomClient", echantillon.IdClient);
        return View(echantillon);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Echantillon echantillon)
    {
        if (id != echantillon.IdEchantillon) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Eleveurs = new SelectList(await db.Eleveurs.ToListAsync(), "IdEleveur", "NomExploitation");
            ViewBag.Tournees = new SelectList(await db.TourneesRamassage.ToListAsync(), "IdTournee", "NomChauffeur");
            ViewBag.Clients = new SelectList(await db.Clients.ToListAsync(), "IdClient", "NomClient");
            return View(echantillon);
        }
        db.Update(echantillon);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { filiere = echantillon.Filiere });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var e = await db.Echantillons
            .Include(x => x.Eleveur)
            .Include(x => x.Client)
            .FirstOrDefaultAsync(x => x.IdEchantillon == id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var echantillon = await db.Echantillons.FindAsync(id);
        if (echantillon != null) db.Echantillons.Remove(echantillon);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
