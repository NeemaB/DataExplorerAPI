using DataExplorerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DataExplorerAPI.Data;

public partial class HealthDbContext : DbContext
{
    public HealthDbContext()
    {
    }

    public HealthDbContext(DbContextOptions<HealthDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Patient> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("patients");

            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Birthdate).HasColumnName("BIRTHDATE");
            entity.Property(e => e.Birthplace)
                .HasMaxLength(100)
                .HasColumnName("BIRTHPLACE");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasColumnName("CITY");
            entity.Property(e => e.County)
                .HasMaxLength(50)
                .HasColumnName("COUNTY");
            entity.Property(e => e.Deathdate).HasColumnName("DEATHDATE");
            entity.Property(e => e.Drivers)
                .HasMaxLength(50)
                .HasColumnName("DRIVERS");
            entity.Property(e => e.Ethnicity)
                .HasMaxLength(50)
                .HasColumnName("ETHNICITY");
            entity.Property(e => e.First)
                .HasMaxLength(50)
                .HasColumnName("FIRST");
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .HasColumnName("GENDER")
                .HasComment("M / F");
            entity.Property(e => e.HealthcareCoverage).HasColumnName("HEALTHCARE_COVERAGE");
            entity.Property(e => e.HealthcareExpenses).HasColumnName("HEALTHCARE_EXPENSES");
            entity.Property(e => e.Id).HasMaxLength(50);
            entity.Property(e => e.Last)
                .HasMaxLength(50)
                .HasColumnName("LAST");
            entity.Property(e => e.Lat).HasColumnName("LAT");
            entity.Property(e => e.Lon).HasColumnName("LON");
            entity.Property(e => e.Maiden)
                .HasMaxLength(50)
                .HasColumnName("MAIDEN");
            entity.Property(e => e.Marital)
                .HasMaxLength(50)
                .HasColumnName("MARITAL")
                .HasComment("M / S / N/A");
            entity.Property(e => e.Passport)
                .HasMaxLength(50)
                .HasColumnName("PASSPORT");
            entity.Property(e => e.Prefix)
                .HasMaxLength(50)
                .HasColumnName("PREFIX");
            entity.Property(e => e.Race)
                .HasMaxLength(50)
                .HasColumnName("RACE");
            entity.Property(e => e.Ssn)
                .HasMaxLength(50)
                .HasColumnName("SSN");
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .HasColumnName("STATE");
            entity.Property(e => e.Suffix)
                .HasMaxLength(50)
                .HasColumnName("SUFFIX");
            entity.Property(e => e.Zip).HasColumnName("ZIP");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
