using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VaastuHomes.SQLDBContext.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Builder> Builders { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Enquiry> Enquiries { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Property> Properties { get; set; }

    public virtual DbSet<PropertyPhoto> PropertyPhotos { get; set; }

    public virtual DbSet<PropertyType> PropertyTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SubLocation> SubLocations { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRoleMap> UserRoleMaps { get; set; }

    public virtual DbSet<Visiting> Visitings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=VaastuHomes;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Builder>(entity =>
        {
            entity.HasKey(e => e.BuilderId).HasName("PK__Builders__C4300A1A280BEF50");

            entity.ToTable("Builder");

            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D85A9EC5C2");

            entity.ToTable("Customer");

            entity.Property(e => e.Budget).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.InterestedLocation).WithMany(p => p.Customers)
                .HasForeignKey(d => d.InterestedLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Customer_Location");

            entity.HasOne(d => d.InterestedPropertyType).WithMany(p => p.Customers)
                .HasForeignKey(d => d.InterestedPropertyTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Customers_PropertyTypes");
        });

        modelBuilder.Entity<Enquiry>(entity =>
        {
            entity.HasKey(e => e.EnquiryId).HasName("PK__Enquirie__0A019B7DDFCDD4CD");

            entity.ToTable("Enquiry");

            entity.Property(e => e.EnquiryDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Notes).IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("New");

            entity.HasOne(d => d.Customer).WithMany(p => p.Enquiries)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enquiries__Custo__656C112C");

            entity.HasOne(d => d.Property).WithMany(p => p.Enquiries)
                .HasForeignKey(d => d.PropertyId)
                .HasConstraintName("FK__Enquiries__Prope__66603565");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__Location__771831EABC9344DD");

            entity.ToTable("Location");

            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.LocationName)
                .HasMaxLength(255)
                .HasColumnName("location_name");
        });

        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.PropertyId).HasName("PK__Properti__70C9A7351F597AD0");

            entity.ToTable("Property");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Active");
            entity.Property(e => e.SublocationId).HasColumnName("SublocationID");
            entity.Property(e => e.Title).IsUnicode(false);
            entity.Property(e => e.YoutubeUrl)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.Builder).WithMany(p => p.Properties)
                .HasForeignKey(d => d.BuilderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Propertie__Build__59063A47");

            entity.HasOne(d => d.LocationNavigation).WithMany(p => p.Properties)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Property_Location");

            entity.HasOne(d => d.PropertyType).WithMany(p => p.Properties)
                .HasForeignKey(d => d.PropertyTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Properties_PropertyTypes");

            entity.HasOne(d => d.Sublocation).WithMany(p => p.Properties)
                .HasForeignKey(d => d.SublocationId)
                .HasConstraintName("FK_Property_Sublocation");
        });

        modelBuilder.Entity<PropertyPhoto>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("PK__Property__21B7B5E23FAF4B7D");

            entity.ToTable("PropertyPhoto");

            entity.Property(e => e.PhotoUrl).IsUnicode(false);
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Property).WithMany(p => p.PropertyPhotos)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PropertyP__Prope__5CD6CB2B");
        });

        modelBuilder.Entity<PropertyType>(entity =>
        {
            entity.HasKey(e => e.PropertyTypeId).HasName("PK__Property__BDE14DB4D12AD356");

            entity.ToTable("PropertyType");

            entity.HasIndex(e => e.TypeName, "UQ__Property__D4E7DFA83AEE3498").IsUnique();

            entity.Property(e => e.TypeName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1ADDB85F5A");

            entity.ToTable("Role");

            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubLocation>(entity =>
        {
            entity.HasKey(e => e.SubLocationId).HasName("PK__SubLocat__F316D4E7C9C2A689");

            entity.ToTable("SubLocation");

            entity.Property(e => e.SubLocationId).HasColumnName("SubLocation_Id");
            entity.Property(e => e.SubLocationName).HasMaxLength(255);

            entity.HasOne(d => d.Location).WithMany(p => p.SubLocations)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK__SubLocati__Locat__160F4887");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C5C9F777F");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4D61C540B").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserRoleMap>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("PK__UserRole__3D978A3516D96E5F");

            entity.ToTable("UserRoleMap");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoleMaps)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserRoleM__RoleI__5165187F");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoleMaps)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserRoleM__UserI__5070F446");
        });

        modelBuilder.Entity<Visiting>(entity =>
        {
            entity.HasKey(e => e.VisitingId).HasName("PK__Visiting__9EC71EC4E8765AE7");

            entity.ToTable("Visiting");

            entity.Property(e => e.Feedback).IsUnicode(false);
            entity.Property(e => e.VisitingDate).HasColumnType("datetime");
            entity.Property(e => e.VisitingStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Scheduled");

            entity.HasOne(d => d.Customer).WithMany(p => p.Visitings)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Visitings__Custo__6B24EA82");

            entity.HasOne(d => d.Property).WithMany(p => p.Visitings)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Visitings__Prope__6C190EBB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
