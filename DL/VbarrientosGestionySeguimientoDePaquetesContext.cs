using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DL;

public partial class VbarrientosGestionySeguimientoDePaquetesContext : DbContext
{
    public VbarrientosGestionySeguimientoDePaquetesContext()
    {
    }

    public VbarrientosGestionySeguimientoDePaquetesContext(DbContextOptions<VbarrientosGestionySeguimientoDePaquetesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductoSucursal> ProductoSucursals { get; set; }

    public virtual DbSet<SubCategorium> SubCategoria { get; set; }

    public virtual DbSet<Sucursal> Sucursals { get; set; }
    public virtual DbSet<ProductoGetDTO> ProductoGetDTO {  get; set; }
    public virtual DbSet<SubCategoriaDTO> SubCategoriaDTO {  get; set; }
    public virtual DbSet<ProductoDTO> ProductoDTO {  get; set; }
    public virtual DbSet<ProductoStockDTO> ProductoStockDTO {  get; set; }


//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=.; Database=VBarrientosGestionySeguimientoDePaquetes; TrustServerCertificate=True; User ID=sa;Password=pass@word1;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductoDTO>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<ProductoStockDTO>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<ProductoGetDTO>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<SubCategoriaDTO>(entity =>
        {
            entity.HasNoKey();
        });
        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__A3C02A10C90C0B88");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__09889210C61E38A1");

            entity.ToTable("Producto");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(16, 2)");

            entity.HasOne(d => d.IdSubCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdSubCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Producto__IdSubC__2A4B4B5E");
        });

        modelBuilder.Entity<ProductoSucursal>(entity =>
        {
            entity.HasKey(e => e.IdProductoSucursal).HasName("PK__Producto__2A0978AD425CC119");

            entity.ToTable("ProductoSucursal");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.ProductoSucursals)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductoS__IdPro__36B12243");

            entity.HasOne(d => d.IdSucursalNavigation).WithMany(p => p.ProductoSucursals)
                .HasForeignKey(d => d.IdSucursal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductoS__IdSuc__37A5467C");
        });

        modelBuilder.Entity<SubCategorium>(entity =>
        {
            entity.HasKey(e => e.IdSubCategoria).HasName("PK__SubCateg__0A1EFFE5146022DA");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.SubCategoria)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SubCatego__IdCat__276EDEB3");
        });

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.HasKey(e => e.IdSucursal).HasName("PK__Sucursal__BFB6CD9935B3A310");

            entity.ToTable("Sucursal");

            entity.Property(e => e.IdSucursal).ValueGeneratedOnAdd();
            entity.Property(e => e.Latitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Longitud)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
