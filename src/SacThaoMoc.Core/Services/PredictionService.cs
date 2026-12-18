using System.Text.Json;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Ml;

namespace SacThaoMoc.Core.Services;

public sealed record PredictionOutcome(
    DuDoanResponseDto? Data,
    IDictionary<string, string[]> Errors)
{
    public bool IsValid => Errors.Count == 0 && Data is not null;
}

public class PredictionService(
    INguyenLieuRepository nguyenLieuRepository,
    ILookupRepository lookupRepository,
    IMoHinhMlRepository moHinhRepository,
    MlTrainingService trainingService) : IPredictionService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<DuDoanResponseDto> DuDoanAsync(DuDoanRequestDto request, CancellationToken ct = default)
    {
        var outcome = await DuDoanChiTietAsync(request, anonId: null, luuLichSu: false, ct);
        if (!outcome.IsValid)
        {
            var first = outcome.Errors.Values.FirstOrDefault()?.FirstOrDefault() ?? "Tham số dự đoán không hợp lệ.";
            throw new ArgumentException(first);
        }

        return outcome.Data!;
    }

    public async Task<PredictionOutcome> DuDoanChiTietAsync(
        DuDoanRequestDto req,
        Guid? anonId = null,
        bool luuLichSu = true,
        CancellationToken ct = default)
    {
        var (cheDo, thanhPhans, errors) = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            req.CheDo, req.NguyenLieu, req.ThanhPhan, req.SoLanNhung, nguyenLieuRepository, ct);

        if (req.GioNgam is < 1 or > 24) errors["gioNgam"] = ["Giờ ngâm phải từ 1 đến 24"];
        if (req.SoLanNhung is < 1 or > 6) errors["soLanNhung"] = ["Số lần nhúng phải từ 1 đến 6"];
        if (req.MucPhoiSang is < 1 or > 5) errors["mucPhoiSang"] = ["Mức phơi sáng phải từ 1 đến 5"];

        var sois = await lookupRepository.LayDanhSachLoaiSoiAsync(ct);
        var soi = sois.FirstOrDefault(x => string.Equals(x.Ma, req.LoaiSoi?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (soi is null) errors["loaiSoi"] = ["Loại sợi phải là lua, lanh, cotton hoặc gai"];

        var cams = await lookupRepository.LayDanhSachChatCamMauAsync(ct);
        var cam = cams.FirstOrDefault(x => string.Equals(x.Ma, req.ChatCamMau?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (cam is null) errors["chatCamMau"] = ["Chất cầm màu phải là phen-chua, nuoc-tro, bun-sat hoặc khong"];

        if (errors.Count > 0)
            return new PredictionOutcome(null, errors);

        var (moHinhId, artifact) = await trainingService.BaoDamMoHinhSanSangAsync(ct);
        int nhungChung = cheDo == "chong_lop"
            ? (int)Math.Round(thanhPhans.Average(x => x.SoLanNhung))
            : req.SoLanNhung;

        double[] rawX = artifact.Scaler.Mean.Length == FeatureBuilder.SoChieuV2
            ? FeatureBuilder.TrichDacTrungV2(thanhPhans, cheDo, soi!, cam!, req.GioNgam, nhungChung, req.MucPhoiSang)
            : FeatureBuilder.TrichDacTrung(thanhPhans[0].NguyenLieu, soi!, cam!, req.GioNgam, nhungChung, req.MucPhoiSang);

        var z = artifact.Scaler.Transform(rawX);

        var (h, s, l) = artifact.Knn.Predict(z);
        string hexDuDoan = ColorMath.HslSangHex(h, s, l);
        var (mucBen, diemBen, xacSuatBen) = artifact.Logistic.Predict(z);
        int tiLeGiu = LoiKhuyen.TinhTiLeGiuMau(diemBen, req.MucPhoiSang);
        string hexPhai = ColorMath.TinhMauPhai(h, s, l, tiLeGiu);
        string tenSacDo = ApiNgoaiService.TaoMauDuPhong(hexDuDoan).TenSacDo;
        string moTaThiGiac = LoiKhuyen.TaoMoTaThiGiac(tenSacDo, soi!, cam!);
        string loiKhuyen = LoiKhuyen.LayLoiKhuyenChamSoc(mucBen, soi!.Ma);
        var vatLySoi = LoiKhuyen.LayVatLySoi(soi);

        var anhHuong = TinhAnhHuong(
            artifact, z, hexDuDoan, diemBen,
            soi, cam!, req.GioNgam, nhungChung, req.MucPhoiSang, cheDo);

        var tpOutputs = PhoiNguyenLieuValidator.TaoOutput(thanhPhans, cheDo);
        var cachPha = PhoiNguyenLieuValidator.TaoCachPha(thanhPhans, cheDo);
        var nlChinh = thanhPhans.OrderByDescending(x => x.TiLe).First().NguyenLieu;

        var ketQuaId = Guid.NewGuid();
        if (luuLichSu)
        {
            var entity = new KetQuaDuDoan
            {
                Id = ketQuaId,
                AnonId = anonId is { } id && id != Guid.Empty ? id : null,
                NguyenLieuId = nlChinh.Id,
                LoaiSoiId = soi.Id,
                ChatCamMauId = cam!.Id,
                GioNgam = (short)req.GioNgam,
                SoLanNhung = (short)nhungChung,
                MucPhoiSang = (short)req.MucPhoiSang,
                MoHinhId = moHinhId,
                HexDuDoan = hexDuDoan,
                HexPhaiMau = hexPhai,
                TenSacDo = tenSacDo,
                DiemBen = (short)diemBen,
                MucBen = mucBen,
                XacSuatBen = JsonSerializer.Serialize(xacSuatBen, JsonOptions),
                AnhHuong = JsonSerializer.Serialize(anhHuong, JsonOptions),
                CheDo = cheDo,
                ThanhPhan = JsonSerializer.Serialize(tpOutputs, JsonOptions),
                CreatedAt = DateTimeOffset.UtcNow,
            };

            await moHinhRepository.LuuKetQuaDuDoanAsync(entity, ct);
        }

        var dto = new DuDoanResponseDto(
            Id: ketQuaId,
            MoHinh: artifact.PhienBan,
            MaHex: hexDuDoan,
            MaHexPhaiMau: hexPhai,
            TenSacDo: tenSacDo,
            MoTaThiGiac: moTaThiGiac,
            DiemBen: diemBen,
            MucBen: mucBen,
            XacSuatBen: xacSuatBen,
            TiLeGiuMauPhanTram: tiLeGiu,
            LoiKhuyenChamSoc: loiKhuyen,
            AnhHuong: anhHuong,
            VatLySoi: vatLySoi,
            CheDo: cheDo,
            ThanhPhan: tpOutputs,
            CachPha: cachPha);

        return new PredictionOutcome(dto, errors);
    }

    public static IReadOnlyList<AnhHuongItemDto> TinhAnhHuong(
        MoHinhArtifact artifact,
        double[] zGoc,
        string hexGoc,
        int diemGoc,
        LoaiSoi soi,
        ChatCamMau cam,
        int gioNgam,
        int soLanNhung,
        int mucPhoiSang,
        string cheDo = "don")
    {
        var nhomsList = new List<(string Ten, int[] Indices, string GiaiThich)>
        {
            (
                "Chất cầm màu",
                FeatureBuilder.NhomChatCamMau,
                cam.Ma == "khong"
                    ? "Nhuộm mộc không chất cầm màu giữ sắc dịu tự nhiên nhưng giảm độ bám sợi."
                    : $"{cam.Ten} dịch chuyển độ bền {cam.LechBen:+#;-#;0} điểm và sắc độ lên vải."
            ),
            (
                "Loại sợi",
                FeatureBuilder.NhomLoaiSoi,
                $"{soi.Ten} có hệ số hấp thụ {soi.HeSoHapThu:0.00} và điểm cộng bền +{soi.DiemCongBen}."
            ),
            (
                "Số lần nhúng",
                FeatureBuilder.NhomSoLanNhung,
                $"Nhúng {soLanNhung} lần giúp sắc tố tích tụ nhiều lớp, màu đậm và đều hơn."
            ),
            (
                "Giờ ngâm & ánh nắng",
                FeatureBuilder.NhomGioNgamVaPhoi,
                $"Ngâm {gioNgam} giờ giúp thấm lõi sợi; mức phơi {mucPhoiSang}/5 tác động trực tiếp độ phai."
            ),
        };

        if (cheDo != "don" && zGoc.Length >= FeatureBuilder.SoChieuV2)
        {
            nhomsList.Add((
                "Phối nguyên liệu",
                FeatureBuilder.NhomPhoiNguyenLieu,
                cheDo == "chong_lop"
                    ? "Thứ tự chồng lớp và số lần nhúng từng lớp quyết định sắc độ giao thoa."
                    : "Tỉ lệ pha trộn trong bể và độ chênh sắc giữa các nguyên liệu."
            ));
        }

        var nhoms = nhomsList.ToArray();
        var rawDeltas = new double[nhoms.Length];
        double sumDelta = 0;

        for (int g = 0; g < nhoms.Length; g++)
        {
            var zMasked = (double[])zGoc.Clone();
            foreach (int idx in nhoms[g].Indices)
            {
                if (idx < zMasked.Length) zMasked[idx] = 0.0;
            }

            var (hM, sM, lM) = artifact.Knn.Predict(zMasked);
            string hexMasked = ColorMath.HslSangHex(hM, sM, lM);
            double deltaE = ColorMath.TinhDeltaE76(hexGoc, hexMasked);
            var (_, diemMasked, _) = artifact.Logistic.Predict(zMasked);
            double deltaBen = Math.Abs(diemGoc - diemMasked);

            double delta = deltaE + deltaBen * 1.2 + 0.5;
            rawDeltas[g] = delta;
            sumDelta += delta;
        }

        var percents = new int[nhoms.Length];
        int sumPct = 0;
        int maxIdx = 0;
        for (int g = 0; g < nhoms.Length; g++)
        {
            percents[g] = Math.Max(1, (int)Math.Round(rawDeltas[g] / sumDelta * 100.0));
            sumPct += percents[g];
            if (rawDeltas[g] > rawDeltas[maxIdx]) maxIdx = g;
        }

        percents[maxIdx] += 100 - sumPct;

        var result = new List<AnhHuongItemDto>(nhoms.Length);
        for (int g = 0; g < nhoms.Length; g++)
        {
            result.Add(new AnhHuongItemDto(nhoms[g].Ten, percents[g], nhoms[g].GiaiThich));
        }

        return result;
    }
}
