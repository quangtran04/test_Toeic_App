using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class TraLoiHocVienDoc
{
    public int MaTraLoi { get; set; }

    public int? MaKetQua { get; set; }

    public string? MaCauHoi { get; set; }

    public int? MaDapAnChon { get; set; }

    public bool? DungSai { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual CauHoiDoc? MaCauHoiNavigation { get; set; }

    public virtual DapAnDoc? MaDapAnChonNavigation { get; set; }

    public virtual KetQuaBaiDoc? MaKetQuaNavigation { get; set; }
}
