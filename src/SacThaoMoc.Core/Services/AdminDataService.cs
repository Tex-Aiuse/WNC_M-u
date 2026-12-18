using System.Text.RegularExpressions;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public sealed record AdminValidationOutcome<T>(T? Data, IDictionary<string, string[]> Errors)
{
    public bool IsValid => Errors.Count == 0 && Data is not null;
}

public sealed record AdminNguyenLieuRowDto(
    Guid Id,
    string Slug,
    string Ten,
    string? TenKhoaHoc,
    string BoPhanDung,
    string? VungMien,
    string NhomMau,
    string MaHexGoc,
    string TomTat,
    short DiemBenCoSo,
    string MucBen,
    short[] ThangThuHai,
    string? ChatCamMauMacDinh,
    short GioNgamMacDinh,
    short SoLanNhungMacDinh,
    int? InaturalistTaxonId);

public partial class AdminDataService(
    IAdminRepository adminRepository,
    ILookupRepository lookupRepository)
{
    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex SlugRegex();

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexRegex();

    public async Task<IReadOnlyList<AdminNguyenLieuRowDto>> LayDanhSachNguyenLieuAsync(CancellationToken ct = default)
    {
        var items = await adminRepository.LayTatCaNguyenLieuAsync(ct);
        return items.Select(MapRow).ToList();
    }

    public async Task<AdminValidationOutcome<AdminNguyenLieuRowDto>> ThemNguyenLieuAsync(
        AdminNguyenLieuUpsertDto req,
        CancellationToken ct = default)
    {
        var (errors, nhom, cam, slug) = await ValidateUpsertAsync(req, boQuaId: null, ct);
        if (errors.Count > 0) return new AdminValidationOutcome<AdminNguyenLieuRowDto>(null, errors);

        var entity = new NguyenLieu
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Ten = req.Ten.Trim(),
            TenKhoaHoc = string.IsNullOrWhiteSpace(req.TenKhoaHoc) ? null : req.TenKhoaHoc.Trim(),
            BoPhanDung = req.BoPhanDung.Trim(),
            VungMien = string.IsNullOrWhiteSpace(req.VungMien) ? null : req.VungMien.Trim(),
            NhomMauId = nhom!.Id,
            MaHexGoc = req.MaHexGoc.Trim().ToUpperInvariant(),
            TomTat = req.TomTat.Trim(),
            ChatCamMauMacDinhId = cam?.Id,
            GioNgamMacDinh = req.GioNgamMacDinh,
            SoLanNhungMacDinh = req.SoLanNhungMacDinh,
            DiemBenCoSo = req.DiemBenCoSo,
            MucBenCoSo = TinhMucBen(req.DiemBenCoSo),
            ThangThuHai = req.ThangThuHai.Where(m => m is >= 1 and <= 12).Distinct().Order().ToArray(),
            InaturalistTaxonId = req.InaturalistTaxonId,
            LaDoNguoiDungThem = false,
            DaXoa = false,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        await adminRepository.ThemNguyenLieuAsync(entity, ct);
        return new AdminValidationOutcome<AdminNguyenLieuRowDto>(MapRow(entity, nhom.Ma, cam?.Ma), errors);
    }

    public async Task<(bool NotFound, AdminValidationOutcome<AdminNguyenLieuRowDto> Outcome)> SuaNguyenLieuAsync(
        Guid id,
        AdminNguyenLieuUpsertDto req,
        CancellationToken ct = default)
    {
        var entity = await adminRepository.LayNguyenLieuTheoIdAsync(id, ct);
        if (entity is null)
            return (true, new AdminValidationOutcome<AdminNguyenLieuRowDto>(null, new Dictionary<string, string[]>()));

        var (errors, nhom, cam, slug) = await ValidateUpsertAsync(req, boQuaId: id, ct);
        if (errors.Count > 0)
            return (false, new AdminValidationOutcome<AdminNguyenLieuRowDto>(null, errors));

        entity.Slug = slug;
        entity.Ten = req.Ten.Trim();
        entity.TenKhoaHoc = string.IsNullOrWhiteSpace(req.TenKhoaHoc) ? null : req.TenKhoaHoc.Trim();
        entity.BoPhanDung = req.BoPhanDung.Trim();
        entity.VungMien = string.IsNullOrWhiteSpace(req.VungMien) ? null : req.VungMien.Trim();
        entity.NhomMauId = nhom!.Id;
        entity.MaHexGoc = req.MaHexGoc.Trim().ToUpperInvariant();
        entity.TomTat = req.TomTat.Trim();
        entity.ChatCamMauMacDinhId = cam?.Id;
        entity.GioNgamMacDinh = req.GioNgamMacDinh;
        entity.SoLanNhungMacDinh = req.SoLanNhungMacDinh;
        entity.DiemBenCoSo = req.DiemBenCoSo;
        entity.MucBenCoSo = TinhMucBen(req.DiemBenCoSo);
        entity.ThangThuHai = req.ThangThuHai.Where(m => m is >= 1 and <= 12).Distinct().Order().ToArray();
        entity.InaturalistTaxonId = req.InaturalistTaxonId;

        await adminRepository.CapNhatNguyenLieuAsync(entity, ct);
        return (false, new AdminValidationOutcome<AdminNguyenLieuRowDto>(MapRow(entity, nhom.Ma, cam?.Ma), errors));
    }

    public async Task<bool> XoaMemNguyenLieuAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await adminRepository.LayNguyenLieuTheoIdAsync(id, ct);
        if (entity is null) return false;

        entity.DaXoa = true;
        await adminRepository.CapNhatNguyenLieuAsync(entity, ct);
        return true;
    }

    public async Task<IReadOnlyList<MauThuNghiemResponseDto>> LayMauTheoTrangThaiAsync(
        string trangThai,
        CancellationToken ct = default)
    {
        var status = string.IsNullOrWhiteSpace(trangThai) ? "cho_duyet" : trangThai.Trim();
        var items = await adminRepository.LayMauTheoTrangThaiAsync(status, ct);
        return items.Select(m =>
        {
            var tps = m.ThanhPhans
                .Where(tp => tp.NguyenLieu is not null)
                .OrderBy(tp => tp.ThuTu)
                .Select(tp => new ThanhPhanOutputDto(
                    tp.NguyenLieu!.Slug,
                    tp.NguyenLieu.Ten,
                    tp.NguyenLieu.MaHexGoc.Trim(),
                    tp.TiLe,
                    tp.SoLanNhung))
                .ToList();

            return new MauThuNghiemResponseDto(
                Id: m.Id,
                NguyenLieu: m.NguyenLieu?.Slug ?? string.Empty,
                LoaiSoi: m.LoaiSoi?.Ma ?? string.Empty,
                ChatCamMau: m.ChatCamMau?.Ma ?? string.Empty,
                GioNgam: m.GioNgam,
                SoLanNhung: m.SoLanNhung,
                MucPhoiSang: m.MucPhoiSang,
                TyLeGhiChu: m.TyLeGhiChu,
                MaHexKetQua: m.MaHexKetQua.Trim(),
                DiemBen: m.DiemBen,
                MucBen: m.MucBen,
                Nguon: m.Nguon,
                TrangThai: m.TrangThai,
                GhiChu: m.GhiChu,
                TaoLuc: m.CreatedAt,
                CheDo: m.CheDo,
                ThanhPhan: tps);
        }).ToList();
    }

    public async Task<(bool NotFound, AdminValidationOutcome<object> Outcome)> DuyetMauAsync(
        Guid id,
        string trangThai,
        CancellationToken ct = default)
    {
        var normalized = (trangThai ?? string.Empty).Trim();
        if (normalized is not ("da_duyet" or "tu_choi"))
        {
            var err = new Dictionary<string, string[]> { ["trangThai"] = ["Trạng thái phải là da_duyet hoặc tu_choi"] };
            return (false, new AdminValidationOutcome<object>(null, err));
        }

        var entity = await adminRepository.LayMauTheoIdAsync(id, ct);
        if (entity is null)
            return (true, new AdminValidationOutcome<object>(null, new Dictionary<string, string[]>()));

        entity.TrangThai = normalized;
        await adminRepository.CapNhatMauAsync(entity, ct);
        return (false, new AdminValidationOutcome<object>(new { id = entity.Id, trangThai = entity.TrangThai }, new Dictionary<string, string[]>()));
    }

    private async Task<(Dictionary<string, string[]> Errors, NhomMau? Nhom, ChatCamMau? Cam, string Slug)> ValidateUpsertAsync(
        AdminNguyenLieuUpsertDto req,
        Guid? boQuaId,
        CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        var slug = (req.Slug ?? string.Empty).Trim().ToLowerInvariant();
        if (!SlugRegex().IsMatch(slug))
            errors["slug"] = ["Slug chỉ gồm chữ thường a-z, số và dấu gạch ngang"];
        else if (await adminRepository.TonTaiSlugAsync(slug, boQuaId, ct))
            errors["slug"] = ["Slug này đã tồn tại"];

        if (string.IsNullOrWhiteSpace(req.Ten)) errors["ten"] = ["Vui lòng nhập tên nguyên liệu"];
        if (string.IsNullOrWhiteSpace(req.BoPhanDung)) errors["boPhanDung"] = ["Vui lòng nhập bộ phận dùng"];
        if (string.IsNullOrWhiteSpace(req.TomTat)) errors["tomTat"] = ["Vui lòng nhập tóm tắt"];
        if (!HexRegex().IsMatch((req.MaHexGoc ?? string.Empty).Trim()))
            errors["maHexGoc"] = ["Mã màu HEX phải có dạng #RRGGBB"];
        if (req.DiemBenCoSo is < 0 or > 100) errors["diemBenCoSo"] = ["Điểm bền cơ sở phải từ 0 đến 100"];
        if (req.GioNgamMacDinh is < 1 or > 24) errors["gioNgamMacDinh"] = ["Giờ ngâm phải từ 1 đến 24"];
        if (req.SoLanNhungMacDinh is < 1 or > 6) errors["soLanNhungMacDinh"] = ["Số lần nhúng phải từ 1 đến 6"];

        var nhoms = await lookupRepository.LayDanhSachNhomMauAsync(ct);
        var nhom = nhoms.FirstOrDefault(x => string.Equals(x.Ma, req.NhomMau?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (nhom is null) errors["nhomMau"] = ["Nhóm màu không hợp lệ"];

        ChatCamMau? cam = null;
        if (!string.IsNullOrWhiteSpace(req.ChatCamMauMacDinh))
        {
            var cams = await lookupRepository.LayDanhSachChatCamMauAsync(ct);
            cam = cams.FirstOrDefault(x => string.Equals(x.Ma, req.ChatCamMauMacDinh.Trim(), StringComparison.OrdinalIgnoreCase));
            if (cam is null) errors["chatCamMauMacDinh"] = ["Chất cầm màu mặc định không hợp lệ"];
        }

        return (errors, nhom, cam, slug);
    }

    private static string TinhMucBen(short diem) => diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";

    private static AdminNguyenLieuRowDto MapRow(NguyenLieu nl)
        => MapRow(nl, nl.NhomMau?.Ma ?? string.Empty, nl.ChatCamMauMacDinh?.Ma);

    private static AdminNguyenLieuRowDto MapRow(NguyenLieu nl, string nhomMauMa, string? camMa) => new(
        Id: nl.Id,
        Slug: nl.Slug,
        Ten: nl.Ten,
        TenKhoaHoc: nl.TenKhoaHoc,
        BoPhanDung: nl.BoPhanDung,
        VungMien: nl.VungMien,
        NhomMau: nhomMauMa,
        MaHexGoc: nl.MaHexGoc.Trim(),
        TomTat: nl.TomTat,
        DiemBenCoSo: nl.DiemBenCoSo,
        MucBen: nl.MucBenCoSo,
        ThangThuHai: nl.ThangThuHai,
        ChatCamMauMacDinh: camMa,
        GioNgamMacDinh: nl.GioNgamMacDinh,
        SoLanNhungMacDinh: nl.SoLanNhungMacDinh,
        InaturalistTaxonId: nl.InaturalistTaxonId);
}
