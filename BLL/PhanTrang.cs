using Model;

namespace BLL;

public static class PhanTrang
{
    public static ResponseModel Tao<T>(List<T> items, long total, int page, int pageSize)
    {
        return new ResponseModel
        {
            TotalItems = total,
            Page = page,
            PageSize = pageSize,
            Data = items
        };
    }
}