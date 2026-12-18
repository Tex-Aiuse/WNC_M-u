using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;

namespace SacThaoMoc.Web.Controllers.Api;

// TODO(M5): Thay stub bằng SoTayService & MauThuNghiemService gắn DB theo cookie stm_anon (T-541, T-543)
[ApiController]
[Route("api")]
[Tags("6. Sổ tay & Mẫu thử nghiệm [Stub]")]
public class SoTayStubController : ControllerBase
{
    private static readonly SoTayItemDto MauGia = new(
        Id: Guid.Parse("11111111-1111-1111-1111-111111111111"),
        TieuDe: "Chàm trên lụa – mẫu stub",
        NguyenLieu: new SoTayNguyenLieuDto("cham-tu-nhien", "Lá Chàm Bản Địa", "cham-xanh"),
        LoaiSoi: "lua",
        ChatCamMau: "nuoc-tro",
        GioNgam: 6,
        SoLanNhung: 3,
        MucPhoiSang: 2,
        MaHexDuDoan: "#2A4F8A",
        TenSacDo: "Xanh chàm sâu",
        MucBen: "cao",
        GhiChuCaNhan: "Dữ liệu giả cố định (stub GĐ2).",
        TaoLuc: DateTimeOffset.UtcNow);

    [HttpGet("so-tay")]
    [ProducesResponseType<IReadOnlyList<SoTayItemDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<SoTayItemDto>> LayDanhSach([FromQuery] string? nhomMau)
    {
        if (!string.IsNullOrWhiteSpace(nhomMau) &&
            !string.Equals(nhomMau.Trim(), MauGia.NguyenLieu.NhomMau, StringComparison.OrdinalIgnoreCase))
        {
            return Ok(Array.Empty<SoTayItemDto>());
        }

        return Ok(new[] { MauGia });
    }

    [HttpPost("so-tay")]
    [ProducesResponseType<SoTayItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<SoTayItemDto> LuuCongThuc([FromBody] SoTayCreateDto req)
    {
        var created = MauGia with
        {
            Id = Guid.NewGuid(),
            TieuDe = req.TieuDe,
            LoaiSoi = req.LoaiSoi,
            ChatCamMau = req.ChatCamMau,
            GioNgam = req.GioNgam,
            SoLanNhung = req.SoLanNhung,
            MucPhoiSang = req.MucPhoiSang,
            GhiChuCaNhan = req.GhiChuCaNhan,
            TaoLuc = DateTimeOffset.UtcNow,
        };

        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpDelete("so-tay/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult XoaCongThuc(Guid id) => NoContent();

    [HttpPost("mau-thu-nghiem")]
    [ProducesResponseType<MauThuNghiemResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<MauThuNghiemResponseDto> ThemMau([FromBody] MauThuNghiemCreateDto req)
    {
        var mucBen = req.DiemBen >= 70 ? "cao" : req.DiemBen >= 40 ? "vua" : "nhay_cam";
        var resp = new MauThuNghiemResponseDto(
            Id: Guid.NewGuid(),
            NguyenLieu: req.NguyenLieu,
            LoaiSoi: req.LoaiSoi,
            ChatCamMau: req.ChatCamMau,
            GioNgam: req.GioNgam,
            SoLanNhung: req.SoLanNhung,
            MucPhoiSang: req.MucPhoiSang,
            TyLeGhiChu: req.TyLeGhiChu,
            MaHexKetQua: req.MaHexKetQua.ToUpperInvariant(),
            DiemBen: req.DiemBen,
            MucBen: mucBen,
            Nguon: "nguoi_dung",
            TrangThai: "cho_duyet",
            GhiChu: req.GhiChu,
            TaoLuc: DateTimeOffset.UtcNow);

        return StatusCode(StatusCodes.Status201Created, resp);
    }
}
