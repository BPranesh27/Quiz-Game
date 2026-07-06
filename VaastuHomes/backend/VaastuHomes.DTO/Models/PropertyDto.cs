using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VaastuHomes.DTO.Models
{
    public class PropertyGetDto
    {
        public int PropertyId { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string YoutubeUrl { get; set; }

        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public int BuilderId { get; set; }
        public string BuilderName { get; set; }

        public int PropertyTypeId { get; set; }
        public string PropertyTypeName { get; set; }
    }


    public class PropertyCreateDto
    {
        public string Title { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string YoutubeUrl { get; set; }
        public int BuilderId { get; set; }
        public string Status { get; set; }   // Example: "Available", "Sold"
        public int PropertyTypeId { get; set; }
    }

    public class PropertyUpdateDto
    {
        public int PropertyId { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string YoutubeUrl { get; set; }
        public int BuilderId { get; set; }
        public string Status { get; set; }
        public int PropertyTypeId { get; set; }
    }

    public class PropertyFilterDto
    {
        public int? BuilderId { get; set; }
        public string Location { get; set; }
        public int? PropertyTypeId { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public string Title { get; set; }
    }


}
