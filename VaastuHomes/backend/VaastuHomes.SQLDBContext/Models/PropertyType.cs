using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class PropertyType
{
    public int PropertyTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();
}
