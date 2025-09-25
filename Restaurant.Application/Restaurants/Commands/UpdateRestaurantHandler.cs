using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Commands
{
    public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand>
    {
        private readonly IAppDbContext _db;
        public UpdateRestaurantHandler(IAppDbContext db) => _db = db;

        // NOTE: return type is Task (not Task<Unit>)
        public async Task Handle(UpdateRestaurantCommand request, CancellationToken ct)
        {
            var e = await _db.Restaurants.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
            if (e == null) throw new KeyNotFoundException("Restaurant not found");

            e.Name = request.Dto.Name;
            e.Description = request.Dto.Description;
            e.Address = request.Dto.Address;
            e.City = request.Dto.City;
            e.Phone = request.Dto.Phone;
            e.OpeningHours = request.Dto.OpeningHours;
            e.Rating = request.Dto.Rating;
            e.IsActive = request.Dto.IsActive;

            await _db.SaveChangesAsync(ct);
        }
    }
}
