using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class HomeController : Controller
{
    private readonly VetCareDbContext _context;
    public HomeController(VetCareDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var debutMois = new DateTime(today.Year, today.Month, 1);
        var debutMoisSuivant = debutMois.AddMonths(1);

        ViewBag.NbProprietaires = await _context.Proprietaires.CountAsync();
        ViewBag.NbVeterinaires = await _context.Veterinaires.CountAsync();
        ViewBag.NbAnimaux = await _context.Animaux.CountAsync();
        ViewBag.ChiffreAffaires = await _context.Consultations
            .Where(c => c.Statut == StatutConsultation.Terminee
                        && c.DateHeure >= debutMois && c.DateHeure < debutMoisSuivant)
            .SumAsync(c => c.MontantTotal);

        var consultationsDuJour = await _context.Consultations
            .Include(c => c.Animal).ThenInclude(a => a.Proprietaire)
            .Include(c => c.Veterinaire)
            .Where(c => c.DateHeure >= today && c.DateHeure < tomorrow)
            .OrderBy(c => c.DateHeure)
            .ToListAsync();

        return View(consultationsDuJour);
    }

    public IActionResult Error() => View();
}
