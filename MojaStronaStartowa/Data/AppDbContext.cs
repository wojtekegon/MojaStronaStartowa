using Microsoft.EntityFrameworkCore;
using MojaStronaStartowa.Models;

namespace MojaStronaStartowa.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Rejestracja tabel w bazie SQL
        public DbSet<Dron> Dron { get; set; }
        public DbSet<Banki> Banki { get; set; }
        public DbSet<Praca> Praca { get; set; }
        public DbSet<Dom> Dom { get; set; }
        public DbSet<Codzienne> Codzienne { get; set; }
        public DbSet<Zakupy> Zakupy { get; set; }
        public DbSet<Rozrywka> Rozrywka { get; set; }
        public DbSet<Nauka> Nauka { get; set; }
    }
}