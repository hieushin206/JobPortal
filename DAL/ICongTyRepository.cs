using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model;

namespace DAL;

public interface ICongTyRepository
{
    Task TaoAsync(CongTy ct);
    Task<int> CapNhatAsync(CongTy ct);
    Task<CongTy> LayTheoIdAsync(string ma);
    Task<int> XoaMemAsync(string ma);
    Task<(List<CongTy> Items, long Total)> TimKiemAsync(int page, int pageSize, string tuKhoa, string maChuSoHuu);
}
