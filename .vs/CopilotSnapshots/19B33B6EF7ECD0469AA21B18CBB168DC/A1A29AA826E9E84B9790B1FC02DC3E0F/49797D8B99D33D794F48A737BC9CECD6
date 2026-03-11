using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Models;

public partial class SooqcomContext : DbContext
{
    public SooqcomContext()
    {
    }

    public SooqcomContext(DbContextOptions<SooqcomContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbCart> TbCarts { get; set; }

    public virtual DbSet<TbCategory> TbCategories { get; set; }

    public virtual DbSet<TbProduct> TbProducts { get; set; }

    public virtual DbSet<TbProductImage> TbProductImages { get; set; }

    public virtual DbSet<TbReview> TbReviews { get; set; }

    public virtual DbSet<TbUser> TbUsers { get; set; }

    public virtual DbSet<TbOrder> TbOrders { get; set; }

    public virtual DbSet<TbOrderItem> TbOrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? Environment.GetEnvironmentVariable("SQLCONNSTR_DefaultConnection")
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB; Database=sooqcom; Trusted_Connection=True;";

        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbCart>(entity =>
        {
            entity.ToTable("TbCart");

            entity.Property(e => e.ProductId).HasColumnName("productId");

            entity.HasOne(d => d.Product).WithMany(p => p.TbCarts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCart_TbProduct");
        });

        modelBuilder.Entity<TbCategory>(entity =>
        {
            entity.ToTable("TbCategory");
        });

        modelBuilder.Entity<TbProduct>(entity =>
        {
            entity.ToTable("TbProduct");

            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Cat).WithMany(p => p.TbProducts)
                .HasForeignKey(d => d.CatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbProduct_TbCategory");
        });

        modelBuilder.Entity<TbProductImage>(entity =>
        {
            entity.ToTable("TbProductImage");

            entity.HasOne(d => d.Product).WithMany(p => p.TbProductImages)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbProductImage_TbProduct");
        });

        modelBuilder.Entity<TbUser>(entity =>
        {
            entity.ToTable("TbUser");
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<TbOrder>(entity =>
        {
            entity.ToTable("TbOrder");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.User).WithMany(p => p.TbOrders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbOrder_TbUser");
        });

        modelBuilder.Entity<TbOrderItem>(entity =>
        {
            entity.ToTable("TbOrderItem");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.TbOrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbOrderItem_TbOrder");

            entity.HasOne(d => d.Product).WithMany(p => p.TbOrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbOrderItem_TbProduct");
        });

        modelBuilder.Entity<TbReview>(entity =>
        {
            entity.ToTable("TbReview");

            entity.Property(e => e.Email).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
