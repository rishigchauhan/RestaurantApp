using MediatR;
using Restaurant.Application.Common.Interfaces;
using Restaurant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Commands
{
    public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, int>
    {
        private readonly IAppDbContext _db;
        public CreateRestaurantHandler(IAppDbContext db) => _db = db;

        public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken ct)
        {
            var e = new RestaurantEntity
            {
                Name = request.Dto.Name,
                Description = request.Dto.Description,
                Address = request.Dto.Address,
                City = request.Dto.City,
                Phone = request.Dto.Phone,
                OpeningHours = request.Dto.OpeningHours,
                Rating = request.Dto.Rating,
                IsActive = request.Dto.IsActive,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.Restaurants.Add(e);
            await _db.SaveChangesAsync(ct);
            return e.Id;
        }
    }
}
