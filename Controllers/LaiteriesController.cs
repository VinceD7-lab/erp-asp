using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class LaiteriesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Laiteries.Include(l => l.Eleveurs).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var laiterie = await db.Laiteries.Include(l => l.Eleveurs).FirstOrDefaultAsync(l => l.IdLaiterie == id);
        if (laiterie == null) return NotFound();
        return View(laiterie);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Laiterie laiterie)
    {
        if (!ModelState.IsValid) return View(laiterie);
        db.Laiteries.Add(laiterie);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var laiterie = await db.Laiteries.FindAsync(id);
        if (laiterie == null) return NotFound();
        return View(laiterie);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Laiterie laiterie)
    {
        if (id != laiterie.IdLaiterie) return BadRequest();
        if (!ModelState.IsValid) return View(laiterie);
        db.Update(laiterie);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var laiterie = await db.Laiteries.FindAsync(id);
        if (laiterie == null) return NotFound();
        return View(laiterie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var laiterie = await db.Laiteries.FindAsync(id);
        if (laiterie != null) db.Laiteries.Remove(laiterie);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
