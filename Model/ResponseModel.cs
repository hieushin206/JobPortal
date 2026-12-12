using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

public class ResponseModel
{
    public long TotalItems { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public object Data { get; set; }

    public static ResponseModel Paged(object data, long totalItems, int page, int pageSize)
    {
        return new ResponseModel
        {
            TotalItems = totalItems,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize < 1 ? 10 : (pageSize > 200 ? 200 : pageSize),
            Data = data
        };
    }
}
