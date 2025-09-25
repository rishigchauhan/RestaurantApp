using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<RestaurantEntity> Restaurants { get; }
        DbSet<MenuCategory> MenuCategories { get; }
        DbSet<MenuItem> MenuItems { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
