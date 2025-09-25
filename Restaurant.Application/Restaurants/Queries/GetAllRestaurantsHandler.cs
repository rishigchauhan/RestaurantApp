using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Common.Interfaces;
using Restaurant.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Queries
{
    public class GetAllRestaurantsHandler : IRequestHandler<GetAllRestaurantsQuery, List<RestaurantListDto>>
    {
        private readonly IAppDbContext _db;
        public GetAllRestaurantsHandler(IAppDbContext db) => _db = db;

        public async Task<List<RestaurantListDto>> Handle(GetAllRestaurantsQuery request, CancellationToken ct)
        {
            var q = _db.Restaurants.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim().ToLower();
                q = q.Where(r => r.Name.ToLower().Contains(s) || (r.City ?? "").ToLower().Contains(s));
            }

            return await q
                .OrderByDescending(r => r.Rating)
                .Select(r => new RestaurantListDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    City = r.City,
                    Phone = r.Phone,
                    Rating = r.Rating,
                    IsActive = r.IsActive
                })
                .ToListAsync(ct);
        }
    }
}
