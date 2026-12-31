using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace BLL;

/// <summary>Cache qua IDistributedCache: Redis khi có cấu hình Redis:Configuration, ngược lại dùng bộ nhớ của tiến trình.</summary>
public class CacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CacheService> _logger;

    public CacheService(IDistributedCache cache, ILogger<CacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<KetQuaCache<T>> LayHoacTaoAsync<T>(string khoa, TimeSpan ttl, Func<Task<T>> taoMoi, bool lamMoi = false)
    {
        if (!lamMoi)
        {
            try
            {
                var daLuu = await _cache.GetStringAsync(khoa);
                if (daLuu != null)
                    return new KetQuaCache<T> { GiaTri = JsonSerializer.Deserialize<T>(daLuu), TuCache = true };
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Đọc cache thất bại ({Khoa}), dùng dữ liệu gốc.", khoa);
            }
        }

        var giaTri = await taoMoi();

        try
        {
            var tuyChon = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl };
            await _cache.SetStringAsync(khoa, JsonSerializer.Serialize(giaTri), tuyChon);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ghi cache thất bại ({Khoa}).", khoa);
        }

        return new KetQuaCache<T> { GiaTri = giaTri, TuCache = false };
    }

    public async Task XoaAsync(string khoa)
    {
        try
        {
            await _cache.RemoveAsync(khoa);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Xoá cache thất bại ({Khoa}).", khoa);
        }
    }
}