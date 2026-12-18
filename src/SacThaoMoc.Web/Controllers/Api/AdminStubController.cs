using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;

namespace SacThaoMoc.Web.Controllers.Api;

// TODO(M6): Thay stub bằng cookie auth + policy QuanTri + thao tác DB thật (T-551..T-554)
[ApiController]
[Route("api/admin")]
[Tags("7. Quản trị [Stub]")]
public class AdminStubController : ControllerBase
{
    [HttpPost("dang-nhap")]
    [ProducesResponseType<AdminThongTinDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<AdminThongTinDto> DangNhap([FromBody] AdminDangNhapDto req)
        => Ok(new AdminThongTinDto(
            Id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Email: req.Email,
            HoTen: "Quản trị viên (Stub)",
            VaiTro: "quan_tri"));

    [HttpPost("dang-xuat")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DangXuat() => NoContent();

    [HttpGet("toi")]
    [ProducesResponseType<AdminThongTinDto>(StatusCodes.Status200OK)]
    public ActionResult<AdminThongTinDto> Toi()
        => Ok(new AdminThongTinDto(
            Id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Email: "admin@sacthaomoc.local",
            HoTen: "Quản trị viên (Stub)",
            VaiTro: "quan_tri"));

    [HttpGet("nguyen-lieu")]
    [ProducesResponseType<PagedResultDto<NguyenLieuItemDto>>(StatusCodes.Status200OK)]
    public ActionResult<PagedResultDto<NguyenLieuItemDto>> DanhSachNguyenLieu()
        => Ok(new PagedResultDto<NguyenLieuItemDto>(Array.Empty<NguyenLieuItemDto>(), 1, 20, 0));

    [HttpPost("nguyen-lieu")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult ThemNguyenLieu([FromBody] AdminNguyenLieuUpsertDto req)
        => StatusCode(StatusCodes.Status201Created, new { id = Guid.NewGuid(), slug = req.Slug, ten = req.Ten });

    [HttpPut("nguyen-lieu/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult SuaNguyenLieu(Guid id, [FromBody] AdminNguyenLieuUpsertDto req)
        => Ok(new { id, slug = req.Slug, ten = req.Ten });

    [HttpDelete("nguyen-lieu/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult XoaNguyenLieu(Guid id) => NoContent();

    [HttpGet("mau-thu-nghiem")]
    [ProducesResponseType<IReadOnlyList<MauThuNghiemResponseDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<MauThuNghiemResponseDto>> HangDoiDuyet([FromQuery] string? trangThai = "cho_duyet")
    {
        var items = new[]
        {
            new MauThuNghiemResponseDto(
                Id: Guid.Parse("33333333-3333-3333-3333-333333333333"),
                NguyenLieu: "cham-tu-nhien",
                LoaiSoi: "lua",
                ChatCamMau: "nuoc-tro",
                GioNgam: 6,
                SoLanNhung: 3,
                MucPhoiSang: 2,
                TyLeGhiChu: "1 kg lá chàm / 1 kg vải",
                MaHexKetQua: "#2B4E88",
                DiemBen: 82,
                MucBen: "cao",
                Nguon: "nguoi_dung",
                TrangThai: trangThai ?? "cho_duyet",
                GhiChu: "Mẫu thử chờ duyệt (stub GĐ2).",
                TaoLuc: DateTimeOffset.UtcNow)
        };

        return Ok(items);
    }

    [HttpPatch("mau-thu-nghiem/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult DuyetMau(Guid id, [FromBody] AdminMauDuyetDto req)
        => Ok(new { id, trangThai = req.TrangThai });

    [HttpGet("mo-hinh")]
    [ProducesResponseType<AdminMoHinhDto>(StatusCodes.Status200OK)]
    public ActionResult<AdminMoHinhDto> TrangThaiMoHinh()
        => Ok(new AdminMoHinhDto(
            PhienBan: "stub-v0",
            ThuatToan: "knn-hoi-quy + logistic-softmax",
            SoMau: 437,
            MaeMau: null,
            DoChinhXac: null,
            HuanLuyenLuc: DateTimeOffset.UtcNow,
            DangHuanLuyen: false));

    [HttpPost("mo-hinh/huan-luyen")]
    [ProducesResponseType<AdminHuanLuyenAcceptedDto>(StatusCodes.Status202Accepted)]
    public ActionResult<AdminHuanLuyenAcceptedDto> HuanLuyenLai()
        => Accepted(new AdminHuanLuyenAcceptedDto(
            ThongBao: "[Stub] Đã nhận yêu cầu huấn luyện lại mô hình.",
            DangHuanLuyen: true,
            YeuCauLuc: DateTimeOffset.UtcNow));
}
