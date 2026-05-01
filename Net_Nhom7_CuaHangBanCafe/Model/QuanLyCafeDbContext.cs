using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Net_Nhom7_CuaHangBanCafe.Model;

public partial class QuanLyCafeDbContext : DbContext
{
    public QuanLyCafeDbContext()
    {
    }

    public QuanLyCafeDbContext(DbContextOptions<QuanLyCafeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Ban> Bans { get; set; }

    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<NguyenLieu> NguyenLieus { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TableFood> TableFoods { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=QuanLyCafe_DB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Username).HasName("PK__Account__536C85E5F11525DA");

            entity.ToTable("Account");

            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password).IsUnicode(false);
            entity.Property(e => e.PhanQuyen).HasMaxLength(50);

            entity.HasOne(d => d.IdNhanVienNavigation).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.IdNhanVien)
                .HasConstraintName("FK__Account__IdNhanV__45F365D3");
        });

        modelBuilder.Entity<Ban>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ban__3214EC07FC81FEB1");

            entity.ToTable("Ban");

            entity.Property(e => e.TenBan).HasMaxLength(100);
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<ChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietH__3214EC0790FB98CE");

            entity.ToTable("ChiTietHoaDon");

            entity.Property(e => e.SoLuong).HasDefaultValue(1);

            entity.HasOne(d => d.IdHoaDonNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.IdHoaDon)
                .HasConstraintName("FK__ChiTietHo__IdHoa__5441852A");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.IdSanPham)
                .HasConstraintName("FK__ChiTietHo__IdSan__5535A963");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DanhMuc__3214EC07B23C4DAC");

            entity.ToTable("DanhMuc");

            entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HoaDon__3214EC07955C5B19");

            entity.ToTable("HoaDon");

            entity.Property(e => e.NgayRa).HasColumnType("datetime");
            entity.Property(e => e.NgayVao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasDefaultValue(0);
            entity.Property(e => e.TongTien).HasDefaultValue(0.0);

            entity.HasOne(d => d.IdBanNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdBan)
                .HasConstraintName("FK__HoaDon__IdBan__4E88ABD4");

            entity.HasOne(d => d.IdNhanVienNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdNhanVien)
                .HasConstraintName("FK__HoaDon__IdNhanVi__4F7CD00D");
        });

        modelBuilder.Entity<NguyenLieu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NguyenLi__3214EC07A6706455");

            entity.ToTable("NguyenLieu");

            entity.Property(e => e.DonViTinh).HasMaxLength(50);
            entity.Property(e => e.IdNcc).HasColumnName("IdNCC");
            entity.Property(e => e.SoLuongTon).HasDefaultValue(0.0);
            entity.Property(e => e.TenNguyenLieu).HasMaxLength(200);

            entity.HasOne(d => d.IdNccNavigation).WithMany(p => p.NguyenLieus)
                .HasForeignKey(d => d.IdNcc)
                .HasConstraintName("FK__NguyenLie__IdNCC__403A8C7D");
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhaCungC__3214EC07DD092189");

            entity.ToTable("NhaCungCap");

            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenNcc)
                .HasMaxLength(200)
                .HasColumnName("TenNCC");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhanVien__3214EC07FBDCAF04");

            entity.ToTable("NhanVien");

            entity.Property(e => e.ChucVu).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenNhanVien).HasMaxLength(200);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Đang làm việc");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham__3214EC07417CC7A2");

            entity.ToTable("SanPham");

            entity.Property(e => e.Gia).HasDefaultValue(0.0);
            entity.Property(e => e.TenSanPham).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.IdDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdDanhMuc)
                .HasConstraintName("FK__SanPham__IdDanhM__398D8EEE");
        });

        modelBuilder.Entity<TableFood>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TableFoo__3214EC07583132A5");

            entity.ToTable("TableFood");

            entity.Property(e => e.TenBan).HasMaxLength(100);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Trống");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
