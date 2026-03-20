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
    public virtual DbSet<MCustomer> MCustomers { get; set; }
    public virtual DbSet<MBooking> MBookings { get; set; }
    public virtual DbSet<MProduct> MProducts { get; set; }
    public virtual DbSet<MBookingProduct> MBookingProducts { get; set; }
    public virtual DbSet<MInvoice> MInvoices { get; set; }
    public virtual DbSet<MPurchaseInvoice> MPurchaseInvoices { get; set; }
    public virtual DbSet<MPurchaseInvoiceDetail> MPurchaseInvoiceDetails { get; set; }
    public virtual DbSet<MCourtPrice> MCourtPrices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=112.78.2.212;Database=han33198_hanaka;User Id=han33198_hanaka;Password=Ga123456@?;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("han33198_hanaka");

        modelBuilder.Entity<MCourtPrice>(entity =>
        {
            entity.HasKey(e => e.CourtPriceId).HasName("PK_M_CourtPrices");

            entity.ToTable("M_CourtPrices", "han33198_hanaka");

            entity.HasIndex(e => new { e.CourtId, e.PriceType }, "UQ_M_CourtPrices_Court_PriceType").IsUnique();

            entity.Property(e => e.PriceType)
                .HasMaxLength(100);

            entity.Property(e => e.PriceAmount)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.Description)
                .HasMaxLength(255);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Court)
                .WithMany(p => p.MCourtPrices)
                .HasForeignKey(d => d.CourtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_CourtPrices_Court");
        });

        modelBuilder.Entity<MPurchaseInvoice>(entity =>
        {
            entity.HasKey(e => e.PurchaseInvoiceId).HasName("PK_M_PurchaseInvoices");

            entity.ToTable("M_PurchaseInvoices", "han33198_hanaka");

            entity.HasIndex(e => e.PurchaseInvoiceCode, "UQ_M_PurchaseInvoices_PurchaseInvoiceCode").IsUnique();

            entity.Property(e => e.PurchaseInvoiceCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.SupplierName)
                .HasMaxLength(100);

            entity.Property(e => e.SupplierPhone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.ImportDate)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(sysdatetime())");

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1);

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(sysdatetime())");

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.HasOne(d => d.CreatedByNavigation)
                .WithMany(p => p.MPurchaseInvoices)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_PurchaseInvoices_User");
        });

        modelBuilder.Entity<MPurchaseInvoiceDetail>(entity =>
        {
            entity.HasKey(e => e.PurchaseInvoiceDetailId).HasName("PK_M_PurchaseInvoiceDetails");

            entity.ToTable("M_PurchaseInvoiceDetails", "han33198_hanaka");

            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.LineTotal)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.PurchaseInvoice)
                .WithMany(p => p.MPurchaseInvoiceDetails)
                .HasForeignKey(d => d.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_PurchaseInvoiceDetails_PurchaseInvoice");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.MPurchaseInvoiceDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_PurchaseInvoiceDetails_Product");
        });

        modelBuilder.Entity<MUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_M_Users");

            entity.ToTable("M_Users");

            entity.HasIndex(e => e.Username, "UQ_M_Users_Username").IsUnique();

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

        modelBuilder.Entity<MCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK_M_Customers");

            entity.ToTable("M_Customers");

            entity.HasIndex(e => e.CustomerCode, "UQ_M_Customers_CustomerCode").IsUnique();
            entity.HasIndex(e => e.Phone, "UQ_M_Customers_Phone").IsUnique();

            entity.Property(e => e.CustomerCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.FullName)
                .HasMaxLength(100);

            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Address)
                .HasMaxLength(255);

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<MBooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK_M_Bookings");

            entity.ToTable("M_Bookings", tb =>
            {
                tb.HasCheckConstraint("CK_M_Bookings_Time", "[EndTime] IS NULL OR [EndTime] > [StartTime]");
                tb.HasCheckConstraint("CK_M_Bookings_DepositAmount", "[DepositAmount] >= 0");
            });

            entity.HasIndex(e => e.BookingCode, "UQ_M_Bookings_BookingCode").IsUnique();

            entity.Property(e => e.BookingCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.CustomerName)
                .HasMaxLength(100);

            entity.Property(e => e.CustomerPhone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.StartTime)
                .HasColumnType("datetime2");

            entity.Property(e => e.EndTime)
                .HasColumnType("datetime2");

            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1);

            entity.Property(e => e.DepositAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Customer)
                .WithMany(p => p.MBookings)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_M_Bookings_Customer");

            entity.HasOne(d => d.Court)
                .WithMany(p => p.MBookings)
                .HasForeignKey(d => d.CourtId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Bookings_Court");

            entity.HasOne(d => d.CourtPrice)
                .WithMany(p => p.MBookings)
                .HasForeignKey(d => d.CourtPriceId)
                .HasConstraintName("FK_M_Bookings_CourtPrice");

            entity.HasOne(d => d.CreatedByNavigation)
                .WithMany(p => p.MBookings)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Bookings_User");
        });

        modelBuilder.Entity<MProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK_M_Products");

            entity.ToTable("M_Products", "han33198_hanaka");

            entity.HasIndex(e => e.ProductCode, "UQ_M_Products_ProductCode").IsUnique();

            entity.Property(e => e.ProductCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.ProductName)
                .HasMaxLength(100);

            entity.Property(e => e.Category)
                .HasMaxLength(50);

            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.StockQuantity)
                .HasDefaultValue(0);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<MBookingProduct>(entity =>
        {
            entity.HasKey(e => e.BookingProductId).HasName("PK_M_BookingProducts");

            entity.ToTable("M_BookingProducts", "han33198_hanaka");

            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.LineTotal)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Booking)
                .WithMany(p => p.MBookingProducts)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_BookingProducts_Booking");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.MBookingProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_BookingProducts_Product");
        });

        modelBuilder.Entity<MInvoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK_M_Invoices");

            entity.ToTable("M_Invoices", "han33198_hanaka");

            entity.HasIndex(e => e.InvoiceCode, "UQ_M_Invoices_InvoiceCode").IsUnique();

            entity.Property(e => e.InvoiceCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.CourtAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.ProductAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.DiscountAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.DepositAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.PaidAmount)
                .HasColumnType("decimal(18, 2)")
                .HasDefaultValue(0m);

            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasDefaultValue("Cash");

            entity.Property(e => e.Status)
                .HasDefaultValue((byte)1);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())");

            entity.Property(e => e.PaidAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.Notes)
                .HasMaxLength(255);

            entity.HasOne(d => d.Booking)
                .WithMany(p => p.MInvoices)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Invoices_Booking");

            entity.HasOne(d => d.CourtPrice)
                .WithMany(p => p.MInvoices)
                .HasForeignKey(d => d.CourtPriceId)
                .HasConstraintName("FK_M_Invoices_CourtPrice");

            entity.HasOne(d => d.CreatedByNavigation)
                .WithMany(p => p.MInvoices)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_M_Invoices_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}