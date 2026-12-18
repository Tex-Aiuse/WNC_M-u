// =====================================================================
// SinhDuLieuMau · Sắc Thảo Mộc · T-106
// Sinh db/04-seed-mau-thu-nghiem.sql gồm:
//   - ~400 dòng nguon='tong_hop'  : mô hình chuyên gia + nhiễu (seed cố định 42)
//   - >= 30 dòng nguon='du_lieu_goc': đọc từ du-lieu-goc.csv (nhập tay từ tài liệu)
// Chạy:  dotnet run --project tools/SinhDuLieuMau
// Xem 05-ML-SPEC.md §2.
// LƯU Ý: công thức bên dưới viết theo mô tả trong spec. Hãy đối chiếu/port hệ số từ
//        dyePrediction.ts của prototype rồi chỉnh ModelChuyenGia() cho khớp.
// =====================================================================
using System.Globalization;
using System.Text;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Ml;
using SacThaoMoc.Core.Services;

if (args.Contains("--v2"))
{
    return SinhDuLieuPhaV2(TimThuMucGoc());
}

const int Seed = 42;
const int SoMauTongHop = 400;

// Giới hạn trên mỗi mức bền (tránh lệch lớp) và mỗi nguyên liệu (tránh một loại chiếm hết mẫu).
// Yêu cầu T-106: mỗi mức bền >= 15% tổng số dòng (kiểm tra cuối chương trình).
var gioiHanLop = new Dictionary<string, int> { ["cao"] = 150, ["vua"] = 150, ["nhay_cam"] = 200 };
const int GioiHanMoiNguyenLieu = 40;

// ---- Dữ liệu tra cứu: PHẢI khớp db/02-seed-lookup.sql và db/03-seed-nguyen-lieu.sql ----
var nguyenLieu = new (string Slug, string Hex, int DiemBenCoSo)[]
{
    ("cham-tu-nhien", "#284664", 84), ("cham-la-nho", "#2F4F82", 80), ("cay-lam", "#3A6A8F", 74),
    ("nghe-vang", "#CF8E26", 52),     ("vo-luu-kho", "#B68934", 78),  ("cuc-van-tho", "#D8A23B", 67),
    ("cu-nau", "#7A472B", 88),        ("la-bang-gia", "#8E7347", 76), ("mac-nua", "#4A3B32", 82),
    ("canh-hong-co", "#B66F75", 60),  ("go-vang-to-moc", "#9E3E4B", 71), ("dau-biec", "#6B5CA5", 38),
};

// id, ma, he_so_hap_thu, diem_cong_ben
var soi = new (int Id, string Ma, double HapThu, int CongBen)[]
{
    (1, "lua", 1.08, 6), (2, "lanh", 0.96, 2), (3, "cotton", 0.92, 0), (4, "gai", 1.02, 5),
};

// id, ma, lech_hue, lech_bao_hoa, lech_sang, lech_ben
var camMau = new (int Id, string Ma, double Hue, double BaoHoa, double Sang, double Ben)[]
{
    (1, "phen-chua", 2, 6, 2, 14), (2, "nuoc-tro", -9, 4, -5, 10),
    (3, "bun-sat", 14, -18, -18, 18), (4, "khong", 0, -6, 7, -10),
};

int[] gioNgam = { 2, 6, 12, 24 };
int[] soLanNhung = { 1, 2, 3, 4, 6 };
int[] mucPhoi = { 1, 2, 3, 4, 5 };

var inv = CultureInfo.InvariantCulture;
var rng = new Random(Seed);

// ---------------- Sinh dữ liệu tổng hợp ----------------
var tongHop = new List<Dong>();
var daCo = gioiHanLop.Keys.ToDictionary(k => k, _ => 0);
var daCoNl = nguyenLieu.ToDictionary(x => x.Slug, _ => 0);
int vong = 0;
while (tongHop.Count < SoMauTongHop)
{
    if (++vong > 200000) throw new InvalidOperationException("Không đủ mẫu thỏa giới hạn – hãy chỉnh công thức/giới hạn.");

    // phân tầng: xoay vòng nguyên liệu, các biến còn lại chọn ngẫu nhiên
    var nl = nguyenLieu[vong % nguyenLieu.Length];
    if (daCoNl[nl.Slug] >= GioiHanMoiNguyenLieu) continue;
    var s = soi[rng.Next(soi.Length)];
    var c = camMau[rng.Next(camMau.Length)];
    int gio = gioNgam[rng.Next(gioNgam.Length)];
    int nhung = soLanNhung[rng.Next(soLanNhung.Length)];
    int phoi = mucPhoi[rng.Next(mucPhoi.Length)];

    var (h, sat, l, diem) = ModelChuyenGia(nl.Hex, nl.DiemBenCoSo, s, c, gio, nhung, phoi);

    // nhiễu chuẩn: H ±4°, S ±4, L ±3, điểm bền ±5
    h = ((h + Chuan(rng) * 4) % 360 + 360) % 360;
    sat = Math.Clamp(sat + Chuan(rng) * 4, 0, 100);
    l = Math.Clamp(l + Chuan(rng) * 3, 0, 100);
    int diemInt = (int)Math.Round(Math.Clamp(diem + Chuan(rng) * 5, 0, 100));

    string muc = MucBen(diemInt);
    if (daCo[muc] >= gioiHanLop[muc]) continue; // lớp này đã đầy
    daCo[muc]++;
    daCoNl[nl.Slug]++;

    tongHop.Add(new Dong(nl.Slug, s.Id, c.Id, gio, nhung, phoi,
        HslSangHex(h, sat, l), Math.Round(h, 1), Math.Round(sat, 1), Math.Round(l, 1),
        diemInt, muc, "tong_hop", "Sinh từ mô hình chuyên gia + nhiễu (seed 42)"));
}

// ---------------- Đọc dữ liệu gốc nhập tay ----------------
var goc = new List<Dong>();
string csvPath = Path.Combine(AppContext.BaseDirectory, "du-lieu-goc.csv");
string csvNguon = Path.Combine(TimThuMucGoc(), "tools", "SinhDuLieuMau", "du-lieu-goc.csv");
if (File.Exists(csvNguon)) csvPath = csvNguon; // ưu tiên file nguồn để sửa xong chạy lại ngay
int soDong = 0;
foreach (var raw in File.ReadAllLines(csvPath, Encoding.UTF8))
{
    soDong++;
    var line = raw.Trim();
    if (line.Length == 0 || line.StartsWith('#')) continue;
    var p = line.Split(',', 9); // ghi_chu có thể chứa dấu phẩy
    if (p.Length < 9) throw new FormatException($"du-lieu-goc.csv dòng {soDong}: cần 9 cột.");
    var nl = nguyenLieu.FirstOrDefault(x => x.Slug == p[0].Trim());
    if (nl.Slug == null) throw new FormatException($"dòng {soDong}: slug '{p[0]}' không có trong danh sách nguyên liệu.");
    var s = soi.FirstOrDefault(x => x.Ma == p[1].Trim());
    if (s.Ma == null) throw new FormatException($"dòng {soDong}: sợi '{p[1]}' không hợp lệ.");
    var c = camMau.FirstOrDefault(x => x.Ma == p[2].Trim());
    if (c.Ma == null) throw new FormatException($"dòng {soDong}: chất cầm màu '{p[2]}' không hợp lệ.");
    int gio = int.Parse(p[3], inv), nhung = int.Parse(p[4], inv), phoi = int.Parse(p[5], inv);
    string hex = p[6].Trim().ToUpperInvariant();
    int diem = int.Parse(p[7], inv);
    string ghiChu = p[8].Trim();
    if (gio is < 1 or > 24 || nhung is < 1 or > 6 || phoi is < 1 or > 5 || diem is < 0 or > 100)
        throw new FormatException($"dòng {soDong}: giá trị ngoài miền cho phép.");
    if (ghiChu.Length == 0) throw new FormatException($"dòng {soDong}: ghi_chu (nguồn) là bắt buộc.");
    var (h, sat, l) = HexSangHsl(hex);
    goc.Add(new Dong(nl.Slug, s.Id, c.Id, gio, nhung, phoi, hex, Math.Round(h, 1), Math.Round(sat, 1), Math.Round(l, 1),
        diem, MucBen(diem), "du_lieu_goc", ghiChu));
}

// ---------------- Ghi file SQL ----------------
string outPath = args.Length > 0 ? args[0] : Path.Combine(TimThuMucGoc(), "db", "04-seed-mau-thu-nghiem.sql");
var sb = new StringBuilder();
sb.AppendLine("-- =====================================================================");
sb.AppendLine("-- 04-seed-mau-thu-nghiem.sql · Sắc Thảo Mộc · Dữ liệu huấn luyện (T-106)");
sb.AppendLine("-- FILE SINH TỰ ĐỘNG bởi tools/SinhDuLieuMau (seed 42) – đừng sửa tay, hãy sửa tool rồi chạy lại.");
sb.AppendLine($"-- tong_hop: {tongHop.Count} dòng · du_lieu_goc: {goc.Count} dòng");
sb.AppendLine("-- Phải chạy SAU 03-seed-nguyen-lieu.sql (cần nguyen_lieu, loai_soi, chat_cam_mau).");
sb.AppendLine("-- Chạy lại được nhiều lần: chỉ xóa các dòng nguon = tong_hop / du_lieu_goc.");
sb.AppendLine("-- =====================================================================");
sb.AppendLine();
sb.AppendLine("delete from mau_thu_nghiem where nguon in ('tong_hop', 'du_lieu_goc');");
sb.AppendLine();
GhiKhoi(sb, "du_lieu_goc", goc);
GhiKhoi(sb, "tong_hop", tongHop);
File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));

var tatCa = tongHop.Concat(goc).ToList();
Console.WriteLine($"Đã ghi {outPath}");
Console.WriteLine($"  tong_hop = {tongHop.Count} · du_lieu_goc = {goc.Count}");
foreach (var g in tatCa.GroupBy(d => d.MucBen).OrderBy(g => g.Key))
    Console.WriteLine($"  muc_ben {g.Key,-9}: {g.Count(),4} ({100.0 * g.Count() / tatCa.Count:F1}%)");
foreach (var g in tatCa.GroupBy(d => d.MucBen))
    if (g.Count() < 0.15 * tatCa.Count)
        Console.WriteLine($"CANH BAO: muc_ben {g.Key} < 15% – hãy chỉnh công thức/giới hạn.");
if (goc.Count < 30)
    Console.WriteLine($"CANH BAO: du_lieu_goc mới có {goc.Count}/30 dòng – hãy nhập thêm vào tools/SinhDuLieuMau/du-lieu-goc.csv rồi chạy lại.");
return 0;

// ======================= HÀM =======================

// Mô hình chuyên gia (xấp xỉ dyePrediction.ts) → (H, S, L, điểm bền) trước nhiễu
static (double H, double S, double L, double Diem) ModelChuyenGia(
    string hexGoc, int diemBenCoSo,
    (int Id, string Ma, double HapThu, int CongBen) soi,
    (int Id, string Ma, double Hue, double BaoHoa, double Sang, double Ben) cam,
    int gio, int nhung, int phoi)
{
    var (h0, s0, l0) = HexSangHsl(hexGoc);
    double ngam = 1 - Math.Exp(-gio / 7.0);        // 2h≈0.25 · 6h≈0.58 · 12h≈0.82 · 24h≈0.97
    double lan = 1 - Math.Exp(-0.55 * nhung);      // 1≈0.42 · 3≈0.81 · 6≈0.96
    double dam = Math.Min(1.15, soi.HapThu * (0.4 * ngam + 0.6 * lan)); // độ đậm 0..~1.1

    // Độ bền: nền + sợi + chất cầm màu + công sức nhuộm − phơi sáng (nguyên liệu càng yếu càng phai nhanh)
    double ben = diemBenCoSo + soi.CongBen + cam.Ben + 3.0 * ngam + 1.0 * (nhung - 1)
               - (phoi - 1) * 20.0 * (1.1 - diemBenCoSo / 100.0);
    ben = Math.Clamp(ben, 0, 100);
    double phai = (phoi - 1) * (1 - ben / 100.0); // mức phai do phơi/giặt

    double h = h0 + cam.Hue;
    double s = Math.Clamp(s0 * (0.45 + 0.65 * dam) + cam.BaoHoa - 5.0 * phai, 0, 100);
    double l = Math.Clamp(l0 + (1 - Math.Min(dam, 1.0)) * (92 - l0) * 0.55 + cam.Sang + 2.5 * phai, 0, 100);
    return ((h % 360 + 360) % 360, s, l, ben);
}

static string MucBen(int diem) => diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";

// Box–Muller: số ngẫu nhiên chuẩn N(0,1)
static double Chuan(Random r)
{
    double u1 = 1.0 - r.NextDouble(), u2 = r.NextDouble();
    return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
}

static (double H, double S, double L) HexSangHsl(string hex)
{
    hex = hex.TrimStart('#');
    double r = Convert.ToInt32(hex[..2], 16) / 255.0, g = Convert.ToInt32(hex[2..4], 16) / 255.0, b = Convert.ToInt32(hex[4..6], 16) / 255.0;
    double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
    double l = (max + min) / 2, h = 0, s = 0;
    if (d > 1e-9)
    {
        s = d / (1 - Math.Abs(2 * l - 1));
        if (max == r) h = 60 * (((g - b) / d) % 6);
        else if (max == g) h = 60 * ((b - r) / d + 2);
        else h = 60 * ((r - g) / d + 4);
        if (h < 0) h += 360;
    }
    return (h, s * 100, l * 100);
}

static string HslSangHex(double h, double s, double l)
{
    s /= 100; l /= 100;
    double c = (1 - Math.Abs(2 * l - 1)) * s, x = c * (1 - Math.Abs(h / 60 % 2 - 1)), m = l - c / 2;
    (double r, double g, double b) = (int)(h / 60) switch
    {
        0 => (c, x, 0.0), 1 => (x, c, 0.0), 2 => (0.0, c, x),
        3 => (0.0, x, c), 4 => (x, 0.0, c), _ => (c, 0.0, x),
    };
    int R = (int)Math.Round((r + m) * 255), G = (int)Math.Round((g + m) * 255), B = (int)Math.Round((b + m) * 255);
    return $"#{R:X2}{G:X2}{B:X2}";
}

static string TimThuMucGoc()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null && !dir.GetFiles("*.sln").Any()) dir = dir.Parent;
    if (dir == null) dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    return dir.FullName;
}

static void GhiKhoi(StringBuilder sb, string nguon, List<Dong> ds)
{
    if (ds.Count == 0) { sb.AppendLine($"-- (chưa có dòng nào cho nguon = {nguon})").AppendLine(); return; }
    var inv = CultureInfo.InvariantCulture;
    sb.AppendLine($"-- ===== {nguon} ({ds.Count}) =====");
    sb.AppendLine("insert into mau_thu_nghiem");
    sb.AppendLine("  (nguyen_lieu_id, loai_soi_id, chat_cam_mau_id, gio_ngam, so_lan_nhung, muc_phoi_sang,");
    sb.AppendLine("   ma_hex_ket_qua, h, s, l, diem_ben, muc_ben, nguon, trang_thai, ghi_chu)");
    sb.AppendLine("select nl.id, v.soi, v.cam, v.gio, v.nhung, v.phoi, v.hex, v.h, v.s, v.l, v.diem, v.muc, v.nguon, 'da_duyet', v.ghi_chu");
    sb.AppendLine("from (values");
    for (int i = 0; i < ds.Count; i++)
    {
        var d = ds[i];
        string ghi = d.GhiChu.Replace("'", "''");
        sb.Append($"  ('{d.Slug}', {d.Soi}, {d.Cam}, {d.Gio}, {d.Nhung}, {d.Phoi}, '{d.Hex}', ")
          .Append($"{d.H.ToString("0.0", inv)}, {d.S.ToString("0.0", inv)}, {d.L.ToString("0.0", inv)}, {d.Diem}, '{d.MucBen}', '{nguon}', '{ghi}')")
          .AppendLine(i < ds.Count - 1 ? "," : "");
    }
    sb.AppendLine(") as v(slug, soi, cam, gio, nhung, phoi, hex, h, s, l, diem, muc, nguon, ghi_chu)");
    sb.AppendLine("join nguyen_lieu nl on nl.slug = v.slug;");
    sb.AppendLine();
}

static int SinhDuLieuPhaV2(string root)
{
    var inv = CultureInfo.InvariantCulture;
    var rng = new Random(2026);

    var nlList = new NguyenLieu[]
    {
        new() { Slug = "cham-tu-nhien", Ten = "Lá Chàm Bản Địa", MaHexGoc = "#284664", DiemBenCoSo = 84 },
        new() { Slug = "cham-la-nho", Ten = "Chàm Lá Nhỏ", MaHexGoc = "#2F4F82", DiemBenCoSo = 80 },
        new() { Slug = "cay-lam", Ten = "Cây Lam", MaHexGoc = "#3A6A8F", DiemBenCoSo = 74 },
        new() { Slug = "nghe-vang", Ten = "Củ Nghệ Vàng", MaHexGoc = "#CF8E26", DiemBenCoSo = 52 },
        new() { Slug = "vo-luu-kho", Ten = "Vỏ Lựu Phơi Khô", MaHexGoc = "#B68934", DiemBenCoSo = 78 },
        new() { Slug = "cuc-van-tho", Ten = "Hoa Cúc Vạn Thọ", MaHexGoc = "#D8A23B", DiemBenCoSo = 67 },
        new() { Slug = "cu-nau", Ten = "Củ Nâu Rừng", MaHexGoc = "#7A472B", DiemBenCoSo = 88 },
        new() { Slug = "la-bang-gia", Ten = "Lá Bàng Chín Rụng", MaHexGoc = "#8E7347", DiemBenCoSo = 76 },
        new() { Slug = "mac-nua", Ten = "Quả Mặc Nưa", MaHexGoc = "#4A3B32", DiemBenCoSo = 82 },
        new() { Slug = "canh-hong-co", Ten = "Cánh Hoa Hồng Cổ", MaHexGoc = "#B66F75", DiemBenCoSo = 60 },
        new() { Slug = "go-vang-to-moc", Ten = "Gỗ Vang (Tô Mộc)", MaHexGoc = "#9E3E4B", DiemBenCoSo = 71 },
        new() { Slug = "dau-biec", Ten = "Hoa Đậu Biếc", MaHexGoc = "#6B5CA5", DiemBenCoSo = 38 },
    };
    var nlMap = nlList.ToDictionary(x => x.Slug);

    var sois = new (int Id, string Ma, double HapThu, int CongBen)[]
    {
        (1, "lua", 1.08, 6), (2, "lanh", 0.96, 2), (3, "cotton", 0.92, 0), (4, "gai", 1.02, 5),
    };
    var cams = new (int Id, string Ma, double Hue, double BaoHoa, double Sang, double Ben)[]
    {
        (1, "phen-chua", 2, 6, 2, 14), (2, "nuoc-tro", -9, 4, -5, 10),
        (3, "bun-sat", 14, -18, -18, 18), (4, "khong", 0, -6, 7, -10),
    };

    int[] gioOpts = [2, 6, 12];
    int[] nhungOpts = [1, 2, 3, 4];
    int[] phoiOpts = [1, 2, 3, 4, 5];

    var rows = new List<(Guid Id, string CheDo, string MainSlug, int SoiId, int CamId, int Gio, int Nhung, int Phoi,
        string Hex, double H, double S, double L, int Diem, string Muc, string Nguon, string GhiChu,
        List<(int ThuTu, string Slug, int TiLe, int? NhungLop)> Tps)>();

    // 1. Sinh 320 mẫu phối (160 trộn + 160 chồng lớp)
    for (int i = 0; i < 320; i++)
    {
        string cheDo = i % 2 == 0 ? "tron" : "chong_lop";
        int soTp = rng.NextDouble() < 0.78 ? 2 : 3;
        var picked = nlList.OrderBy(_ => rng.Next()).Take(soTp).ToList();

        var tpResolved = new List<ThanhPhanDaGiai>();
        var tpSql = new List<(int ThuTu, string Slug, int TiLe, int? NhungLop)>();

        if (cheDo == "tron")
        {
            int[] ratios = soTp == 2
                ? new[] { 30, 40, 50, 60, 70 }[rng.Next(5)] is var r1 ? [r1, 100 - r1] : [50, 50]
                : [50, 30, 20];
            int nhung = nhungOpts[rng.Next(nhungOpts.Length)];
            for (int k = 0; k < soTp; k++)
            {
                tpResolved.Add(new ThanhPhanDaGiai(picked[k], ratios[k], nhung));
                tpSql.Add((k + 1, picked[k].Slug, ratios[k], null));
            }
        }
        else
        {
            for (int k = 0; k < soTp; k++)
            {
                int nlLop = nhungOpts[rng.Next(nhungOpts.Length)];
                tpResolved.Add(new ThanhPhanDaGiai(picked[k], 100, nlLop));
                tpSql.Add((k + 1, picked[k].Slug, 100, nlLop));
            }
        }

        var gop = NguyenLieuTongHop.Gop(tpResolved, cheDo);
        var s = sois[rng.Next(sois.Length)];
        var c = cams[rng.Next(cams.Length)];
        int gio = gioOpts[rng.Next(gioOpts.Length)];
        int phoi = phoiOpts[rng.Next(phoiOpts.Length)];
        int nhungChung = (int)Math.Round(tpResolved.Average(x => x.SoLanNhung));

        double ngam = 1 - Math.Exp(-gio / 7.0);
        double lan = 1 - Math.Exp(-0.55 * nhungChung);
        double dam = Math.Min(1.15, s.HapThu * (0.4 * ngam + 0.6 * lan));
        double ben = gop.DiemBenCoSo + s.CongBen + c.Ben + 3.0 * ngam + 1.0 * (nhungChung - 1)
                   - (phoi - 1) * 20.0 * (1.1 - gop.DiemBenCoSo / 100.0);
        ben = Math.Clamp(ben, 0, 100);
        double phai = (phoi - 1) * (1 - ben / 100.0);

        double h = ((gop.H0 + c.Hue + Chuan(rng) * 3) % 360 + 360) % 360;
        double sat = Math.Clamp(gop.S0 * (0.45 + 0.65 * dam) + c.BaoHoa - 5.0 * phai + Chuan(rng) * 3, 0, 100);
        double l = Math.Clamp(gop.L0 + (1 - Math.Min(dam, 1.0)) * (92 - gop.L0) * 0.55 + c.Sang + 2.5 * phai + Chuan(rng) * 2.5, 0, 100);
        int diem = (int)Math.Round(Math.Clamp(ben + Chuan(rng) * 4, 0, 100));
        string hex = ColorMath.HslSangHex(h, sat, l);
        string muc = diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";

        rows.Add((Guid.NewGuid(), cheDo, picked[0].Slug, s.Id, c.Id, gio, nhungChung, phoi,
            hex, Math.Round(h, 1), Math.Round(sat, 1), Math.Round(l, 1), diem, muc,
            "tong_hop", $"Sinh mô hình phối {cheDo} v2 (seed 2026)", tpSql));
    }

    // 2. Đọc du-lieu-goc-pha.csv
    string csvPha = Path.Combine(root, "tools", "SinhDuLieuMau", "du-lieu-goc-pha.csv");
    foreach (var raw in File.ReadAllLines(csvPha, Encoding.UTF8))
    {
        var line = raw.Trim();
        if (line.Length == 0 || line.StartsWith('#')) continue;
        var p = line.Split(',', 10);
        string cheDo = p[0].Trim();
        var tpTokens = p[1].Trim().Split('|');
        var tpSql = new List<(int ThuTu, string Slug, int TiLe, int? NhungLop)>();
        for (int k = 0; k < tpTokens.Length; k++)
        {
            var t = tpTokens[k].Split(':');
            tpSql.Add((k + 1, t[0], int.Parse(t[1], inv), t.Length > 2 ? int.Parse(t[2], inv) : null));
        }

        int soiId = Array.Find(sois, x => x.Ma == p[2].Trim()).Id;
        int camId = Array.Find(cams, x => x.Ma == p[3].Trim()).Id;
        int gio = int.Parse(p[4], inv);
        int nhung = int.Parse(p[5], inv);
        int phoi = int.Parse(p[6], inv);
        string hex = p[7].Trim().ToUpperInvariant();
        int diem = int.Parse(p[8], inv);
        string ghiChu = p[9].Trim();
        var (h, sat, l) = ColorMath.HexSangHsl(hex);
        string muc = diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";

        rows.Add((Guid.NewGuid(), cheDo, tpSql[0].Slug, soiId, camId, gio, nhung, phoi,
            hex, Math.Round(h, 1), Math.Round(sat, 1), Math.Round(l, 1), diem, muc,
            "du_lieu_goc", ghiChu, tpSql));
    }

    var outDir = Path.Combine(root, "db", "v2");
    Directory.CreateDirectory(outDir);
    var outFile = Path.Combine(outDir, "02-seed-mau-pha.sql");
    var sb = new StringBuilder();
    sb.AppendLine("-- =====================================================================");
    sb.AppendLine("-- db/v2/02-seed-mau-pha.sql · Dữ liệu phối nguyên liệu 2.0 (Luồng C4)");
    sb.AppendLine($"-- Tổng: {rows.Count} mẫu phối (tong_hop=320, du_lieu_goc={rows.Count - 320})");
    sb.AppendLine("-- Chạy SAU db/v2/01-migration.sql.");
    sb.AppendLine("-- =====================================================================");
    sb.AppendLine();
    sb.AppendLine("delete from mau_thu_nghiem where che_do in ('tron', 'chong_lop') and nguon in ('tong_hop', 'du_lieu_goc');");
    sb.AppendLine();

    foreach (var r in rows)
    {
        string ghi = r.GhiChu.Replace("'", "''");
        sb.AppendLine("insert into mau_thu_nghiem (id, nguyen_lieu_id, loai_soi_id, chat_cam_mau_id, gio_ngam, so_lan_nhung, muc_phoi_sang, ma_hex_ket_qua, h, s, l, diem_ben, muc_ben, nguon, trang_thai, che_do, ghi_chu)");
        sb.AppendLine($"select '{r.Id}', id, {r.SoiId}, {r.CamId}, {r.Gio}, {r.Nhung}, {r.Phoi}, '{r.Hex}', {r.H.ToString("0.0", inv)}, {r.S.ToString("0.0", inv)}, {r.L.ToString("0.0", inv)}, {r.Diem}, '{r.Muc}', '{r.Nguon}', 'da_duyet', '{r.CheDo}', '{ghi}' from nguyen_lieu where slug = '{r.MainSlug}';");
        foreach (var tp in r.Tps)
        {
            string nlSql = tp.NhungLop.HasValue ? tp.NhungLop.Value.ToString(inv) : "null";
            sb.AppendLine($"insert into mau_thu_nghiem_thanh_phan (mau_thu_nghiem_id, thu_tu, nguyen_lieu_id, ti_le, so_lan_nhung) select '{r.Id}', {tp.ThuTu}, id, {tp.TiLe}, {nlSql} from nguyen_lieu where slug = '{tp.Slug}';");
        }
    }

    File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
    Console.WriteLine($"Đã ghi {outFile}: {rows.Count} mẫu phối ({rows.Count(x => x.CheDo == "tron")} trộn, {rows.Count(x => x.CheDo == "chong_lop")} chồng lớp).");
    return 0;
}

record Dong(string Slug, int Soi, int Cam, int Gio, int Nhung, int Phoi, string Hex,
            double H, double S, double L, int Diem, string MucBen, string Nguon, string GhiChu);
