using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<NhomMau> NhomMaus => Set<NhomMau>();
    public DbSet<LoaiSoi> LoaiSois => Set<LoaiSoi>();
    public DbSet<ChatCamMau> ChatCamMaus => Set<ChatCamMau>();
    public DbSet<NguyenLieu> NguyenLieus => Set<NguyenLieu>();
    public DbSet<MauThuNghiem> MauThuNghiems => Set<MauThuNghiem>();
    public DbSet<MauThuNghiemThanhPhan> MauThuNghiemThanhPhans => Set<MauThuNghiemThanhPhan>();
    public DbSet<MoHinhMl> MoHinhMls => Set<MoHinhMl>();
    public DbSet<KetQuaDuDoan> KetQuaDuDoans => Set<KetQuaDuDoan>();
    public DbSet<SoTayCongThuc> SoTayCongThucs => Set<SoTayCongThuc>();
    public DbSet<QuanTriVien> QuanTriViens => Set<QuanTriVien>();
    public DbSet<CacheApiNgoai> CacheApiNgoais => Set<CacheApiNgoai>();
    public DbSet<ChatNhatKy> ChatNhatKys => Set<ChatNhatKy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NhomMau>(e =>
        {
            e.ToTable("nhom_mau");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Ma).HasColumnName("ma").IsRequired();
            e.Property(x => x.Ten).HasColumnName("ten").IsRequired();
            e.Property(x => x.ThuTu).HasColumnName("thu_tu").HasDefaultValue((short)0);
            e.HasIndex(x => x.Ma).IsUnique();
        });

        modelBuilder.Entity<LoaiSoi>(e =>
        {
            e.ToTable("loai_soi");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Ma).HasColumnName("ma").IsRequired();
            e.Property(x => x.Ten).HasColumnName("ten").IsRequired();
            e.Property(x => x.MoTa).HasColumnName("mo_ta");
            e.Property(x => x.HeSoHapThu).HasColumnName("he_so_hap_thu").HasPrecision(4, 2);
            e.Property(x => x.DiemCongBen).HasColumnName("diem_cong_ben");
            e.Property(x => x.DoBong).HasColumnName("do_bong").HasPrecision(3, 2);
            e.Property(x => x.DoCung).HasColumnName("do_cung").HasPrecision(3, 2);
            e.Property(x => x.DoTho).HasColumnName("do_tho").HasPrecision(3, 2);
            e.Property(x => x.BuocDet).HasColumnName("buoc_det").HasPrecision(4, 1);
            e.HasIndex(x => x.Ma).IsUnique();
        });

        modelBuilder.Entity<ChatCamMau>(e =>
        {
            e.ToTable("chat_cam_mau");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Ma).HasColumnName("ma").IsRequired();
            e.Property(x => x.Ten).HasColumnName("ten").IsRequired();
            e.Property(x => x.MoTa).HasColumnName("mo_ta");
            e.Property(x => x.LechHue).HasColumnName("lech_hue");
            e.Property(x => x.LechBaoHoa).HasColumnName("lech_bao_hoa");
            e.Property(x => x.LechSang).HasColumnName("lech_sang");
            e.Property(x => x.LechBen).HasColumnName("lech_ben");
            e.Property(x => x.GhiChuHoaHoc).HasColumnName("ghi_chu_hoa_hoc");
            e.HasIndex(x => x.Ma).IsUnique();
        });

        modelBuilder.Entity<NguyenLieu>(e =>
        {
            e.ToTable("nguyen_lieu");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.Slug).HasColumnName("slug").IsRequired();
            e.Property(x => x.Ten).HasColumnName("ten").IsRequired();
            e.Property(x => x.TenKhoaHoc).HasColumnName("ten_khoa_hoc");
            e.Property(x => x.BoPhanDung).HasColumnName("bo_phan_dung").IsRequired();
            e.Property(x => x.VungMien).HasColumnName("vung_mien");
            e.Property(x => x.NhomMauId).HasColumnName("nhom_mau_id");
            e.Property(x => x.MaHexGoc).HasColumnName("ma_hex_goc").HasColumnType("char(7)").IsRequired();
            e.Property(x => x.TomTat).HasColumnName("tom_tat").IsRequired();
            e.Property(x => x.CauChuyen).HasColumnName("cau_chuyen");
            e.Property(x => x.DacDiemSacDo).HasColumnName("dac_diem_sac_do");
            e.Property(x => x.CamGiacBeMat).HasColumnName("cam_giac_be_mat");
            e.Property(x => x.LuuYChamSoc).HasColumnName("luu_y_cham_soc");
            e.Property(x => x.ChatCamMauMacDinhId).HasColumnName("chat_cam_mau_mac_dinh_id");
            e.Property(x => x.GioNgamMacDinh).HasColumnName("gio_ngam_mac_dinh").HasDefaultValue((short)6);
            e.Property(x => x.SoLanNhungMacDinh).HasColumnName("so_lan_nhung_mac_dinh").HasDefaultValue((short)3);
            e.Property(x => x.TyLeTrenKg).HasColumnName("ty_le_tren_kg");
            e.Property(x => x.KhoangNhietDo).HasColumnName("khoang_nhiet_do");
            e.Property(x => x.GhiChuCamMau).HasColumnName("ghi_chu_cam_mau");
            e.Property(x => x.DiemBenCoSo).HasColumnName("diem_ben_co_so");
            e.Property(x => x.MucBenCoSo).HasColumnName("muc_ben_co_so").IsRequired();
            e.Property(x => x.ThangThuHai).HasColumnName("thang_thu_hai").HasColumnType("smallint[]").HasDefaultValueSql("'{}'");
            e.Property(x => x.InaturalistTaxonId).HasColumnName("inaturalist_taxon_id");
            e.Property(x => x.AnhUrl).HasColumnName("anh_url");
            e.Property(x => x.LaDoNguoiDungThem).HasColumnName("la_do_nguoi_dung_them").HasDefaultValue(false);
            e.Property(x => x.DaXoa).HasColumnName("da_xoa").HasDefaultValue(false);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            e.HasIndex(x => x.Slug).IsUnique();
            e.HasOne(x => x.NhomMau)
                .WithMany(n => n.NguyenLieus)
                .HasForeignKey(x => x.NhomMauId);
            e.HasOne(x => x.ChatCamMauMacDinh)
                .WithMany()
                .HasForeignKey(x => x.ChatCamMauMacDinhId);
        });

        modelBuilder.Entity<MauThuNghiem>(e =>
        {
            e.ToTable("mau_thu_nghiem");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.NguyenLieuId).HasColumnName("nguyen_lieu_id");
            e.Property(x => x.LoaiSoiId).HasColumnName("loai_soi_id");
            e.Property(x => x.ChatCamMauId).HasColumnName("chat_cam_mau_id");
            e.Property(x => x.GioNgam).HasColumnName("gio_ngam");
            e.Property(x => x.SoLanNhung).HasColumnName("so_lan_nhung");
            e.Property(x => x.MucPhoiSang).HasColumnName("muc_phoi_sang");
            e.Property(x => x.TyLeGhiChu).HasColumnName("ty_le_ghi_chu");
            e.Property(x => x.MaHexKetQua).HasColumnName("ma_hex_ket_qua").HasColumnType("char(7)").IsRequired();
            e.Property(x => x.H).HasColumnName("h").HasPrecision(5, 1);
            e.Property(x => x.S).HasColumnName("s").HasPrecision(4, 1);
            e.Property(x => x.L).HasColumnName("l").HasPrecision(4, 1);
            e.Property(x => x.DiemBen).HasColumnName("diem_ben");
            e.Property(x => x.MucBen).HasColumnName("muc_ben").IsRequired();
            e.Property(x => x.Nguon).HasColumnName("nguon").IsRequired();
            e.Property(x => x.TrangThai).HasColumnName("trang_thai").HasDefaultValue("da_duyet");
            e.Property(x => x.CheDo).HasColumnName("che_do").HasDefaultValue("don");
            e.Property(x => x.AnonId).HasColumnName("anon_id");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            e.HasOne(x => x.NguyenLieu)
                .WithMany(n => n.MauThuNghiems)
                .HasForeignKey(x => x.NguyenLieuId);
            e.HasOne(x => x.LoaiSoi).WithMany().HasForeignKey(x => x.LoaiSoiId);
            e.HasOne(x => x.ChatCamMau).WithMany().HasForeignKey(x => x.ChatCamMauId);
        });

        modelBuilder.Entity<MauThuNghiemThanhPhan>(e =>
        {
            e.ToTable("mau_thu_nghiem_thanh_phan");
            e.HasKey(x => new { x.MauThuNghiemId, x.ThuTu });
            e.Property(x => x.MauThuNghiemId).HasColumnName("mau_thu_nghiem_id");
            e.Property(x => x.ThuTu).HasColumnName("thu_tu");
            e.Property(x => x.NguyenLieuId).HasColumnName("nguyen_lieu_id");
            e.Property(x => x.TiLe).HasColumnName("ti_le");
            e.Property(x => x.SoLanNhung).HasColumnName("so_lan_nhung");

            e.HasOne(x => x.MauThuNghiem)
                .WithMany(m => m.ThanhPhans)
                .HasForeignKey(x => x.MauThuNghiemId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.NguyenLieu)
                .WithMany()
                .HasForeignKey(x => x.NguyenLieuId);
        });

        modelBuilder.Entity<MoHinhMl>(e =>
        {
            e.ToTable("mo_hinh_ml");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.PhienBan).HasColumnName("phien_ban").IsRequired();
            e.Property(x => x.ThuatToan).HasColumnName("thuat_toan").IsRequired();
            e.Property(x => x.SoMau).HasColumnName("so_mau");
            e.Property(x => x.MaeMau).HasColumnName("mae_mau").HasPrecision(5, 2);
            e.Property(x => x.DoChinhXac).HasColumnName("do_chinh_xac").HasPrecision(5, 4);
            e.Property(x => x.MaTranNhamLan).HasColumnName("ma_tran_nham_lan").HasColumnType("jsonb");
            e.Property(x => x.ThamSo).HasColumnName("tham_so").HasColumnType("jsonb").IsRequired();
            e.Property(x => x.DangDung).HasColumnName("dang_dung").HasDefaultValue(false);
            e.Property(x => x.HuanLuyenLuc).HasColumnName("huan_luyen_luc").HasDefaultValueSql("now()");
            e.HasIndex(x => x.PhienBan).IsUnique();
        });

        modelBuilder.Entity<KetQuaDuDoan>(e =>
        {
            e.ToTable("ket_qua_du_doan");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.AnonId).HasColumnName("anon_id");
            e.Property(x => x.NguyenLieuId).HasColumnName("nguyen_lieu_id");
            e.Property(x => x.LoaiSoiId).HasColumnName("loai_soi_id");
            e.Property(x => x.ChatCamMauId).HasColumnName("chat_cam_mau_id");
            e.Property(x => x.GioNgam).HasColumnName("gio_ngam");
            e.Property(x => x.SoLanNhung).HasColumnName("so_lan_nhung");
            e.Property(x => x.MucPhoiSang).HasColumnName("muc_phoi_sang");
            e.Property(x => x.MoHinhId).HasColumnName("mo_hinh_id");
            e.Property(x => x.HexDuDoan).HasColumnName("hex_du_doan").HasColumnType("char(7)").IsRequired();
            e.Property(x => x.HexPhaiMau).HasColumnName("hex_phai_mau").HasColumnType("char(7)").IsRequired();
            e.Property(x => x.TenSacDo).HasColumnName("ten_sac_do");
            e.Property(x => x.DiemBen).HasColumnName("diem_ben");
            e.Property(x => x.MucBen).HasColumnName("muc_ben").IsRequired();
            e.Property(x => x.XacSuatBen).HasColumnName("xac_suat_ben").HasColumnType("jsonb").IsRequired();
            e.Property(x => x.AnhHuong).HasColumnName("anh_huong").HasColumnType("jsonb").IsRequired();
            e.Property(x => x.CheDo).HasColumnName("che_do").HasDefaultValue("don");
            e.Property(x => x.ThanhPhan).HasColumnName("thanh_phan").HasColumnType("jsonb");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            e.HasOne(x => x.NguyenLieu).WithMany().HasForeignKey(x => x.NguyenLieuId);
            e.HasOne(x => x.LoaiSoi).WithMany().HasForeignKey(x => x.LoaiSoiId);
            e.HasOne(x => x.ChatCamMau).WithMany().HasForeignKey(x => x.ChatCamMauId);
            e.HasOne(x => x.MoHinh).WithMany().HasForeignKey(x => x.MoHinhId);
        });

        modelBuilder.Entity<SoTayCongThuc>(e =>
        {
            e.ToTable("so_tay_cong_thuc");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.AnonId).HasColumnName("anon_id");
            e.Property(x => x.TieuDe).HasColumnName("tieu_de").IsRequired();
            e.Property(x => x.NguyenLieuId).HasColumnName("nguyen_lieu_id");
            e.Property(x => x.LoaiSoiId).HasColumnName("loai_soi_id");
            e.Property(x => x.ChatCamMauId).HasColumnName("chat_cam_mau_id");
            e.Property(x => x.GioNgam).HasColumnName("gio_ngam");
            e.Property(x => x.SoLanNhung).HasColumnName("so_lan_nhung");
            e.Property(x => x.MucPhoiSang).HasColumnName("muc_phoi_sang");
            e.Property(x => x.HexDuDoan).HasColumnName("hex_du_doan").HasColumnType("char(7)").IsRequired();
            e.Property(x => x.TenSacDo).HasColumnName("ten_sac_do");
            e.Property(x => x.MucBen).HasColumnName("muc_ben").IsRequired();
            e.Property(x => x.GhiChuCaNhan).HasColumnName("ghi_chu_ca_nhan");
            e.Property(x => x.KetQuaDuDoanId).HasColumnName("ket_qua_du_doan_id");
            e.Property(x => x.CheDo).HasColumnName("che_do").HasDefaultValue("don");
            e.Property(x => x.ThanhPhan).HasColumnName("thanh_phan").HasColumnType("jsonb");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            e.HasOne(x => x.NguyenLieu).WithMany().HasForeignKey(x => x.NguyenLieuId);
            e.HasOne(x => x.LoaiSoi).WithMany().HasForeignKey(x => x.LoaiSoiId);
            e.HasOne(x => x.ChatCamMau).WithMany().HasForeignKey(x => x.ChatCamMauId);
            e.HasOne(x => x.KetQuaDuDoan).WithMany().HasForeignKey(x => x.KetQuaDuDoanId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<QuanTriVien>(e =>
        {
            e.ToTable("quan_tri_vien");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.Email).HasColumnName("email").IsRequired();
            e.Property(x => x.MatKhauHash).HasColumnName("mat_khau_hash").IsRequired();
            e.Property(x => x.HoTen).HasColumnName("ho_ten").IsRequired();
            e.Property(x => x.VaiTro).HasColumnName("vai_tro").HasDefaultValue("quan_tri");
            e.Property(x => x.SoLanSai).HasColumnName("so_lan_sai").HasDefaultValue((short)0);
            e.Property(x => x.KhoaDen).HasColumnName("khoa_den");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<CacheApiNgoai>(e =>
        {
            e.ToTable("cache_api_ngoai");
            e.HasKey(x => x.Khoa);
            e.Property(x => x.Khoa).HasColumnName("khoa");
            e.Property(x => x.NoiDung).HasColumnName("noi_dung").HasColumnType("jsonb").IsRequired();
            e.Property(x => x.HetHan).HasColumnName("het_han");
            e.Property(x => x.LaDuPhong).HasColumnName("la_du_phong").HasDefaultValue(false);
        });

        modelBuilder.Entity<ChatNhatKy>(e =>
        {
            e.ToTable("chat_nhat_ky");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.AnonId).HasColumnName("anon_id");
            e.Property(x => x.TrangNguon).HasColumnName("trang_nguon");
            e.Property(x => x.CauHoi).HasColumnName("cau_hoi").IsRequired();
            e.Property(x => x.TraLoi).HasColumnName("tra_loi");
            e.Property(x => x.SoTokenVao).HasColumnName("so_token_vao");
            e.Property(x => x.SoTokenRa).HasColumnName("so_token_ra");
            e.Property(x => x.BiTuChoi).HasColumnName("bi_tu_choi").HasDefaultValue(false);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        });
    }
}
