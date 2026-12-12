using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

/// <summary>Bảng cong_ty.</summary>
public class CongTy
{
    public string ma_cong_ty { get; set; }
    public string ma_chu_so_huu { get; set; }
    public string ten_cong_ty { get; set; }
    public string mo_ta { get; set; }
    public string website { get; set; }
    public string dia_chi { get; set; }
    public string duong_dan_logo { get; set; }
    public DateTime ngay_tao { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}
