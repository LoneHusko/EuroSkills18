using EuroSkills18.Models;
using Microsoft.EntityFrameworkCore;

namespace EuroSkills18.Data
{
    public class EuroSkillsContext : DbContext
    {
        public EuroSkillsContext(DbContextOptions<EuroSkillsContext> options)
            : base(options)
        {
        }

        public DbSet<Szakma> Szakmak { get; set; }
        public DbSet<Orszag> Orszagok { get; set; }
        public DbSet<Versenyzo> Versenyzok { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Szakma>()
                .ToTable("szakma")
                .HasKey(s => s.Id);

            modelBuilder.Entity<Orszag>()
                .ToTable("orszag")
                .HasKey(o => o.Id);

            modelBuilder.Entity<Versenyzo>()
                .ToTable("versenyzo")
                .HasKey(v => v.Id);

            modelBuilder.Entity<Versenyzo>()
                .HasOne(v => v.Szakma)
                .WithMany(s => s.Versenyzok)
                .HasForeignKey(v => v.SzakmaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Versenyzo>()
                .HasOne(v => v.Orszag)
                .WithMany(o => o.Versenyzok)
                .HasForeignKey(v => v.OrszagId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}