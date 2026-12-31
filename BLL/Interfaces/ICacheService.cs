namespace BLL;

/// <summary>Kết quả đọc cache: giá trị và cho biết lấy từ cache hay vừa tính mới.</summary>
public class KetQuaCache<T>
{
    public T GiaTri { get; set; }
    public bool TuCache { get; set; }
}

public interface ICacheService
{
    /// <summary>
    /// Lấy từ cache theo khóa; nếu chưa có (hoặc lamMoi = true) thì gọi taoMoi, lưu lại trong thời gian ttl rồi trả về.
    /// Lỗi của cache (ví dụ Redis tắt) chỉ ghi log, hệ thống vẫn chạy bằng dữ liệu gốc.
    /// </summary>
    Task<KetQuaCache<T>> LayHoacTaoAsync<T>(string khoa, TimeSpan ttl, Func<Task<T>> taoMoi, bool lamMoi = false);

    Task XoaAsync(string khoa);
}