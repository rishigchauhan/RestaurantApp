using MediatR;
using Restaurant.Application.Common.Interfaces;
using Restaurant.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Queries
{
    public record GetAllRestaurantsQuery(string? Search = null) : IRequest<List<RestaurantListDto>>;
   
}
