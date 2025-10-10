using System;
using System.Collections.Generic;

namespace toeic_web.Models;

public partial class SchemaMigration1
{
    public long Version { get; set; }

    public DateTime? InsertedAt { get; set; }
}
