using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class ResultatsSanteAnimaleController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.ResultatsSanteAnimale
            .Include(r => r.Echantillon).ThenInclude(e => e!.Client)
            .OrderByDescending(r => r.DateValidation)
            .ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var r = await db.ResultatsSanteAnimale
            .Include(x => x.Echantillon).ThenInclude(e => e!.Client)
            .FirstOrDefaultAsync(x => x.IdResSante == id);
        if (r == null) return NotFound();
        return View(r);
    }

    public async Task<IActionResult> Create()
    {
        var sans = await db.Echantillons
            .Where(e => e.Filiere == "Sante Animale" && e.ResultatSanteAnimale == null)
            .ToListAsync();
        ViewBag.Echantillons = new SelectList(sans, "IdEchantillon", "CodeBarresAnonyme");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ResultatSanteAnimale r)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Sante Animale").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(r);
        }
        db.ResultatsSanteAnimale.Add(r);
        var e = await db.Echantillons.FindAsync(r.IdEchantillon);
        if (e != null) e.StatutAnalyse = "Validé";
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var r = await db.ResultatsSanteAnimale.FindAsync(id);
        if (r == null) return NotFound();
        ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Sante Animale").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme", r.IdEchantillon);
        return View(r);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ResultatSanteAnimale r)
    {
        if (id != r.IdResSante) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Sante Animale").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(r);
        }
        db.Update(r);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.ResultatsSanteAnimale.Include(x => x.Echantillon).FirstOrDefaultAsync(x => x.IdResSante == id);
        if (r == null) return NotFound();
        return View(r);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var r = await db.ResultatsSanteAnimale.FindAsync(id);
        if (r != null) db.ResultatsSanteAnimale.Remove(r);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
