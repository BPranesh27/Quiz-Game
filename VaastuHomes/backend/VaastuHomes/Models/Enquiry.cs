using System;
using System.Collections.Generic;

namespace VaastuHomes.Models;

public partial class Enquiry
{
    public int EnquiryId { get; set; }

    public int CustomerId { get; set; }

    public int? PropertyId { get; set; }

    public DateTime EnquiryDate { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual Property? Property { get; set; }
}
