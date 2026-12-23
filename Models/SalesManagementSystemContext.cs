using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SystemManagementSystem.Models;

public partial class SalesManagementSystemContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public SalesManagementSystemContext()
    {
    }

    public SalesManagementSystemContext(DbContextOptions<SalesManagementSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }

    public virtual DbSet<SalesInvoice> SalesInvoices { get; set; }

    public virtual DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }

    public virtual DbSet<SalesReturn> SalesReturns { get; set; }

    public virtual DbSet<SalesReturnItem> SalesReturnItems { get; set; }

    public virtual DbSet<Refund> Refunds { get; set; }

    public virtual DbSet<PurchaseRefund> PurchaseRefunds { get; set; }

    public virtual DbSet<PurchaseRefundItem> PurchaseRefundItems { get; set; }

    public virtual DbSet<StockHistory> StockHistories { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<VerificationCode> VerificationCodes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            throw new InvalidOperationException(
                "Database provider and connection string must be configured by the application.");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A0BAF6942B8");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D8465297B0");
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Customer>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Products_StockQuantity_NonNegative",
                "[StockQuantity] >= 0"));

            entity.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6CDEF21BCA6");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10, 2)").HasDefaultValue(0m);
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(10, 2)").HasDefaultValue(0m);

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Category");
        });

        modelBuilder.Entity<PurchaseInvoice>(entity =>
        {
            entity.HasKey(e => e.PurchaseInvoiceId).HasName("PK__Purchase__4E3CABD30209D881");

            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(12, 2)").HasDefaultValue(0m);
            entity.Property(e => e.RemainingAmount).HasColumnType("decimal(12, 2)").HasDefaultValue(0m);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnType("datetime");
            entity.Property(e => e.RequestKey).HasMaxLength(64);
            entity.HasIndex(e => e.RequestKey)
                .IsUnique()
                .HasFilter("[RequestKey] IS NOT NULL");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoice_Supplier");
        });

        modelBuilder.Entity<PurchaseInvoiceItem>(entity =>
        {
            entity.HasKey(e => e.PurchaseItemId).HasName("PK__Purchase__B48BB687ADABBB48");

            entity.Property(e => e.SubTotal)
                .HasComputedColumnSql("([Quantity]*[UnitPrice])", true)
                .HasColumnType("decimal(21, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseItem_Product");

            entity.HasOne(d => d.PurchaseInvoice).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseItem_Invoice");
        });

        modelBuilder.Entity<SalesInvoice>(entity =>
        {
            entity.HasKey(e => e.SalesInvoiceId).HasName("PK__SalesInv__BA05CD1A8BCC12CC");

            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.DeletedAt).HasColumnType("datetime");
            entity.Property(e => e.RequestKey).HasMaxLength(64);
            entity.HasIndex(e => e.RequestKey)
                .IsUnique()
                .HasFilter("[RequestKey] IS NOT NULL");

            entity.HasOne(d => d.Customer).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesInvoice_Customer");
        });

        modelBuilder.Entity<SalesInvoiceItem>(entity =>
        {
            entity.HasKey(e => e.SalesItemId).HasName("PK__SalesInv__B97422C18C2B555E");

            entity.Property(e => e.SubTotal)
                .HasComputedColumnSql("([Quantity]*[UnitPrice])", true)
                .HasColumnType("decimal(21, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Product).WithMany(p => p.SalesInvoiceItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesItem_Product");

            entity.HasOne(d => d.SalesInvoice).WithMany(p => p.SalesInvoiceItems)
                .HasForeignKey(d => d.SalesInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesItem_Invoice");
        });

        modelBuilder.Entity<SalesReturn>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ReturnDate).HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RequestKey).HasMaxLength(64);
            entity.HasIndex(e => e.RequestKey)
                .IsUnique()
                .HasFilter("[RequestKey] IS NOT NULL");

            entity.HasOne<SalesInvoice>()
                .WithMany()
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesReturn_Invoice");
        });

        modelBuilder.Entity<SalesReturnItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(21, 2)");
            entity.HasIndex(e => new { e.SalesReturnId, e.InvoiceItemId }).IsUnique();

            entity.HasOne<SalesInvoiceItem>()
                .WithMany()
                .HasForeignKey(e => e.InvoiceItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesReturnItem_InvoiceItem");

            entity.HasOne(e => e.SalesReturn)
                .WithMany(salesReturn => salesReturn.Items)
                .HasForeignKey(e => e.SalesReturnId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RefundDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);

            entity.HasOne(e => e.Invoice)
                .WithMany(invoice => invoice.Refunds)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refund_Invoice");

            entity.HasOne(e => e.SalesReturn)
                .WithMany(salesReturn => salesReturn.Refunds)
                .HasForeignKey(e => e.SalesReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refund_SalesReturn");

            entity.HasIndex(e => e.SalesReturnId).IsUnique();
        });

        modelBuilder.Entity<PurchaseRefund>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RefundDate).HasColumnType("datetime");
            entity.Property(e => e.RequestKey).HasMaxLength(64);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasIndex(e => e.RequestKey)
                .IsUnique()
                .HasFilter("[RequestKey] IS NOT NULL");

            entity.HasOne(e => e.PurchaseInvoice)
                .WithMany(invoice => invoice.Refunds)
                .HasForeignKey(e => e.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRefund_Invoice");
        });

        modelBuilder.Entity<PurchaseRefundItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(21, 2)");
            entity.HasIndex(e => new { e.PurchaseRefundId, e.PurchaseInvoiceItemId }).IsUnique();

            entity.HasOne(e => e.PurchaseRefund)
                .WithMany(refund => refund.Items)
                .HasForeignKey(e => e.PurchaseRefundId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<PurchaseInvoiceItem>()
                .WithMany()
                .HasForeignKey(e => e.PurchaseInvoiceItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockHistory>(entity =>
        {
            entity.HasKey(e => e.StockHistoryId).HasName("PK__StockHis__A6CE86FB43ECF17D");

            entity.ToTable("StockHistory");

            entity.Property(e => e.MovementDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MovementType).HasMaxLength(10);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.HasIndex(e => new { e.SalesInvoiceId, e.ProductId })
                .IsUnique()
                .HasFilter("[SalesInvoiceId] IS NOT NULL");
            entity.HasIndex(e => new { e.PurchaseInvoiceId, e.ProductId })
                .IsUnique()
                .HasFilter("[PurchaseInvoiceId] IS NOT NULL");
            entity.HasIndex(e => new { e.SalesReturnId, e.ProductId })
                .IsUnique()
                .HasFilter("[SalesReturnId] IS NOT NULL");
            entity.HasIndex(e => new { e.PurchaseRefundId, e.ProductId })
                .IsUnique()
                .HasFilter("[PurchaseRefundId] IS NOT NULL");

            entity.HasOne(d => d.Product).WithMany(p => p.StockHistories)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockHistory_Product");

            entity.HasOne<SalesInvoice>()
                .WithMany()
                .HasForeignKey(e => e.SalesInvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PurchaseInvoice>()
                .WithMany()
                .HasForeignKey(e => e.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<SalesReturn>()
                .WithMany()
                .HasForeignKey(e => e.SalesReturnId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PurchaseRefund>()
                .WithMany()
                .HasForeignKey(e => e.PurchaseRefundId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__4BE666B4D11A8954");
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Supplier>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.StripePaymentIntentId).HasMaxLength(100);
            entity.Property(e => e.IdempotencyKey).HasMaxLength(64);
            entity.HasIndex(e => e.IdempotencyKey)
                .IsUnique()
                .HasFilter("[IdempotencyKey] IS NOT NULL");
            entity.HasIndex(e => e.StripePaymentIntentId)
                .IsUnique()
                .HasFilter("[StripePaymentIntentId] IS NOT NULL");

            entity.HasOne(d => d.SalesInvoice)
                  .WithMany()
                  .HasForeignKey(d => d.SalesInvoiceId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.PurchaseInvoice)
                  .WithMany()
                  .HasForeignKey(d => d.PurchaseInvoiceId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(e => e.UserName).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.EmailConfirmed).HasDefaultValue(false);
            entity.Property(e => e.IsBlocked).HasDefaultValue(false);
            entity.Property(e => e.Role).HasConversion<int>();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<VerificationCode>(entity =>
        {
            entity.Property(e => e.Token)
                .HasMaxLength(6)
                .IsRequired();
            entity.Property(e => e.Type).HasConversion<int>();
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime2");
            entity.Property(e => e.UsedAt).HasColumnType("datetime2");
            entity.HasIndex(e => new { e.UserId, e.Type, e.Token });
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
