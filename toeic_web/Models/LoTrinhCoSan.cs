using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class LoTrinhCoSan
{
    public string MaLoTrinh { get; set; } = null!;

    public string TenLoTrinh { get; set; } = null!;

    public string? MoTa { get; set; }

    public int? MucTieuDiem { get; set; }

    public int? TongSoBai { get; set; }

    public string? ThoiGianDuKien { get; set; }

    public string? CapDo { get; set; }

    public string? LoaiLoTrinh { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<BaiHoc> BaiHocs { get; set; } = new List<BaiHoc>();

    public virtual ICollection<ChuDeBaiHoc> ChuDeBaiHocs { get; set; } = new List<ChuDeBaiHoc>();

    public virtual ICollection<DangKyLoTrinh> DangKyLoTrinhs { get; set; } = new List<DangKyLoTrinh>();

    public virtual ICollection<KyNangTrongTam> KyNangTrongTams { get; set; } = new List<KyNangTrongTam>();

    public virtual ICollection<LichHocTap> LichHocTaps { get; set; } = new List<LichHocTap>();
}
