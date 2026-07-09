using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class TourneesRamassageController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.TourneesRamassage.Include(t => t.Echantillons).OrderByDescending(t => t.DateTournee).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var tournee = await db.TourneesRamassage.Include(t => t.Echantillons).ThenInclude(e => e.Eleveur).FirstOrDefaultAsync(t => t.IdTournee == id);
        if (tournee == null) return NotFound();
        return View(tournee);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourneeRamassage tournee)
    {
        if (!ModelState.IsValid) return View(tournee);
        db.TourneesRamassage.Add(tournee);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tournee = await db.TourneesRamassage.FindAsync(id);
        if (tournee == null) return NotFound();
        return View(tournee);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TourneeRamassage tournee)
    {
        if (id != tournee.IdTournee) return BadRequest();
        if (!ModelState.IsValid) return View(tournee);
        db.Update(tournee);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var tournee = await db.TourneesRamassage.FindAsync(id);
        if (tournee == null) return NotFound();
        return View(tournee);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tournee = await db.TourneesRamassage.FindAsync(id);
        if (tournee != null) db.TourneesRamassage.Remove(tournee);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
