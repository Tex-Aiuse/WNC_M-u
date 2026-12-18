using System.Security.Cryptography;
using System.Text;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public sealed record AdminLoginOutcome(
    bool Success,
    AdminThongTinDto? Admin,
    bool IsLocked,
    string ErrorMessage);

public class AdminAuthService(IAdminRepository adminRepository)
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    public async Task BaoDamAdminMacDinhAsync(string email, string matKhau, string hoTen, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau)) return;
        if (await adminRepository.DemAdminAsync(ct) > 0) return;

        await adminRepository.ThemAdminAsync(new QuanTriVien
        {
            Id = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            MatKhauHash = BamMatKhau(matKhau),
            HoTen = string.IsNullOrWhiteSpace(hoTen) ? "Quản trị viên" : hoTen.Trim(),
            VaiTro = "quan_tri",
            SoLanSai = 0,
            CreatedAt = DateTimeOffset.UtcNow,
        }, ct);
    }

    public async Task<AdminLoginOutcome> DangNhapAsync(
        string email,
        string matKhau,
        DateTimeOffset? now = null,
        CancellationToken ct = default)
    {
        var currentTime = now ?? DateTimeOffset.UtcNow;
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || string.IsNullOrEmpty(matKhau))
        {
            return new AdminLoginOutcome(false, null, false, "Email hoặc mật khẩu không đúng.");
        }

        var admin = await adminRepository.LayAdminTheoEmailAsync(normalizedEmail, ct);
        if (admin is null)
        {
            return new AdminLoginOutcome(false, null, false, "Email hoặc mật khẩu không đúng.");
        }

        if (admin.KhoaDen.HasValue && admin.KhoaDen.Value > currentTime)
        {
            return new AdminLoginOutcome(false, null, true, "Tài khoản đang bị tạm khóa do nhập sai nhiều lần. Vui lòng thử lại sau.");
        }

        if (!KiemTraMatKhau(matKhau, admin.MatKhauHash))
        {
            admin.SoLanSai++;
            bool locked = admin.SoLanSai >= MaxFailedAttempts;
            if (locked)
            {
                admin.KhoaDen = currentTime.Add(LockDuration);
                admin.SoLanSai = 0;
            }

            await adminRepository.CapNhatAdminAsync(admin, ct);
            var msg = locked
                ? "Tài khoản bị tạm khóa 15 phút do nhập sai 5 lần liên tiếp."
                : "Email hoặc mật khẩu không đúng.";
            return new AdminLoginOutcome(false, null, locked, msg);
        }

        if (admin.SoLanSai > 0 || admin.KhoaDen.HasValue)
        {
            admin.SoLanSai = 0;
            admin.KhoaDen = null;
            await adminRepository.CapNhatAdminAsync(admin, ct);
        }

        return new AdminLoginOutcome(
            true,
            new AdminThongTinDto(admin.Id, admin.Email, admin.HoTen, admin.VaiTro),
            false,
            string.Empty);
    }

    // PBKDF2-SHA256 (100_000 iterations, salt 16 bytes) thuần .NET để SacThaoMoc.Core không phụ thuộc ASP.NET Identity
    public static string BamMatKhau(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);
        return $"v1${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool KiemTraMatKhau(string password, string storedHash)
    {
        var parts = storedHash.Split('$');
        if (parts.Length != 3 || parts[0] != "v1") return false;
        try
        {
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                100_000,
                HashAlgorithmName.SHA256,
                expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch
        {
            return false;
        }
    }
}
