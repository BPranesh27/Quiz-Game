using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VaastuHomes.DTO.Models
{
    public class CustomerDto
    {
    }

    public class CustomerCreateDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public decimal? Budget { get; set; }
        public int InterestedPropertyTypeId { get; set; }
        public int InterestedLocationId { get; set; }
        public string Notes { get; set; }
    }

    public class CustomerUpdateDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public decimal? Budget { get; set; }
        public int InterestedPropertyTypeId { get; set; }
        public int InterestedLocationId { get; set; }
        public string Notes { get; set; }
    }

    public class CustomerReadDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public decimal? Budget { get; set; }
        public int? InterestedPropertyTypeId { get; set; }
        public int? InterestedLocationId { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }



}
