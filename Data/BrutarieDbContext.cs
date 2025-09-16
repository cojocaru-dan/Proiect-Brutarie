using Brutarie.Models;
using Microsoft.EntityFrameworkCore;

namespace Brutarie.Data
{
    public class BrutarieDbContext : DbContext
    {
        public BrutarieDbContext(DbContextOptions<BrutarieDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produs> Produse { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<Vanzare> Vanzari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data - produse initiale
            modelBuilder.Entity<Produs>().HasData(
                new Produs { Id = 1, Nume = "Paine", Categorie = "Panificatie", Pret = 2.5m, Stoc = 10 },
                new Produs { Id = 2, Nume = "Franzela", Categorie = "Panificatie", Pret = 1.5m, Stoc = 20 },
                new Produs { Id = 3, Nume = "Bagheta", Categorie = "Panificatie", Pret = 1.0m, Stoc = 15 },
                new Produs { Id = 4, Nume = "Pateu", Categorie = "Patiserie", Pret = 4.0m, Stoc = 11 },
                new Produs { Id = 5, Nume = "Merdenea", Categorie = "Patiserie", Pret = 5.0m, Stoc = 7 }
                //new Produs { Id = 6, Nume = "Covrig", Categorie = "Patiserie", Pret = 1.5m, Stoc = 30 },
                //new Produs { Id = 7, Nume = "Corn", Categorie = "Patiserie", Pret = 3.5m, Stoc = 5 }
                //new Produs { Id = 8, Nume = "Ecler", Categorie = "Cofetarie", Pret = 6.0m, Stoc = 8 },
                //new Produs { Id = 9, Nume = "Amandina", Categorie = "Cofetarie", Pret = 7.0m, Stoc = 4 },
                //new Produs { Id = 10, Nume = "Savarina", Categorie = "Cofetarie", Pret = 8.0m, Stoc = 3 },
                //new Produs { Id = 11, Nume = "Tort", Categorie = "Cofetarie", Pret = 12.0m, Stoc = 2 }
            );
        }
    }
}

