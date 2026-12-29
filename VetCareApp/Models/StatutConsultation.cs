using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public enum StatutConsultation
{
    [Display(Name = "Planifiée")] Planifiee = 0,
    [Display(Name = "Terminée")] Terminee = 1,
    [Display(Name = "Annulée")] Annulee = 2
}
