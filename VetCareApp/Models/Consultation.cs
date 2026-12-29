using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetCareApp.Models;

public class Consultation
{
    public int Id { get; set; }

    [Display(Name = "Animal")]
    public int AnimalId { get; set; }

    [ValidateNever]
    public Animal Animal { get; set; } = null!;

    [Display(Name = "Vétérinaire")]
    public int VeterinaireId { get; set; }

    [ValidateNever]
    public Veterinaire Veterinaire { get; set; } = null!;

    [DataType(DataType.DateTime)]
    [Display(Name = "Date et heure")]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le motif est obligatoire."), StringLength(250)]
    public string Motif { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Diagnostic")]
    public string? Diagnostic { get; set; }

    [StringLength(1000)]
    [Display(Name = "Traitement prescrit")]
    public string? Traitement { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [Display(Name = "Montant total (MAD)")]
    public decimal MontantTotal { get; set; }

    public StatutConsultation Statut { get; set; } = StatutConsultation.Planifiee;
}
