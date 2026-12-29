using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ProprietairesController : Controller
{
    private readonly VetCareDbContext _context;
    public ProprietairesController(VetCareDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Proprietaires.OrderBy(x => x.Nom).ThenBy(x => x.Prenom).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var p = await _context.Proprietaires
            .Include(x => x.Animaux).ThenInclude(a => a.Consultations)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();
        ViewBag.TotalRegle = p.Animaux.SelectMany(a => a.Consultations)
            .Where(c => c.Statut == StatutConsultation.Terminee).Sum(c => c.MontantTotal);
        return View(p);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,Email,Adresse,DateInscription")] Proprietaire model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Enregistrement impossible : une valeur unique existe déjà (ex. matricule).");
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.Proprietaires.FindAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,Email,Adresse,DateInscription")] Proprietaire model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        try
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Proprietaires.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Modification impossible : une valeur unique existe déjà (ex. matricule).");
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.Proprietaires.FirstOrDefaultAsync(x => x.Id == id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Proprietaires.FindAsync(id);
        if (model == null) return RedirectToAction(nameof(Index));
        try
        {
            _context.Proprietaires.Remove(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            // La contrainte Restrict bloque la suppression
            _context.Entry(model).State = EntityState.Unchanged;
            ViewBag.ErreurSuppression = "Suppression impossible : cet enregistrement est lié à un historique (animaux ou consultations). Supprimez ou réaffectez d'abord les éléments liés.";
            return View(model);
        }
    }
}
