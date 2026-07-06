using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class SubLocation
{
    public int SubLocationId { get; set; }

    public string? SubLocationName { get; set; }

    public int? LocationId { get; set; }

    public virtual Location? Location { get; set; }

    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();
}
