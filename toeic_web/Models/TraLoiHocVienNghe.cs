using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class TraLoiHocVienNghe
{
    public int MaTraLoi { get; set; }

    public int? MaKetQua { get; set; }

    public string? MaCauHoi { get; set; }

    public int? MaDapAnChon { get; set; }

    public bool? DungSai { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual CauHoiNghe? MaCauHoiNavigation { get; set; }

    public virtual DapAnNghe? MaDapAnChonNavigation { get; set; }

    public virtual KetQuaBaiNghe? MaKetQuaNavigation { get; set; }
}
