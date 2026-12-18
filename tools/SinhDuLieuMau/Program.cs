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

record Dong(string Slug, int Soi, int Cam, int Gio, int Nhung, int Phoi, string Hex,
            double H, double S, double L, int Diem, string MucBen, string Nguon, string GhiChu);
