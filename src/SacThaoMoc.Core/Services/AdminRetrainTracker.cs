namespace SacThaoMoc.Core.Services;

public sealed class AdminRetrainTracker
{
    private readonly Lock _sync = new();
    private bool _dangHuanLuyen;
    private string? _thongBaoGanNhat;

    public bool DangHuanLuyen
    {
        get { lock (_sync) return _dangHuanLuyen; }
    }

    public string? ThongBaoGanNhat
    {
        get { lock (_sync) return _thongBaoGanNhat; }
    }

    public bool TryStart()
    {
        lock (_sync)
        {
            if (_dangHuanLuyen) return false;
            _dangHuanLuyen = true;
            _thongBaoGanNhat = "Đang huấn luyện lại mô hình…";
            return true;
        }
    }

    public void Complete(string message)
    {
        lock (_sync)
        {
            _dangHuanLuyen = false;
            _thongBaoGanNhat = message;
        }
    }
}
