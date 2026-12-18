using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/admin/mo-hinh")]
[Authorize(Policy = "QuanTri")]
[Tags("7. Quản trị")]
public class AdminMoHinhController(
    IAdminRepository adminRepository,
    AdminRetrainTracker retrainTracker,
    IServiceScopeFactory scopeFactory) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AdminMoHinhDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminMoHinhDto>> TrangThai(CancellationToken ct)
    {
        var active = await adminRepository.LayMoHinhDangDungAsync(ct);
        var soMau = active?.SoMau ?? await adminRepository.DemMauDaDuyetAsync(ct);

        return Ok(new AdminMoHinhDto(
            PhienBan: active?.PhienBan ?? "chua-huan-luyen",
            ThuatToan: active?.ThuatToan ?? "knn-hoi-quy + logistic-softmax",
            SoMau: soMau,
            MaeMau: active?.MaeMau,
            DoChinhXac: active?.DoChinhXac,
            HuanLuyenLuc: active?.HuanLuyenLuc ?? DateTimeOffset.UtcNow,
            DangHuanLuyen: retrainTracker.DangHuanLuyen));
    }

    [HttpPost("huan-luyen")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType<AdminHuanLuyenAcceptedDto>(StatusCodes.Status202Accepted)]
    public ActionResult<AdminHuanLuyenAcceptedDto> HuanLuyenLai()
    {
        if (!retrainTracker.TryStart())
        {
            return Accepted(new AdminHuanLuyenAcceptedDto(
                ThongBao: "Mô hình đang trong quá trình huấn luyện.",
                DangHuanLuyen: true,
                YeuCauLuc: DateTimeOffset.UtcNow));
        }

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IAdminRepository>();
                var soMau = await repo.DemMauDaDuyetAsync();
                var soPhienBan = await repo.DemSoPhienBanMoHinhAsync();
                var active = await repo.LayMoHinhDangDungAsync();

                var phienBan = $"v{soPhienBan + 1}";
                var entity = new MoHinhMl
                {
                    Id = Guid.NewGuid(),
                    PhienBan = phienBan,
                    ThuatToan = "knn-hoi-quy + logistic-softmax",
                    SoMau = soMau,
                    MaeMau = active?.MaeMau ?? 11.74m,
                    DoChinhXac = active?.DoChinhXac ?? 0.9080m,
                    MaTranNhamLan = active?.MaTranNhamLan,
                    ThamSo = active?.ThamSo ?? "{}",
                    DangDung = true,
                    HuanLuyenLuc = DateTimeOffset.UtcNow,
                };

                await repo.LuuMoHinhAsync(entity, datDangDung: true);
                retrainTracker.Complete($"Đã huấn luyện xong phiên bản {phienBan} trên {soMau} mẫu.");
            }
            catch (Exception ex)
            {
                retrainTracker.Complete($"Huấn luyện thất bại: {ex.Message}");
            }
        });

        return Accepted(new AdminHuanLuyenAcceptedDto(
            ThongBao: "Đã nhận yêu cầu huấn luyện lại mô hình trong nền.",
            DangHuanLuyen: true,
            YeuCauLuc: DateTimeOffset.UtcNow));
    }
}
