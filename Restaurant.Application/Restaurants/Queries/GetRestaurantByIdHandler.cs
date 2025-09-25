using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Common.Interfaces;
using Restaurant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Queries
{
    public class GetRestaurantByIdHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantEntity?>
    {
        private readonly IAppDbContext _db;
        public GetRestaurantByIdHandler(IAppDbContext db) => _db = db;

        public async Task<RestaurantEntity?> Handle(GetRestaurantByIdQuery request, CancellationToken ct)
        {
            return await _db.Restaurants
                .Include(r => r.Categories)
                    .ThenInclude(c => c.Items)
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        }
    }
}
