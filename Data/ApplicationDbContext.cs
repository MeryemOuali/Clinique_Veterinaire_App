using Clinique_VeterinaireApp.Data.Models;
using Clinique_VeterinaireApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Clinique_VeterinaireApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Proprietaire> Proprietaires { get; set; }
        public DbSet<InventaireItem> Inventaire { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Log> Logs { get; set; }
        public object Animaux { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation Animal -> Proprietaire sans cascade
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Proprietaire)
                .WithMany(p => p.Animaux)
                .HasForeignKey(a => a.ProprietaireId)
                .OnDelete(DeleteBehavior.Restrict);
            // Relation Facture -> Client sans cascade
            modelBuilder.Entity<Facture>()
                .HasOne(f => f.Client)
                .WithMany()
                .HasForeignKey(f => f.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
 
            // Relation Consultation -> Assistant sans cascade
            modelBuilder.Entity<Consultation>()
                .HasOne(c => c.Assistant)
                .WithMany()
                .HasForeignKey(c => c.AssistantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation RendezVous -> Receptionniste sans cascade
            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Veterinaire)
                .WithMany()
                .HasForeignKey(r => r.VeterinaireId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}