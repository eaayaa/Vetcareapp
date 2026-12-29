using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class AnimauxController : Controller
{
    private readonly VetCareDbContext _context;
    public AnimauxController(VetCareDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? recherche, string? espece)
    {
        var query = _context.Animaux.Include(a => a.Proprietaire).AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var r = recherche.Trim();
            query = query.Where(a => a.Nom.Contains(r) || (a.NumeroPuce != null && a.NumeroPuce.Contains(r)));
        }
        if (!string.IsNullOrWhiteSpace(espece))
            query = query.Where(a => a.Espece == espece);

        ViewBag.Recherche = recherche;
        ViewBag.Espece = espece;
        ViewBag.Especes = new SelectList(await _context.Animaux.Select(a => a.Espece).Distinct().OrderBy(e => e).ToListAsync(), espece);

        return View(await query.OrderBy(a => a.Nom).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var animal = await _context.Animaux
            .Include(a => a.Proprietaire)
            .Include(a => a.Consultations).ThenInclude(c => c.Veterinaire)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (animal == null) return NotFound();
        animal.Consultations = animal.Consultations.OrderByDescending(c => c.DateHeure).ToList();
        return View(animal);
    }

    private async Task LoadProprietaires(int? selected = null) =>
        ViewBag.ProprietaireId = new SelectList(
            await _context.Proprietaires.OrderBy(p => p.Nom).Select(p => new { p.Id, Label = p.Prenom + " " + p.Nom }).ToListAsync(),
            "Id", "Label", selected);

    public async Task<IActionResult> Create()
    {
        await LoadProprietaires();
        return View(new Animal());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Espece,Race,DateNaissance,PoidsKg,NumeroPuce,ProprietaireId")] Animal animal)
    {
        if (string.IsNullOrWhiteSpace(animal.NumeroPuce)) animal.NumeroPuce = null;
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(Animal.NumeroPuce), "Ce numéro de puce est déjà utilisé.");
            }
        }
        await LoadProprietaires(animal.ProprietaireId);
        return View(animal);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var animal = await _context.Animaux.FindAsync(id);
        if (animal == null) return NotFound();
        await LoadProprietaires(animal.ProprietaireId);
        return View(animal);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Espece,Race,DateNaissance,PoidsKg,NumeroPuce,ProprietaireId")] Animal animal)
    {
        if (id != animal.Id) return NotFound();
        if (string.IsNullOrWhiteSpace(animal.NumeroPuce)) animal.NumeroPuce = null;
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(Animal.NumeroPuce), "Ce numéro de puce est déjà utilisé.");
            }
        }
        await LoadProprietaires(animal.ProprietaireId);
        return View(animal);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var animal = await _context.Animaux.Include(a => a.Proprietaire).FirstOrDefaultAsync(a => a.Id == id);
        return animal == null ? NotFound() : View(animal);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var animal = await _context.Animaux.Include(a => a.Proprietaire).FirstOrDefaultAsync(a => a.Id == id);
        if (animal == null) return RedirectToAction(nameof(Index));
        try
        {
            _context.Animaux.Remove(animal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            _context.Entry(animal).State = EntityState.Unchanged;
            ViewBag.ErreurSuppression = "Suppression impossible : cet animal possède un historique de consultations.";
            return View(animal);
        }
    }
}
