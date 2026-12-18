using System.Globalization;
using System.Text.Json;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public class ApiNgoaiService(HttpClient httpClient, ICacheApiNgoaiRepository cacheRepository)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan ColorCacheTtl = TimeSpan.FromDays(30);
    private static readonly TimeSpan PlantCacheTtl = TimeSpan.FromDays(7);

    private static readonly Dictionary<int, (string KhoaHoc, string PhoBien, string GioiThieu)> DuPhongThucVat = new()
    {
        [343957] = ("Strobilanthes cusia", "Chàm bản địa (Assam indigo)", "Cây thảo mộc vùng núi phía Bắc, lá dùng ủ cao chàm tạo sắc xanh trầm bền màu."),
        [164065] = ("Indigofera tinctoria", "Chàm lá nhỏ (True indigo)", "Cây bụi họ Đậu phổ biến vùng nhiệt đới, cho sắc tố indigo tạo xanh lam sáng đến hải quân."),
        [915050] = ("Persicaria tinctoria", "Cây lam (Japanese indigo)", "Cây thân thảo thuộc họ Rau răm, lá chứa tiền chất indigo cho xanh lam ánh ngọc dịu."),
        [119386] = ("Curcuma longa", "Nghệ vàng (Turmeric)", "Củ giàu curcumin tạo sắc vàng ấm rực rỡ, nhạy tia UV nên cần phơi râm."),
        [58300] = ("Punica granatum", "Lựu (Pomegranate)", "Vỏ quả giàu tanin vừa tạo màu vàng mật ong vừa giúp cầm màu và ngả rêu khi gặp sắt."),
        [79312] = ("Tagetes erecta", "Cúc vạn thọ (Aztec marigold)", "Hoa giàu lutein cho sắc vàng cúc dịu mắt trên cotton và lanh khi cầm phèn chua."),
        [467955] = ("Dioscorea cirrhosa", "Củ nâu (Dyeing yam)", "Loài dây leo củ giàu tanin truyền thống dùng nhuộm áo nâu sòng bền màu."),
        [62821] = ("Terminalia catappa", "Cây bàng (Tropical almond)", "Lá bàng rụng chứa ellagitannin cho gam vàng rêu đến xám khói trầm."),
        [133614] = ("Rosa chinensis", "Hoa hồng cổ (China rose)", "Cánh hoa chứa anthocyanin cho sắc hồng tro và tím khói dịu trên lụa."),
        [190054] = ("Biancaea sappan", "Gỗ vang / Tô mộc (Sappanwood)", "Lõi gỗ chứa brazilein, rất nhạy pH (đỏ cánh sen với phèn, tím mận với nước tro)."),
        [160759] = ("Clitoria ternatea", "Hoa đậu biếc (Butterfly pea)", "Hoa giàu anthocyanin cho sắc tím xanh đổi màu theo pH, nhạy ánh sáng."),
    };

    public async Task<MauNgoaiDto> LayThongTinMauAsync(string hexKhongThang, CancellationToken ct = default)
    {
        var clean = hexKhongThang.Trim().TrimStart('#').ToUpperInvariant();
        var hex = $"#{clean}";
        var cacheKey = $"color:{hex}";

        CacheApiNgoai? cached = null;
        try
        {
            cached = await cacheRepository.LayTheoKhoaAsync(cacheKey, ct);
            if (cached is not null && cached.HetHan > DateTimeOffset.UtcNow)
            {
                var fromCache = JsonSerializer.Deserialize<MauNgoaiDto>(cached.NoiDung, JsonOptions);
                if (fromCache is not null) return fromCache;
            }
        }
        catch
        {
            // DB chưa sẵn sàng hoặc lỗi đọc cache → tiếp tục gọi API hoặc trả dự phòng
        }

        try
        {
            using var resp = await httpClient.GetAsync($"https://www.thecolorapi.com/id?hex={clean}", ct);
            if (resp.IsSuccessStatusCode)
            {
                var stream = await resp.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
                var root = doc.RootElement;

                var rgbEl = root.GetProperty("rgb");
                var hslEl = root.GetProperty("hsl");
                var nameEl = root.GetProperty("name");

                var dto = new MauNgoaiDto(
                    Hex: hex,
                    Rgb: new RgbDto(
                        rgbEl.GetProperty("r").GetInt32(),
                        rgbEl.GetProperty("g").GetInt32(),
                        rgbEl.GetProperty("b").GetInt32()),
                    Hsl: new HslDto(
                        hslEl.GetProperty("h").GetInt32(),
                        hslEl.GetProperty("s").GetInt32(),
                        hslEl.GetProperty("l").GetInt32()),
                    TenSacDo: nameEl.GetProperty("value").GetString() ?? TenSacDoNoiBo(hex),
                    Nguon: "thecolorapi",
                    LaDuPhong: false);

                await ThuLuuCacheAsync(cacheKey, dto, ColorCacheTtl, false, ct);
                return dto;
            }
        }
        catch
        {
            // API ngoài lỗi hoặc timeout 3s → dùng cache cũ hoặc dữ liệu dự phòng
        }

        if (cached is not null)
        {
            try
            {
                var stale = JsonSerializer.Deserialize<MauNgoaiDto>(cached.NoiDung, JsonOptions);
                if (stale is not null) return stale with { LaDuPhong = true };
            }
            catch
            {
                // bỏ qua cache lỗi định dạng
            }
        }

        return TaoMauDuPhong(hex);
    }

    public async Task<ThucVatNgoaiDto> LayThongTinThucVatAsync(int taxonId, CancellationToken ct = default)
    {
        var cacheKey = $"inat:{taxonId}";

        CacheApiNgoai? cached = null;
        try
        {
            cached = await cacheRepository.LayTheoKhoaAsync(cacheKey, ct);
            if (cached is not null && cached.HetHan > DateTimeOffset.UtcNow)
            {
                var fromCache = JsonSerializer.Deserialize<ThucVatNgoaiDto>(cached.NoiDung, JsonOptions);
                if (fromCache is not null) return fromCache;
            }
        }
        catch
        {
            // DB chưa sẵn sàng → tiếp tục gọi API hoặc trả dự phòng
        }

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.inaturalist.org/v1/taxa/{taxonId}");
            req.Headers.UserAgent.ParseAdd("SacThaoMoc/1.0");

            using var resp = await httpClient.SendAsync(req, ct);
            if (resp.IsSuccessStatusCode)
            {
                var stream = await resp.Content.ReadAsStreamAsync(ct);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
                var results = doc.RootElement.GetProperty("results");
                if (results.GetArrayLength() > 0)
                {
                    var item = results[0];
                    var tenKhoaHoc = item.TryGetProperty("name", out var n) ? n.GetString() ?? $"Taxon {taxonId}" : $"Taxon {taxonId}";
                    var tenPhoBien = item.TryGetProperty("preferred_common_name", out var pcn) ? pcn.GetString() : null;
                    string? anhUrl = null;
                    if (item.TryGetProperty("default_photo", out var dp) && dp.ValueKind == JsonValueKind.Object)
                    {
                        anhUrl = dp.TryGetProperty("medium_url", out var mu) ? mu.GetString()
                               : dp.TryGetProperty("url", out var u) ? u.GetString() : null;
                    }

                    var gioiThieu = item.TryGetProperty("wikipedia_summary", out var ws) ? ws.GetString() : null;

                    var dto = new ThucVatNgoaiDto(
                        TaxonId: taxonId,
                        TenKhoaHoc: tenKhoaHoc,
                        TenPhoBien: tenPhoBien,
                        AnhUrl: anhUrl,
                        GioiThieu: gioiThieu,
                        Nguon: "inaturalist",
                        LaDuPhong: false);

                    await ThuLuuCacheAsync(cacheKey, dto, PlantCacheTtl, false, ct);
                    return dto;
                }
            }
        }
        catch
        {
            // API ngoài lỗi hoặc timeout 3s → dùng cache cũ hoặc dữ liệu dự phòng
        }

        if (cached is not null)
        {
            try
            {
                var stale = JsonSerializer.Deserialize<ThucVatNgoaiDto>(cached.NoiDung, JsonOptions);
                if (stale is not null) return stale with { LaDuPhong = true };
            }
            catch
            {
                // bỏ qua cache lỗi định dạng
            }
        }

        return TaoThucVatDuPhong(taxonId);
    }

    private async Task ThuLuuCacheAsync<T>(string key, T value, TimeSpan ttl, bool laDuPhong, CancellationToken ct)
    {
        try
        {
            await cacheRepository.LuuAsync(new CacheApiNgoai
            {
                Khoa = key,
                NoiDung = JsonSerializer.Serialize(value, JsonOptions),
                HetHan = DateTimeOffset.UtcNow.Add(ttl),
                LaDuPhong = laDuPhong,
            }, ct);
        }
        catch
        {
            // Không chặn response nếu lỗi ghi cache DB
        }
    }

    public static MauNgoaiDto TaoMauDuPhong(string hex)
    {
        var clean = hex.Trim().TrimStart('#').ToUpperInvariant();
        var r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var (h, s, l) = RgbSangHsl(r, g, b);

        return new MauNgoaiDto(
            Hex: $"#{clean}",
            Rgb: new RgbDto(r, g, b),
            Hsl: new HslDto(h, s, l),
            TenSacDo: TenSacDoNoiBo($"#{clean}"),
            Nguon: "du_phong",
            LaDuPhong: true);
    }

    private static ThucVatNgoaiDto TaoThucVatDuPhong(int taxonId)
    {
        if (DuPhongThucVat.TryGetValue(taxonId, out var info))
        {
            return new ThucVatNgoaiDto(
                TaxonId: taxonId,
                TenKhoaHoc: info.KhoaHoc,
                TenPhoBien: info.PhoBien,
                AnhUrl: null,
                GioiThieu: info.GioiThieu,
                Nguon: "du_phong",
                LaDuPhong: true);
        }

        return new ThucVatNgoaiDto(
            TaxonId: taxonId,
            TenKhoaHoc: $"Taxon #{taxonId}",
            TenPhoBien: "Chưa có dữ liệu ngoại tuyến",
            AnhUrl: null,
            GioiThieu: "Không kết nối được iNaturalist API tại thời điểm này. Vui lòng thử lại sau.",
            Nguon: "du_phong",
            LaDuPhong: true);
    }

    private static (int H, int S, int L) RgbSangHsl(int ri, int gi, int bi)
    {
        double r = ri / 255.0, g = gi / 255.0, b = bi / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
        double l = (max + min) / 2.0, h = 0, s = 0;

        if (d > 1e-9)
        {
            s = d / (1 - Math.Abs(2 * l - 1));
            if (Math.Abs(max - r) < 1e-9) h = 60 * (((g - b) / d) % 6);
            else if (Math.Abs(max - g) < 1e-9) h = 60 * ((b - r) / d + 2);
            else h = 60 * ((r - g) / d + 4);
            if (h < 0) h += 360;
        }

        return ((int)Math.Round(h), (int)Math.Round(s * 100), (int)Math.Round(l * 100));
    }

    private static string TenSacDoNoiBo(string hex)
    {
        var clean = hex.TrimStart('#');
        var r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var (h, s, l) = RgbSangHsl(r, g, b);

        if (s < 12) return l < 25 ? "Đen tro" : l > 80 ? "Trắng ngà" : "Xám mộc";
        if (l < 22) return "Tông trầm sẫm";

        var sac = h switch
        {
            < 20 or >= 340 => "Đỏ đất",
            < 42 => "Nâu cam ấm",
            < 65 => "Vàng nghệ",
            < 150 => "Xanh rêu",
            < 195 => "Xanh ngọc trầm",
            < 250 => "Xanh chàm",
            < 295 => "Tím khói",
            _ => "Hồng tro"
        };

        return l > 72 ? $"{sac} nhạt" : l < 40 ? $"{sac} sâu" : sac;
    }
}
