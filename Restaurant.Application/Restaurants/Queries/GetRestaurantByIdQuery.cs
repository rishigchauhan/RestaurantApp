using MediatR;
using Restaurant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Queries
{

    public record GetRestaurantByIdQuery(int Id) : IRequest<RestaurantEntity?>;
}
