using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

public class AppException : Exception
{
    public int StatusCode { get; }

    public AppException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }

    public static AppException BadRequest(string message) => new(message, 400);
    public static AppException Unauthorized(string message) => new(message, 401);
    public static AppException Forbidden(string message = "Bạn không có quyền thực hiện thao tác này.") => new(message, 403);
    public static AppException NotFound(string message = "Không tìm thấy dữ liệu.") => new(message, 404);
    public static AppException Conflict(string message) => new(message, 409);
}
