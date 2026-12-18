// =====================================================================
// DanhGiaMoHinh · Sắc Thảo Mộc · T-526
// Đánh giá mô hình K-NN hồi quy màu + hồi quy logistic softmax (80/20 phân tầng,
// tập du_lieu_goc riêng, baseline và hold-out theo nguyên liệu) phục vụ báo cáo.
// Chạy: dotnet run --project tools/DanhGiaMoHinh
// =====================================================================
using System.Globalization;
using System.Text.RegularExpressions;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Ml;
using SacThaoMoc.Core.Services;

var root = TimThuMucGoc();
var nlPath = Path.Combine(root, "db", "03-seed-nguyen-lieu.sql");
var mauPath = Path.Combine(root, "db", "04-seed-mau-thu-nghiem.sql");

var nguyenLieuMap = DocNguyenLieu(nlPath);
var soiMap = new Dictionary<int, LoaiSoi>
{
    [1] = new() { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm", HeSoHapThu = 1.08m, DiemCongBen = 6, DoBong = 0.72m, DoCung = 0.22m, DoTho = 0.14m, BuocDet = 3.5m },
    [2] = new() { Id = 2, Ma = "lanh", Ten = "Vải lanh", HeSoHapThu = 0.96m, DiemCongBen = 2, DoBong = 0.24m, DoCung = 0.56m, DoTho = 0.55m, BuocDet = 6.2m },
    [3] = new() { Id = 3, Ma = "cotton", Ten = "Cotton thô", HeSoHapThu = 0.92m, DiemCongBen = 0, DoBong = 0.14m, DoCung = 0.44m, DoTho = 0.34m, BuocDet = 4.8m },
    [4] = new() { Id = 4, Ma = "gai", Ten = "Sợi gai", HeSoHapThu = 1.02m, DiemCongBen = 5, DoBong = 0.18m, DoCung = 0.72m, DoTho = 0.78m, BuocDet = 7.5m },
};
var camMap = new Dictionary<int, ChatCamMau>
{
    [1] = new() { Id = 1, Ma = "phen-chua", Ten = "Phèn chua", LechHue = 2, LechBaoHoa = 6, LechSang = 2, LechBen = 14 },
    [2] = new() { Id = 2, Ma = "nuoc-tro", Ten = "Nước tro", LechHue = -9, LechBaoHoa = 4, LechSang = -5, LechBen = 10 },
    [3] = new() { Id = 3, Ma = "bun-sat", Ten = "Bùn sắt", LechHue = 14, LechBaoHoa = -18, LechSang = -18, LechBen = 18 },
    [4] = new() { Id = 4, Ma = "khong", Ten = "Không", LechHue = 0, LechBaoHoa = -6, LechSang = 7, LechBen = -10 },
};

var allSamples = DocMauThuNghiem(mauPath, nguyenLieuMap, soiMap, camMap);
var phaPath = Path.Combine(root, "db", "v2", "02-seed-mau-pha.sql");
if (File.Exists(phaPath))
{
    allSamples.AddRange(DocMauPhaV2(phaPath, nguyenLieuMap, soiMap, camMap));
}
var tongHop = allSamples.Where(x => x.Nguon == "tong_hop").ToList();
var duLieuGoc = allSamples.Where(x => x.Nguon == "du_lieu_goc").ToList();

Console.WriteLine("============================================================");
Console.WriteLine("  ĐÁNH GIÁ MÔ HÌNH ML · SẮC THẢO MỘC (K-NN + LOGISTIC)");
Console.WriteLine("============================================================");
Console.WriteLine($"Tổng mẫu: {allSamples.Count} (tong_hop={tongHop.Count}, du_lieu_goc={duLieuGoc.Count})");
Console.WriteLine();

// 1. Train/Test 80/20 phân tầng trên toàn bộ tập dữ liệu
var (train80, test20) = MlTrainingService.ChiaPhanTang8020(allSamples, seed: 42);
var model80 = MlTrainingService.HuanLuyenArtifact("eval-80-20", train80);
var eval80 = MlTrainingService.DanhGiaTrenTapTest(model80, test20, train80.Count);

Console.WriteLine($"[1] Đánh giá 80/20 phân tầng (Train={eval80.SoMauTrain}, Test={eval80.SoMauTest}, k={model80.Knn.K})");
InKetQua(eval80);

// 2. Baseline (đoán màu trung bình & lớp phổ biến nhất của tập train)
var baseResult = DanhGiaBaseline(train80, test20);
Console.WriteLine($"[2] Baseline (màu trung bình + lớp phổ biến nhất)");
Console.WriteLine($"    MAE ΔE = {baseResult.Mae:F2} | Accuracy = {baseResult.Acc:P2}");
Console.WriteLine();

// 3. Đánh giá riêng: Train trên tong_hop, Test trên du_lieu_goc (37 mẫu)
var modelTongHop = MlTrainingService.HuanLuyenArtifact("eval-goc", tongHop);
var evalGoc = MlTrainingService.DanhGiaTrenTapTest(modelTongHop, duLieuGoc, tongHop.Count);
Console.WriteLine($"[3] Train trên tong_hop ({tongHop.Count}) -> Test riêng trên du_lieu_goc ({duLieuGoc.Count}, k={modelTongHop.Knn.K})");
InKetQua(evalGoc);

// 4. Hold-out theo nguyên liệu (bỏ hẳn 1 nguyên liệu khỏi train, test trên nó)
const string holdOutSlug = "cham-la-nho";
var trainHoldOut = allSamples.Where(x => x.NguyenLieu!.Slug != holdOutSlug).ToList();
var testHoldOut = allSamples.Where(x => x.NguyenLieu!.Slug == holdOutSlug).ToList();
var modelHoldOut = MlTrainingService.HuanLuyenArtifact("eval-holdout", trainHoldOut);
var evalHoldOut = MlTrainingService.DanhGiaTrenTapTest(modelHoldOut, testHoldOut, trainHoldOut.Count);
Console.WriteLine($"[4] Hold-out nguyên liệu '{holdOutSlug}' (Train={trainHoldOut.Count}, Test={testHoldOut.Count})");
InKetQua(evalHoldOut);

foreach (var mode in new[] { "don", "tron", "chong_lop" })
{
    var subTest = test20.Where(x => x.CheDo == mode).ToList();
    if (subTest.Count == 0) continue;
    var evalMode = MlTrainingService.DanhGiaTrenTapTest(model80, subTest, train80.Count);
    Console.WriteLine($"[5-{mode}] Tập test chế độ '{mode}' ({subTest.Count} mẫu):");
    Console.WriteLine($"    MAE ΔE = {evalMode.MaeMau:F2} | Accuracy = {evalMode.DoChinhXac:P2}");
}

static void InKetQua(KetQuaDanhGiaMl kq)
{
    Console.WriteLine($"    MAE ΔE   : {kq.MaeMau:F2} (mục tiêu <= 12.0)");
    Console.WriteLine($"    Accuracy : {kq.DoChinhXac:P2} (mục tiêu >= 75.0%)");
    Console.WriteLine("    Ma trận nhầm lẫn (Hàng = Thực tế, Cột = Dự đoán):");
    string[] labels = ["cao     ", "vua     ", "nhay_cam"];
    Console.WriteLine("                cao   vua  nhay_cam  | Recall");
    for (int i = 0; i < 3; i++)
    {
        int rowSum = kq.MaTranNhamLan[i].Sum();
        double recall = rowSum > 0 ? (double)kq.MaTranNhamLan[i][i] / rowSum : 0;
        Console.WriteLine($"      {labels[i]}  {kq.MaTranNhamLan[i][0],4}  {kq.MaTranNhamLan[i][1],4}  {kq.MaTranNhamLan[i][2],8}  | {recall:P1}");
    }
    Console.WriteLine();
}

static (double Mae, double Acc) DanhGiaBaseline(List<MauThuNghiem> train, List<MauThuNghiem> test)
{
    double avgH = ColorMath.TrungBinhVongHue(train.Select(x => ((double)x.H, 1.0)));
    double avgS = train.Average(x => (double)x.S);
    double avgL = train.Average(x => (double)x.L);
    string avgHex = ColorMath.HslSangHex(avgH, avgS, avgL);

    string majorClass = train.GroupBy(x => x.MucBen).OrderByDescending(g => g.Count()).First().Key;

    double mae = test.Average(m => ColorMath.TinhDeltaE76(avgHex, m.MaHexKetQua));
    double acc = (double)test.Count(m => m.MucBen == majorClass) / test.Count;
    return (mae, acc);
}

static Dictionary<string, NguyenLieu> DocNguyenLieu(string path)
{
    var map = new Dictionary<string, NguyenLieu>();
    var text = File.ReadAllText(path);
    var rx = new Regex(@"\('([a-z0-9-]+)',\s*'[^']+',\s*'[^']+',\s*'[^']+',\s*'[^']+',\s*\d+,\s*'(#[0-9A-Fa-f]{6})',[\s\S]*?(\d+),\s*'(cao|vua|nhay_cam)',", RegexOptions.Compiled);
    foreach (Match m in rx.Matches(text))
    {
        var slug = m.Groups[1].Value;
        map[slug] = new NguyenLieu
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Ten = slug,
            BoPhanDung = "lá",
            MaHexGoc = m.Groups[2].Value,
            TomTat = slug,
            DiemBenCoSo = short.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture),
            MucBenCoSo = m.Groups[4].Value,
        };
    }
    return map;
}

static List<MauThuNghiem> DocMauThuNghiem(
    string path,
    Dictionary<string, NguyenLieu> nlMap,
    Dictionary<int, LoaiSoi> soiMap,
    Dictionary<int, ChatCamMau> camMap)
{
    var list = new List<MauThuNghiem>();
    var text = File.ReadAllText(path);
    var rx = new Regex(@"\('([a-z0-9-]+)',\s*(\d+),\s*(\d+),\s*(\d+),\s*(\d+),\s*(\d+),\s*'(#[0-9A-Fa-f]{6})',\s*([\d.]+),\s*([\d.]+),\s*([\d.]+),\s*(\d+),\s*'(cao|vua|nhay_cam)',\s*'(tong_hop|du_lieu_goc)',", RegexOptions.Compiled);
    foreach (Match m in rx.Matches(text))
    {
        var slug = m.Groups[1].Value;
        if (!nlMap.TryGetValue(slug, out var nl)) continue;
        list.Add(new MauThuNghiem
        {
            Id = Guid.NewGuid(),
            NguyenLieu = nl,
            LoaiSoi = soiMap[int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)],
            ChatCamMau = camMap[int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture)],
            GioNgam = short.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
            SoLanNhung = short.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture),
            MucPhoiSang = short.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture),
            MaHexKetQua = m.Groups[7].Value,
            H = decimal.Parse(m.Groups[8].Value, CultureInfo.InvariantCulture),
            S = decimal.Parse(m.Groups[9].Value, CultureInfo.InvariantCulture),
            L = decimal.Parse(m.Groups[10].Value, CultureInfo.InvariantCulture),
            DiemBen = short.Parse(m.Groups[11].Value, CultureInfo.InvariantCulture),
            MucBen = m.Groups[12].Value,
            Nguon = m.Groups[13].Value,
            TrangThai = "da_duyet",
        });
    }
    return list;
}

static string TimThuMucGoc()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null && !dir.GetFiles("*.sln").Any()) dir = dir.Parent;
    return dir?.FullName ?? Directory.GetCurrentDirectory();
}

static List<MauThuNghiem> DocMauPhaV2(
    string path,
    Dictionary<string, NguyenLieu> nlMap,
    Dictionary<int, LoaiSoi> soiMap,
    Dictionary<int, ChatCamMau> camMap)
{
    var mapById = new Dictionary<Guid, MauThuNghiem>();
    var rxMau = new Regex(@"select '([0-9a-fA-F-]+)', id, (\d+), (\d+), (\d+), (\d+), (\d+), '(#[0-9A-Fa-f]{6})', ([\d.]+), ([\d.]+), ([\d.]+), (\d+), '(cao|vua|nhay_cam)', '(tong_hop|du_lieu_goc)', 'da_duyet', '(tron|chong_lop)', .*? from nguyen_lieu where slug = '([a-z0-9-]+)';", RegexOptions.Compiled);
    var rxTp = new Regex(@"select '([0-9a-fA-F-]+)', (\d+), id, (\d+), (null|\d+) from nguyen_lieu where slug = '([a-z0-9-]+)';", RegexOptions.Compiled);

    foreach (var line in File.ReadLines(path))
    {
        var m = rxMau.Match(line);
        if (m.Success)
        {
            var id = Guid.Parse(m.Groups[1].Value);
            var slug = m.Groups[15].Value;
            if (!nlMap.TryGetValue(slug, out var nl)) continue;
            var item = new MauThuNghiem
            {
                Id = id,
                NguyenLieu = nl,
                LoaiSoi = soiMap[int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)],
                ChatCamMau = camMap[int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture)],
                GioNgam = short.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
                SoLanNhung = short.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture),
                MucPhoiSang = short.Parse(m.Groups[6].Value, CultureInfo.InvariantCulture),
                MaHexKetQua = m.Groups[7].Value,
                H = decimal.Parse(m.Groups[8].Value, CultureInfo.InvariantCulture),
                S = decimal.Parse(m.Groups[9].Value, CultureInfo.InvariantCulture),
                L = decimal.Parse(m.Groups[10].Value, CultureInfo.InvariantCulture),
                DiemBen = short.Parse(m.Groups[11].Value, CultureInfo.InvariantCulture),
                MucBen = m.Groups[12].Value,
                Nguon = m.Groups[13].Value,
                CheDo = m.Groups[14].Value,
                TrangThai = "da_duyet",
            };
            mapById[id] = item;
            continue;
        }

        var t = rxTp.Match(line);
        if (t.Success)
        {
            var id = Guid.Parse(t.Groups[1].Value);
            if (!mapById.TryGetValue(id, out var mau)) continue;
            var slug = t.Groups[5].Value;
            if (!nlMap.TryGetValue(slug, out var nl)) continue;
            mau.ThanhPhans.Add(new MauThuNghiemThanhPhan
            {
                MauThuNghiemId = id,
                ThuTu = short.Parse(t.Groups[2].Value, CultureInfo.InvariantCulture),
                NguyenLieu = nl,
                TiLe = short.Parse(t.Groups[3].Value, CultureInfo.InvariantCulture),
                SoLanNhung = t.Groups[4].Value == "null" ? null : short.Parse(t.Groups[4].Value, CultureInfo.InvariantCulture),
            });
        }
    }

    return mapById.Values.ToList();
}
