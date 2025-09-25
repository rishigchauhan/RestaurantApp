using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Commands
{
    public record DeleteRestaurantCommand(int Id) : IRequest;
}
