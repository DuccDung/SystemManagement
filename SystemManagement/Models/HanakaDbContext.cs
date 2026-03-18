using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SystemManagement.Models;

public partial class HanakaDbContext : DbContext
{
    public HanakaDbContext()
    {
    }

    public HanakaDbContext(DbContextOptions<HanakaDbContext> options)
        : base(options)
    {
    }

   
    public virtual DbSet<MUser> MUsers { get; set; }
    public virtual DbSet<MCourt> MCourts { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=112.78.2.212;Database=han33198_hanaka;User Id=han33198_hanaka;Password=Ga123456@?;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__M_Users__1788CC4C8DB02F80");

            entity.ToTable("M_Users");

            entity.HasIndex(e => e.Username, "UQ__M_Users__536C85E428C93F99").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("Staff");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });
        modelBuilder.Entity<MCourt>(entity =>
        {
            entity.HasKey(e => e.CourtId).HasName("PK_M_Courts");

            entity.ToTable("M_Courts");

            entity.HasIndex(e => e.CourtCode, "UQ_M_Courts_CourtCode").IsUnique();

            entity.Property(e => e.CourtCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.CourtName)
                .HasMaxLength(100);

            entity.Property(e => e.HourlyRate)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1);

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
