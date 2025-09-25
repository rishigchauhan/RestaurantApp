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
   public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IAppDbContext _db;
    public DeleteRestaurantHandler(IAppDbContext db) => _db = db;

    // NOTE: return type is Task (not Task<Unit>)
    public async Task Handle(DeleteRestaurantCommand request, CancellationToken ct)
    {
        var e = await _db.Restaurants.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (e is null) return;

        _db.Restaurants.Remove(e);
        await _db.SaveChangesAsync(ct);
    }
}
}
