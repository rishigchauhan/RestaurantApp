using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Dtos
{
    public class RestaurantListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? City { get; set; }
        public string? Phone { get; set; }
        public decimal Rating { get; set; }
        public bool IsActive { get; set; }
    }
}
