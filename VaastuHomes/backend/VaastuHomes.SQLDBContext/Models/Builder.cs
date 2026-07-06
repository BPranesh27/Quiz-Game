using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class Builder
{
    public int BuilderId { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();
}
