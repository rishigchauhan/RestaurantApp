using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Domain.Entities
{
    public class RestaurantEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public string? OpeningHours { get; set; }
        public decimal Rating { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } 

        public List<MenuCategory> Categories { get; set; } = new();
    }
}
