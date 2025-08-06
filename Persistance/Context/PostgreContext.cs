using System;
using System.Collections.Generic;
using Domain.EfCoreModels;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Context;

public partial class PostgreContext : DbContext
{
    public PostgreContext()
    {
    }

    public PostgreContext(DbContextOptions<PostgreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Basket> Baskets { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<SmartSearch> SmartSearches { get; set; }

    public virtual DbSet<Town> Towns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost:5432; Database=e-ticaret ;Username=postgres; Password=25141120;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccId).HasName("account_pkey");

            entity.ToTable("account");

            entity.HasIndex(e => e.AccId, "acc_id");

            entity.HasIndex(e => new { e.FirstName, e.LastName }, "acc_name_surname");

            entity.HasIndex(e => e.Email, "account_email_key").IsUnique();

            entity.Property(e => e.AccId).HasColumnName("acc_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(115)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(115)
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.PasswordSalt).HasColumnName("password_salt");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(14)
                .HasColumnName("phone_no");
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("address_pkey");

            entity.ToTable("address");

            entity.HasIndex(e => e.AddressId, "address_id");

            entity.Property(e => e.AddressId).HasColumnName("address_id");
            entity.Property(e => e.AccId).HasColumnName("acc_id");
            entity.Property(e => e.AddressDescription).HasColumnName("address_description");
            entity.Property(e => e.AddressName)
                .HasMaxLength(50)
                .HasColumnName("address_name");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.TownId).HasColumnName("town_id");

            entity.HasOne(d => d.Acc).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.AccId)
                .HasConstraintName("fk_acc_id");

            entity.HasOne(d => d.City).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_city_id");

            entity.HasOne(d => d.Town).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.TownId)
                .HasConstraintName("fk_town_id");
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("admin_pkey");

            entity.ToTable("admin");

            entity.HasIndex(e => e.Email, "admin_email_key").IsUnique();

            entity.HasIndex(e => e.AdminId, "admin_id");

            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(115)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(115)
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.PasswordSalt).HasColumnName("password_salt");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(14)
                .HasColumnName("phone_no");
        });

        modelBuilder.Entity<Basket>(entity =>
        {
            entity.HasKey(e => e.BasketId).HasName("basket_pkey");

            entity.ToTable("basket");

            entity.HasIndex(e => e.BasketId, "basket_id");

            entity.Property(e => e.BasketId).HasColumnName("basket_id");
            entity.Property(e => e.AccId).HasColumnName("acc_id");
            entity.Property(e => e.CountProduct).HasColumnName("count_product");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.SelectProduct).HasColumnName("select_product");

            entity.HasOne(d => d.Acc).WithMany(p => p.Baskets)
                .HasForeignKey(d => d.AccId)
                .HasConstraintName("fk_acc");

            entity.HasOne(d => d.Product).WithMany(p => p.Baskets)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("fk_basket_product");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.BrandId).HasName("brand_pkey");

            entity.ToTable("brand");

            entity.HasIndex(e => e.BrandId, "brand_id");

            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.BrandLogo).HasColumnName("brand_logo");
            entity.Property(e => e.BrandName)
                .HasMaxLength(115)
                .HasColumnName("brand_name");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("category_pkey");

            entity.ToTable("category");

            entity.HasIndex(e => e.CategoryId, "category_id");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(115)
                .HasColumnName("category_name");
            entity.Property(e => e.Degree).HasColumnName("degree");
            entity.Property(e => e.ParentCategory).HasColumnName("parent_category");

            entity.HasOne(d => d.ParentCategoryNavigation).WithMany(p => p.InverseParentCategoryNavigation)
                .HasForeignKey(d => d.ParentCategory)
                .HasConstraintName("category_parent_category_fkey");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("city_pkey");

            entity.ToTable("city");

            entity.HasIndex(e => e.CityId, "city_id");

            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.CityName)
                .HasMaxLength(115)
                .HasColumnName("city_name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("product_pkey");

            entity.ToTable("product");

            entity.HasIndex(e => e.ProductId, "product_id");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.DiscountPercentage).HasColumnName("discount_percentage");
            entity.Property(e => e.DisplayPrice)
                .HasPrecision(10, 2)
                .HasColumnName("display_price");
            entity.Property(e => e.Issale).HasColumnName("issale");
            entity.Property(e => e.MainPrice)
                .HasPrecision(10, 2)
                .HasColumnName("main_price");
            entity.Property(e => e.ProductDescription).HasColumnName("product_description");
            entity.Property(e => e.ProductName)
                .HasMaxLength(255)
                .HasColumnName("product_name");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("fk_brand");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("fk_category");

            entity.HasOne(d => d.CreatedbyNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Createdby)
                .HasConstraintName("fk_admin");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(e => e.ImgId).HasName("product_image_pkey");

            entity.ToTable("product_image");

            entity.Property(e => e.ImgId).HasColumnName("img_id");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.Images).HasColumnName("images");
            entity.Property(e => e.ProductId).HasColumnName("product_id");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("fk_product");
        });

        modelBuilder.Entity<SmartSearch>(entity =>
        {
            entity.HasKey(e => e.SmrtSearchId).HasName("smart_search_pkey");

            entity.ToTable("smart_search");

            entity.Property(e => e.SmrtSearchId).HasColumnName("smrt_search_id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.SearchText).HasColumnName("search_text");

            entity.HasOne(d => d.Brand).WithMany(p => p.SmartSearches)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("fk_brand");

            entity.HasOne(d => d.Category).WithMany(p => p.SmartSearches)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("fk_category");

            entity.HasOne(d => d.Product).WithMany(p => p.SmartSearches)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("fk_product");
        });

        modelBuilder.Entity<Town>(entity =>
        {
            entity.HasKey(e => e.TownId).HasName("town_pkey");

            entity.ToTable("town");

            entity.HasIndex(e => e.TownId, "town_id");

            entity.Property(e => e.TownId).HasColumnName("town_id");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.TownName)
                .HasMaxLength(115)
                .HasColumnName("town_name");

            entity.HasOne(d => d.City).WithMany(p => p.Towns)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_city");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
