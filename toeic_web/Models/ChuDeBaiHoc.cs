using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class ChuDeBaiHoc
{
    public long Id { get; set; }

    public string MaLoTrinh { get; set; } = null!;

    public string TenChuDe { get; set; } = null!;

    public string? MoTa { get; set; }

    public virtual LoTrinhCoSan MaLoTrinhNavigation { get; set; } = null!;
}
