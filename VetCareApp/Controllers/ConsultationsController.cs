using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ConsultationsController : Controller
{
    private readonly VetCareDbContext _context;
    public ConsultationsController(VetCareDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Consultations
            .Include(c => c.Animal).ThenInclude(a => a.Proprietaire)
            .Include(c => c.Veterinaire)
            .OrderByDescending(c => c.DateHeure).ToListAsync());

    private async Task LoadLists(int? animalId = null, int? vetId = null)
    {
        ViewBag.AnimalId = new SelectList(
            await _context.Animaux.Include(a => a.Proprietaire).OrderBy(a => a.Nom)
                .Select(a => new { a.Id, Label = a.Nom + " (" + a.Espece + " – " + a.Proprietaire.Nom + ")" }).ToListAsync(),
            "Id", "Label", animalId);
        ViewBag.VeterinaireId = new SelectList(
            await _context.Veterinaires.OrderBy(v => v.Nom)
                .Select(v => new { v.Id, Label = "Dr " + v.Prenom + " " + v.Nom + " – " + v.Specialite }).ToListAsync(),
            "Id", "Label", vetId);
    }

    // 1. Planification
    public async Task<IActionResult> Create()
    {
        await LoadLists();
        var c = new Consultation { DateHeure = DateTime.Now.Date.AddDays(1).AddHours(9) };
        return View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AnimalId,VeterinaireId,DateHeure,Motif")] Consultation consultation)
    {
        if (!ModelState.IsValid)
        {
            await LoadLists(consultation.AnimalId, consultation.VeterinaireId);
            return View(consultation);
        }
        consultation.Statut = StatutConsultation.Planifiee; // statut initial forcé
        consultation.MontantTotal = 0;                       // coût initial forcé
        consultation.Diagnostic = null;
        consultation.Traitement = null;
        _context.Add(consultation);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Consultation planifiée.";
        return RedirectToAction(nameof(Index));
    }

    // 2. Clôture médicale
    public async Task<IActionResult> Cloturer(int? id)
    {
        if (id == null) return NotFound();
        var c = await _context.Consultations
            .Include(x => x.Animal).Include(x => x.Veterinaire)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Seule une consultation planifiée peut être clôturée.";
            return RedirectToAction(nameof(Index));
        }
        return View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cloturer(int id, [Bind("Id,Diagnostic,Traitement,MontantTotal")] Consultation model)
    {
        if (id != model.Id) return NotFound();
        var c = await _context.Consultations
            .Include(x => x.Animal).Include(x => x.Veterinaire)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();

        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Cette consultation est verrouillée et ne peut plus être modifiée.";
            return RedirectToAction(nameof(Index));
        }

        // Contrôles manuels
        if (string.IsNullOrWhiteSpace(model.Diagnostic))
            ModelState.AddModelError(nameof(Consultation.Diagnostic), "Le diagnostic est obligatoire.");
        if (string.IsNullOrWhiteSpace(model.Traitement))
            ModelState.AddModelError(nameof(Consultation.Traitement), "Le traitement prescrit est obligatoire.");
        if (model.MontantTotal < 0)
            ModelState.AddModelError(nameof(Consultation.MontantTotal), "Le coût doit être positif ou nul.");

        if (!ModelState.IsValid)
        {
            c.Diagnostic = model.Diagnostic;
            c.Traitement = model.Traitement;
            c.MontantTotal = model.MontantTotal;
            return View(c);
        }

        c.Diagnostic = model.Diagnostic!.Trim();
        c.Traitement = model.Traitement!.Trim();
        c.MontantTotal = model.MontantTotal;
        c.Statut = StatutConsultation.Terminee;
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Consultation clôturée et facturée.";
        return RedirectToAction(nameof(Index));
    }

    // 3. Annulation
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var c = await _context.Consultations.FindAsync(id);
        if (c == null) return NotFound();
        if (c.Statut != StatutConsultation.Planifiee)
        {
            TempData["Erreur"] = "Seule une consultation planifiée peut être annulée.";
            return RedirectToAction(nameof(Index));
        }
        c.Statut = StatutConsultation.Annulee;
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Consultation annulée.";
        return RedirectToAction(nameof(Index));
    }
}
