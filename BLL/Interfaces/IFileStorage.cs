namespace BLL;

/// <summary>Lưu và đọc tệp. Chỉ làm việc với tên tệp do hệ thống tự sinh, không nhận tên từ người dùng.</summary>
public interface IFileStorage
{
    /// <summary>Lưu nội dung thành một tệp mới, trả về tên tệp do hệ thống sinh (GUID cộng đuôi).</summary>
    Task<string> LuuAsync(string thuMuc, Stream noiDung, string duoiFile);

    /// <summary>Mở tệp để đọc. Ném 404 nếu tệp không có trên đĩa.</summary>
    Stream MoDoc(string thuMuc, string tenLuu);

    /// <summary>Xoá tệp, bỏ qua nếu không xoá được (dùng để dọn tệp mồ côi).</summary>
    void Xoa(string thuMuc, string tenLuu);
}