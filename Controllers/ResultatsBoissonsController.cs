using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class ResultatsBoissonsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.ResultatsBoissons
            .Include(r => r.Echantillon).ThenInclude(e => e!.Client)
            .OrderByDescending(r => r.DateValidation)
            .ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var r = await db.ResultatsBoissons
            .Include(x => x.Echantillon).ThenInclude(e => e!.Client)
            .FirstOrDefaultAsync(x => x.IdResBoisson == id);
        if (r == null) return NotFound();
        return View(r);
    }

    public async Task<IActionResult> Create()
    {
        var sans = await db.Echantillons
            .Where(e => e.Filiere == "Boisson" && e.ResultatBoisson == null)
            .ToListAsync();
        ViewBag.Echantillons = new SelectList(sans, "IdEchantillon", "CodeBarresAnonyme");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ResultatBoisson r)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Boisson").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(r);
        }
        db.ResultatsBoissons.Add(r);
        var e = await db.Echantillons.FindAsync(r.IdEchantillon);
        if (e != null) e.StatutAnalyse = "Validé";
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var r = await db.ResultatsBoissons.FindAsync(id);
        if (r == null) return NotFound();
        ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Boisson").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme", r.IdEchantillon);
        return View(r);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ResultatBoisson r)
    {
        if (id != r.IdResBoisson) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Echantillons = new SelectList(await db.Echantillons.Where(e => e.Filiere == "Boisson").ToListAsync(), "IdEchantillon", "CodeBarresAnonyme");
            return View(r);
        }
        db.Update(r);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.ResultatsBoissons.Include(x => x.Echantillon).FirstOrDefaultAsync(x => x.IdResBoisson == id);
        if (r == null) return NotFound();
        return View(r);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var r = await db.ResultatsBoissons.FindAsync(id);
        if (r != null) db.ResultatsBoissons.Remove(r);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
