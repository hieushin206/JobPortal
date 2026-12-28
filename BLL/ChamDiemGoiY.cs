using Model;

namespace BLL;

public static class ChamDiemGoiY
{
    public const int DiemMoiKyNang = 3;
    public const int DiemDiaDiem = 2;
    public const int DiemMucLuong = 1;

    /// <summary>Tách chuỗi "C#, .NET, SQL" thành danh sách đã cắt khoảng trắng, bỏ mục rỗng, không trùng (không phân biệt hoa thường).</summary>
    public static List<string> TachKyNang(string chuoi)
    {
        var kq = new List<string>();
        if (string.IsNullOrWhiteSpace(chuoi)) return kq;

        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var phan in chuoi.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var s = phan.Trim();
            if (s.Length == 0 || s.Length > 50) continue;
            if (daCo.Add(s)) kq.Add(s);
        }
        return kq;
    }

    /// <summary>
    /// Điền diem_phu_hop, ky_nang_trung, trung_dia_diem, dung_muc_luong vào tin.
    /// Trả về true nếu tin ĐỦ ĐIỀU KIỆN gợi ý: phải trùng ít nhất một kỹ năng hoặc trùng địa điểm.
    /// Mức lương chỉ cộng thêm điểm để xếp thứ tự, không tự nó làm tin đủ điều kiện.
    /// </summary>
    public static bool Cham(UngVien ungVien, GoiYViecLam tin)
    {
        var kyNangUngVien = new HashSet<string>(TachKyNang(ungVien.ky_nang), StringComparer.OrdinalIgnoreCase);

        tin.ky_nang_trung = TachKyNang(tin.ky_nang).Where(k => kyNangUngVien.Contains(k)).ToList();

        tin.trung_dia_diem = !string.IsNullOrWhiteSpace(ungVien.dia_diem_mong_muon)
                             && !string.IsNullOrWhiteSpace(tin.dia_diem)
                             && string.Equals(ungVien.dia_diem_mong_muon.Trim(), tin.dia_diem.Trim(), StringComparison.OrdinalIgnoreCase);

        tin.dung_muc_luong = ungVien.luong_mong_muon.HasValue
                             && tin.luong_toi_da.HasValue
                             && tin.luong_toi_da.Value >= ungVien.luong_mong_muon.Value;

        tin.diem_phu_hop = tin.ky_nang_trung.Count * DiemMoiKyNang
                           + (tin.trung_dia_diem ? DiemDiaDiem : 0)
                           + (tin.dung_muc_luong ? DiemMucLuong : 0);

        return tin.ky_nang_trung.Count > 0 || tin.trung_dia_diem;
    }
}