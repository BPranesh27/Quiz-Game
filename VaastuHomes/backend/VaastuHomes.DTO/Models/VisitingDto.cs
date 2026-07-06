using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VaastuHomes.DTO.Models
{
    public class VisitingDto
    {
    }

    public class VisitingCreateDto
    {
        public int CustomerId { get; set; }
        public int PropertyId { get; set; }
        public DateTime VisitingDate { get; set; }
        public string VisitingStatus { get; set; }
        public string? Feedback { get; set; }
    }

    public class VisitingUpdateDto
    {
        public DateTime? VisitingDate { get; set; }
        public string? VisitingStatus { get; set; }
        public string? Feedback { get; set; }
    }

    public class VisitingReadDto
    {
        public int VisitingId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public DateTime VisitingDate { get; set; }
        public string VisitingStatus { get; set; }
        public string? Feedback { get; set; }
    }
}
