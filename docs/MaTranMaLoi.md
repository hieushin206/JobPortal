# Ma trận mã lỗi của JobPortal API

Mọi lỗi đều trả JSON theo định dạng ProblemDetails: `status`, `title` (kèm `detail` nếu có).
API không trả stack trace hay chi tiết SQL.

| Mã       | Khi nào xảy ra                                                                            | Ví dụ                                               | Request Postman chứng minh                                                     |
| -------- | ----------------------------------------------------------------------------------------- | --------------------------------------------------- | ------------------------------------------------------------------------------ |
| 400      | Dữ liệu không hợp lệ: thiếu trường, sai định dạng, JSON hỏng, cột sắp xếp ngoài danh sách | Mật khẩu yếu, email sai, hạn nộp ở quá khứ          | A6, A7, J4 đến J6, J15, R21, B9, B14, E1 đến E4                                |
| 401      | Chưa đăng nhập hoặc token sai, hết hạn                                                    | Gọi `/me` không token, đăng nhập sai mật khẩu       | A11, A12, T1, T2, R1, R6, R9, R16, E5                                          |
| 403      | Đã đăng nhập nhưng sai vai trò hoặc không phải chủ sở hữu                                 | Applicant tạo công ty, Employer B sửa công ty của A | R2 đến R5, R7, R10 đến R12, R17, R18, R22, R29, I3, I4, I10, I15, I16, I18, E6 |
| 404      | Tài nguyên không tồn tại, hoặc người gọi không được phép biết là có tồn tại               | Tin nháp của người khác                             | J8, J17, I11, I12, E7                                                          |
| 405, 415 | Sai phương thức HTTP hoặc sai kiểu dữ liệu gửi lên                                        | GET vào API chỉ nhận POST                           | E9, E10                                                                        |
| 409      | Trùng dữ liệu                                                                             | Đăng ký trùng tên đăng nhập hoặc email              | A2, A3, E8                                                                     |
| 429      | Gửi quá nhiều yêu cầu vào API xác thực (tối đa 10 lần mỗi phút mỗi IP)                    | Dò mật khẩu bằng đăng nhập liên tục                 | Collection `JobPortal.RateLimit`, L01 đến L14                                  |

## Ghi chú

- **401 và 403:** 401 là "hệ thống chưa biết bạn là ai", 403 là "biết bạn là ai nhưng bạn không được phép".
- **404 cho tin nháp của người khác** là chủ ý, để người ngoài không biết tin đó có tồn tại.
- **Đăng nhập sai** luôn trả cùng một thông báo dù sai tên hay sai mật khẩu, để chống dò tài khoản.
- **429** có header `Retry-After` cho biết số giây phải đợi.
