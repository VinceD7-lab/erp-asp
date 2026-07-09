using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class EleveursController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Eleveurs.Include(e => e.Laiterie).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var eleveur = await db.Eleveurs.Include(e => e.Laiterie).Include(e => e.Echantillons).FirstOrDefaultAsync(e => e.IdEleveur == id);
        if (eleveur == null) return NotFound();
        return View(eleveur);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Laiteries = new SelectList(await db.Laiteries.ToListAsync(), "IdLaiterie", "RaisonSociale");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Eleveur eleveur)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Laiteries = new SelectList(await db.Laiteries.ToListAsync(), "IdLaiterie", "RaisonSociale");
            return View(eleveur);
        }
        db.Eleveurs.Add(eleveur);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var eleveur = await db.Eleveurs.FindAsync(id);
        if (eleveur == null) return NotFound();
        ViewBag.Laiteries = new SelectList(await db.Laiteries.ToListAsync(), "IdLaiterie", "RaisonSociale", eleveur.IdLaiterie);
        return View(eleveur);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Eleveur eleveur)
    {
        if (id != eleveur.IdEleveur) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Laiteries = new SelectList(await db.Laiteries.ToListAsync(), "IdLaiterie", "RaisonSociale", eleveur.IdLaiterie);
            return View(eleveur);
        }
        db.Update(eleveur);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var eleveur = await db.Eleveurs.Include(e => e.Laiterie).FirstOrDefaultAsync(e => e.IdEleveur == id);
        if (eleveur == null) return NotFound();
        return View(eleveur);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var eleveur = await db.Eleveurs.FindAsync(id);
        if (eleveur != null) db.Eleveurs.Remove(eleveur);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
