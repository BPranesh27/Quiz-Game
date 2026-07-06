using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? City { get; set; }

    public decimal? Budget { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int InterestedPropertyTypeId { get; set; }

    public int InterestedLocationId { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();

    public virtual Location InterestedLocation { get; set; } = null!;

    public virtual PropertyType InterestedPropertyType { get; set; } = null!;

    public virtual ICollection<Visiting> Visitings { get; set; } = new List<Visiting>();
}
