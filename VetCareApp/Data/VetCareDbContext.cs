using Microsoft.EntityFrameworkCore;
using VetCareApp.Models;

namespace VetCareApp.Data;

public class VetCareDbContext : DbContext
{
    public VetCareDbContext(DbContextOptions<VetCareDbContext> options) : base(options) { }

    public DbSet<Personne> Personnes => Set<Personne>();
    public DbSet<Proprietaire> Proprietaires => Set<Proprietaire>();
    public DbSet<Veterinaire> Veterinaires => Set<Veterinaire>();
    public DbSet<Animal> Animaux => Set<Animal>();
    public DbSet<Consultation> Consultations => Set<Consultation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Héritage : Table-Per-Concrete-type, Personne abstraite (pas de table propre)
        modelBuilder.Entity<Personne>().UseTpcMappingStrategy();
        modelBuilder.Entity<Proprietaire>().ToTable("Proprietaires");
        modelBuilder.Entity<Veterinaire>().ToTable("Veterinaires");

        // Index uniques
        modelBuilder.Entity<Veterinaire>()
            .HasIndex(v => v.Matricule).IsUnique();

        modelBuilder.Entity<Animal>()
            .HasIndex(a => a.NumeroPuce).IsUnique()
            .HasFilter("[NumeroPuce] IS NOT NULL");

        // Suppression : Restrict (aucune cascade sur l'historique)
        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Proprietaire).WithMany(p => p.Animaux)
            .HasForeignKey(a => a.ProprietaireId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Consultation>()
            .HasOne(c => c.Veterinaire).WithMany(v => v.Consultations)
            .HasForeignKey(c => c.VeterinaireId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Consultation>()
            .HasOne(c => c.Animal).WithMany(a => a.Consultations)
            .HasForeignKey(c => c.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Consultation>()
            .Property(c => c.Statut).HasConversion<int>();
    }
}
