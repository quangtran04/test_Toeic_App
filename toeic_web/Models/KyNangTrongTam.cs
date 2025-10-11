using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class KyNangTrongTam
{
    public long Id { get; set; }

    public string MaLoTrinh { get; set; } = null!;

    public string TenKyNang { get; set; } = null!;

    public string? MoTa { get; set; }

    public string? MucDoQuanTrong { get; set; }

    public virtual LoTrinhCoSan MaLoTrinhNavigation { get; set; } = null!;
}
