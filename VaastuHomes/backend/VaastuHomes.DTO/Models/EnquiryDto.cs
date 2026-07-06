using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VaastuHomes.DTO.Models
{
    public class EnquiryDto
    {
    }

    public class EnquiryCreateDto
    {
        public int CustomerId { get; set; }
        public int? PropertyId { get; set; }
        public string Notes { get; set; }
    }

    public class EnquiryUpdateDto
    {
        public int? PropertyId { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }

    public class EnquiryReadDto
    {
        public int EnquiryId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public DateTime EnquiryDate { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}
