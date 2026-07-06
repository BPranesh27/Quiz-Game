using System;
using System.Collections.Generic;

namespace VaastuHomes.SQLDBContext.Models;

public partial class Property
{
    public int PropertyId { get; set; }

    public string Title { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? YoutubeUrl { get; set; }

    public int BuilderId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int PropertyTypeId { get; set; }

    public int? LocationId { get; set; }

    public int? SublocationId { get; set; }

    public virtual Builder Builder { get; set; } = null!;

    public virtual ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();

    public virtual Location? LocationNavigation { get; set; }

    public virtual ICollection<PropertyPhoto> PropertyPhotos { get; set; } = new List<PropertyPhoto>();

    public virtual PropertyType PropertyType { get; set; } = null!;

    public virtual SubLocation? Sublocation { get; set; }

    public virtual ICollection<Visiting> Visitings { get; set; } = new List<Visiting>();
}
