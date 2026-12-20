using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace De1_Tuyen.Models;

public partial class QuanLySinhVienDbContext : DbContext
{
    public QuanLySinhVienDbContext()
    {
    }

    public QuanLySinhVienDbContext(DbContextOptions<QuanLySinhVienDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<KhoaTt> KhoaTts { get; set; }

    public virtual DbSet<SinhVien> SinhViens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=QuanLySinhVienDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KhoaTt>(entity =>
        {
            entity.HasKey(e => e.MaKhoa).HasName("PK__KhoaTT__6539040517B1B0EC");

            entity.ToTable("KhoaTT");

            entity.Property(e => e.MaKhoa).ValueGeneratedNever();
            entity.Property(e => e.TenKhoa).HasMaxLength(50);
        });

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.HasKey(e => e.MaSv).HasName("PK__SinhVien__2725081A0A92BAED");

            entity.ToTable("SinhVien");

            entity.Property(e => e.MaSv)
                .ValueGeneratedNever()
                .HasColumnName("MaSV");
            entity.Property(e => e.HoTen).HasMaxLength(50);
            entity.Property(e => e.SoLanXs).HasColumnName("SoLanXS");

            entity.HasOne(d => d.MaKhoaNavigation).WithMany(p => p.SinhViens)
                .HasForeignKey(d => d.MaKhoa)
                .HasConstraintName("FK__SinhVien__MaKhoa__398D8EEE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
