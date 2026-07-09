using ErpAsp.Data;
using ErpAsp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Controllers;

public class ClientsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? filiere)
    {
        ViewBag.Filiere = filiere;
        var q = db.Clients.Include(c => c.Echantillons).AsQueryable();
        return View(await q.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var client = await db.Clients.Include(c => c.Echantillons).FirstOrDefaultAsync(c => c.IdClient == id);
        if (client == null) return NotFound();
        return View(client);
    }

    public IActionResult Create(string? filiere)
    {
        ViewBag.Filiere = filiere;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid) return View(client);
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = await db.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Client client)
    {
        if (id != client.IdClient) return BadRequest();
        if (!ModelState.IsValid) return View(client);
        db.Update(client);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var client = await db.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = await db.Clients.FindAsync(id);
        if (client != null) db.Clients.Remove(client);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
