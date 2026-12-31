using Model;

namespace DAL;

public interface IDanhMucRepository
{
    /// <summary>Kỹ năng của các tin đang đăng, nhiều tin nhất đứng đầu (tối đa 200).</summary>
    Task<List<MucDanhMuc>> KyNangAsync();

    /// <summary>Địa điểm của các tin đang đăng, nhiều tin nhất đứng đầu (tối đa 100).</summary>
    Task<List<MucDanhMuc>> DiaDiemAsync();
}