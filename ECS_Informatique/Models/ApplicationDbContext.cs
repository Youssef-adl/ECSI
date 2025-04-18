using System.Collections.Generic;
using ECS_Informatique.ViewModel;
using ECS_Informatique.Models;
using Microsoft.EntityFrameworkCore;



namespace ECS_Informatique.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

         public DbSet<Contact> Contacts { get; set; }
         public DbSet<Offer> Offers { get; set; }

        public DbSet<DemandeEmploi> DemandesEmplois { get; set; }
        public DbSet<DemandeLibre> DemandesLibre { get; set; }
        public DbSet<Newsletter> Newsletters { get; set; }
        public DbSet<Competence> Competences { get; set; }
        public DbSet<Personnelle> Personnelles { get; set; }
        public DbSet<ListeNoire> ListesNoire { get; set; }

    }
}
