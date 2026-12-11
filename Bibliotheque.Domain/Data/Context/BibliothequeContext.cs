using Microsoft.EntityFrameworkCore;
using BibliothequeTP3.Domain.Entities;

namespace BibliothequeTP3.Data.Context
{
    public class BibliothequeContext : DbContext
    {
        public DbSet<Livre> Livres { get; set; }
        public DbSet<Usager> Usagers { get; set; }
        public DbSet<Emprunt> Emprunts { get; set; }
        public DbSet<Activite> Activites { get; set; }
        public DbSet<Participation> Participations { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<Materiel> Materiels { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=BibliothequeTP3;Trusted_Connection=True;MultipleActiveResultSets=true");
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relation Usager -> Emprunts
            modelBuilder.Entity<Emprunt>()
                .HasOne(e => e.Usager)
                .WithMany(u => u.Emprunts)
                .HasForeignKey(e => e.UsagerId)
                .OnDelete(DeleteBehavior.Cascade); // Suppression en cascade activée comme demandé

            base.OnModelCreating(modelBuilder);
        }
    }
}
