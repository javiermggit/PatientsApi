using Microsoft.EntityFrameworkCore;
using PatientsApi.Models;

namespace PatientsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasIndex(p => new { p.DocumentType, p.DocumentNumber })
            .IsUnique();
    }
}
