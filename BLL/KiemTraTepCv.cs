using System.IO.Compression;
using Model;

namespace BLL;

/// <summary>
/// Kiểm tra tệp CV tải lên: không rỗng, đúng đuôi cho phép, nội dung thật sự khớp với đuôi
/// (chữ ký file), và với .docx thì phải là gói Word thật. Không tin tên tệp hay Content-Type do client gửi.
/// </summary>
public static class KiemTraTepCv
{
    public static readonly Dictionary<string, string> LoaiNoiDung = new()
    {
        { ".pdf", "application/pdf" },
        { ".doc", "application/msword" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" }
    };

    /// <summary>Trả về đuôi hợp lệ (chữ thường) hoặc ném lỗi 400.</summary>
    public static string KiemTra(string tenFile, MemoryStream noiDung)
    {
        if (noiDung.Length == 0)
            throw AppException.BadRequest("Tệp tải lên bị rỗng.");

        var duoi = Path.GetExtension(tenFile ?? "").ToLowerInvariant();
        if (!LoaiNoiDung.ContainsKey(duoi))
            throw AppException.BadRequest("Chỉ chấp nhận tệp .pdf, .doc hoặc .docx.");

        var buf = noiDung.GetBuffer();
        var dai = (int)noiDung.Length;

        var hopLe = duoi switch
        {
            ".pdf" => BatDauBang(buf, dai, 0x25, 0x50, 0x44, 0x46, 0x2D),                              // %PDF-
            ".doc" => BatDauBang(buf, dai, 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1),          // OLE2
            ".docx" => BatDauBang(buf, dai, 0x50, 0x4B, 0x03, 0x04) && LaGoiWord(buf, dai),          // ZIP có word/document.xml
            _ => false
        };

        if (!hopLe)
            throw AppException.BadRequest("Nội dung tệp không khớp với định dạng " + duoi + ".");
        return duoi;
    }

    private static bool BatDauBang(byte[] du, int dai, params byte[] chuKy)
    {
        if (dai < chuKy.Length) return false;
        for (var i = 0; i < chuKy.Length; i++)
            if (du[i] != chuKy[i]) return false;
        return true;
    }

    // .docx thật là một gói ZIP chứa word/document.xml. Một tệp .zip, .xlsx đổi đuôi sẽ không có mục này.
    private static bool LaGoiWord(byte[] du, int dai)
    {
        try
        {
            using var ms = new MemoryStream(du, 0, dai, writable: false);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
            return zip.GetEntry("word/document.xml") != null;
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }
}