using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class ResultatsAnalysesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.ResultatsAnalyses
            .Include(r => r.Echantillon).ThenInclude(e => e!.Eleveur)
            .OrderByDescending(r => r.DateValidation)
            .ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var r = await db.ResultatsAnalyses
            .Include(x => x.Echantillon).ThenInclude(e => e!.Eleveur).ThenInclude(el => el!.Laiterie)
            .FirstOrDefaultAsync(x => x.IdResultat == id);
        if (r == null) return NotFound();
        return View(r);
    }

    public async Task<IActionResult> Create()
    {
        var echantillonsSansResultat = await db.Echantillons
            .Where(e => e.ResultatAnalyse == null)
            .ToListAsync();
        ViewBag.Echantillons = new SelectList(echantillonsSansResultat, "IdEchantillon", "CodeBarresAnonyme");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ResultatAnalyse resultat)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(resultat);
        }
        db.ResultatsAnalyses.Add(resultat);

        var echantillon = await db.Echantillons.FindAsync(resultat.IdEchantillon);
        if (echantillon != null) echantillon.StatutAnalyse = "Validé";

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var resultat = await db.ResultatsAnalyses.FindAsync(id);
        if (resultat == null) return NotFound();
        ViewBag.Echantillons = new SelectList(await db.Echantillons.ToListAsync(), "IdEchantillon", "CodeBarresAnonyme", resultat.IdEchantillon);
        return View(resultat);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ResultatAnalyse resultat)
    {
        if (id != resultat.IdResultat) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(resultat);
        }
        db.Update(resultat);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.ResultatsAnalyses.Include(x => x.Echantillon).FirstOrDefaultAsync(x => x.IdResultat == id);
        if (r == null) return NotFound();
        return View(r);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var r = await db.ResultatsAnalyses.FindAsync(id);
        if (r != null) db.ResultatsAnalyses.Remove(r);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
