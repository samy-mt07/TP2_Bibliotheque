using Microsoft.EntityFrameworkCore;
using TP2.Models;

namespace TP2.Data
{
    public class BibliothequeContext : DbContext 
    {
        public BibliothequeContext(DbContextOptions<BibliothequeContext> options)
        : base(options)
        {
        }

        public DbSet<Livre> Livres { get; set; }
        public DbSet<Usager> Usagers { get; set; }
        public DbSet<Emprunt> Emprunts { get; set; }
    }
}
