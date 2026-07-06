using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class PropertyPhoto
{
    public int PhotoId { get; set; }

    public int PropertyId { get; set; }

    public string PhotoUrl { get; set; } = null!;

    public DateTime UploadedAt { get; set; }

    public virtual Property Property { get; set; } = null!;
}
