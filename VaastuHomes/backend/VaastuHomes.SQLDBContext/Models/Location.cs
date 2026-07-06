using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class Location
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();

    public virtual ICollection<SubLocation> SubLocations { get; set; } = new List<SubLocation>();
}
