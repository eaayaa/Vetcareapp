using VetCareApp.Models;

namespace VetCareApp.Data;

public static class DbInitializer
{
    public static void Initialize(VetCareDbContext context)
    {
        // N'insère les données que si la base est vide
        if (context.Proprietaires.Any() || context.Veterinaires.Any() || context.Animaux.Any())
            return;

        var vets = new[]
        {
            new Veterinaire { Nom = "Benjelloun", Prenom = "Salma", Telephone = "0661000001", Email = "s.benjelloun@vetcare.ma", Matricule = "VET-001", Specialite = "Chirurgie" },
            new Veterinaire { Nom = "El Idrissi", Prenom = "Karim", Telephone = "0661000002", Email = "k.elidrissi@vetcare.ma", Matricule = "VET-002", Specialite = "Dermatologie" }
        };
        context.Veterinaires.AddRange(vets);

        var owners = new[]
        {
            new Proprietaire { Nom = "Alaoui", Prenom = "Youssef", Telephone = "0662000001", Email = "y.alaoui@mail.com", Adresse = "12 Rue Hassan II, Kénitra", DateInscription = DateTime.Today.AddMonths(-8) },
            new Proprietaire { Nom = "Tazi", Prenom = "Nadia", Telephone = "0662000002", Email = "n.tazi@mail.com", Adresse = "5 Avenue Mohammed V, Rabat", DateInscription = DateTime.Today.AddMonths(-2) }
        };
        context.Proprietaires.AddRange(owners);
        context.SaveChanges();

        var animals = new[]
        {
            new Animal { Nom = "Rex", Espece = "Chien", Race = "Berger allemand", DateNaissance = DateTime.Today.AddYears(-4).AddMonths(-3), PoidsKg = 32.5m, NumeroPuce = "250268500012345", ProprietaireId = owners[0].Id },
            new Animal { Nom = "Mimi", Espece = "Chat", Race = "Siamois", DateNaissance = DateTime.Today.AddYears(-2), PoidsKg = 4.2m, NumeroPuce = "250268500012346", ProprietaireId = owners[0].Id },
            new Animal { Nom = "Coco", Espece = "Oiseau", Race = "Perroquet", DateNaissance = DateTime.Today.AddMonths(-10), PoidsKg = 0.4m, ProprietaireId = owners[1].Id }
        };
        context.Animaux.AddRange(animals);
        context.SaveChanges();

        var now = DateTime.Now;
        context.Consultations.AddRange(
            new Consultation
            {
                AnimalId = animals[0].Id, VeterinaireId = vets[0].Id,
                DateHeure = DateTime.Today.AddHours(9), Motif = "Vaccination annuelle",
                Diagnostic = "RAS", Traitement = "Rappel vaccinal effectué", MontantTotal = 350m,
                Statut = StatutConsultation.Terminee
            },
            new Consultation
            {
                AnimalId = animals[1].Id, VeterinaireId = vets[1].Id,
                DateHeure = DateTime.Today.AddHours(15), Motif = "Démangeaisons et perte de poils",
                Statut = StatutConsultation.Planifiee
            },
            new Consultation
            {
                AnimalId = animals[2].Id, VeterinaireId = vets[0].Id,
                DateHeure = now.Date.AddDays(2).AddHours(11), Motif = "Contrôle de l'aile",
                Statut = StatutConsultation.Annulee
            });
        context.SaveChanges();
    }
}
