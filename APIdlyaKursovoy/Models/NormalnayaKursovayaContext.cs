using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APIdlyaKursovoy.Models;

public partial class NormalnayaKursovayaContext : DbContext
{
    public NormalnayaKursovayaContext()
    {
       // Database.EnsureCreated();
    }

    public NormalnayaKursovayaContext(DbContextOptions<NormalnayaKursovayaContext> options)
        : base(options)
    {
        //Database.EnsureCreated();
    }

    public virtual DbSet<Archive> Archives { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<NumbersLuxeAndPoluLuxe> NumbersLuxeAndPoluLuxes { get; set; }

    public virtual DbSet<NumbersOther> NumbersOthers { get; set; }

    public virtual DbSet<RasschetnieCartochki> RasschetnieCartochkis { get; set; }

    public virtual DbSet<RegistrationCard> RegistrationCards { get; set; }
    public virtual DbSet<Person> Persons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=teacherpc;Initial Catalog=NormalnayaKursovaya;User ID=user10;Password=user10;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("Admin");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(true);
            entity.Property(e => e.Password)
                .HasMaxLength(2000)
                .IsUnicode(false);
        });
        modelBuilder.Entity<Archive>(entity =>
        {
            entity.HasKey(e => e.IdArchive).HasName("Archive_PK");

            entity.ToTable("Archive");

            entity.Property(e => e.IdArchive)
                .ValueGeneratedOnAdd()
                .HasColumnName("idArchive");
            entity.Property(e => e.BirthDay).HasColumnType("datetime");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HomeAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SerialAndNumberOfPasport)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sex)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SurName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfDocument)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Archives)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Archive_Client_FK");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.IdClient).HasName("Client_PK");

            entity.ToTable("Client");

            entity.Property(e => e.IdClient)
                .ValueGeneratedOnAdd()
                .HasColumnName("idClient");
            entity.Property(e => e.BirthDay).HasColumnType("datetime");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HomeAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sex)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SurName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfDocument)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<NumbersLuxeAndPoluLuxe>(entity =>
        {
            entity.HasKey(e => e.IdNumbersLuxeAndPoluLuxe).HasName("Numbers_LuxeAndPoluLuxe_PK");

            entity.ToTable("Numbers LuxeAndPoluLuxe");

            entity.Property(e => e.IdNumbersLuxeAndPoluLuxe)
                .ValueGeneratedOnAdd()
                .HasColumnName("idNumbersLuxeAndPoluLuxe");
            entity.Property(e => e.CostPerDay).HasColumnType("decimal(38, 0)");
            entity.Property(e => e.FreeOrClose)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.InfoAboutBron)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfNumber)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.NumbersLuxeAndPoluLuxes)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Numbers_LuxeAndPoluLuxe_Client_FK");
        });

        modelBuilder.Entity<NumbersOther>(entity =>
        {
            entity.HasKey(e => e.IdNumbersOther).HasName("Numbers_other_PK");

            entity.ToTable("Numbers other");

            entity.Property(e => e.IdNumbersOther)
                .ValueGeneratedOnAdd()
                .HasColumnName("idNumbersOther");
            entity.Property(e => e.CostPerDay).HasColumnType("decimal(38, 0)");
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfNumber)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.NumbersOthers)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Numbers_other_Client_FK");
        });

        modelBuilder.Entity<RasschetnieCartochki>(entity =>
        {
            entity.HasKey(e => e.IdRegistrationCards).HasName("RasschetnieCartochki_PK");

            entity.ToTable("RasschetnieCartochki");

            entity.Property(e => e.IdRegistrationCards)
                .ValueGeneratedOnAdd()
                .HasColumnName("idRegistrationCards");
            entity.Property(e => e.DataPribitiya).HasColumnType("datetime");
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.OplataBroni)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PredpologaemayaDataViezda).HasColumnType("datetime");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.RasschetnieCartochkis)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RasschetnieCartochki_Client_FK");
        });

        modelBuilder.Entity<RegistrationCard>(entity =>
        {
            entity.HasKey(e => e.IdRegistrationCards).HasName("RegistrationCards_PK");

            entity.Property(e => e.IdRegistrationCards)
                .ValueGeneratedOnAdd()
                .HasColumnName("idRegistrationCards");
            entity.Property(e => e.BirthDay).HasColumnType("datetime");
            entity.Property(e => e.DataPribitiya).HasColumnType("datetime");
            entity.Property(e => e.DataUbitiya).HasColumnType("datetime");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HomeAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IdClient).HasColumnName("idClient");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sex)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SurName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfDocument)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.RegistrationCards)
                .HasForeignKey(d => d.IdClient)
                .HasConstraintName("RegistrationCards_Client_FK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
