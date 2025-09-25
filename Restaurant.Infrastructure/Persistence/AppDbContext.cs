using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Common.Interfaces;
using Restaurant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence
{
    public class AppDbContext : DbContext, IAppDbContext
    {
        public DbSet<RestaurantEntity> Restaurants => Set<RestaurantEntity>();
        public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.UseSerialColumns();

            b.Entity<RestaurantEntity>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(120).IsRequired();
                e.Property(x => x.Description).HasMaxLength(400);
                e.Property(x => x.Address).HasMaxLength(200);
                e.Property(x => x.City).HasMaxLength(80);
                e.Property(x => x.OpeningHours).HasMaxLength(120);

                // numeric(2,1) e.g. 4.5
                e.Property(x => x.Rating).HasPrecision(2, 1);

                // Just map the property (no dynamic default!)
                e.Property(x => x.CreatedAtUtc);

                e.HasMany(r => r.Categories)
                 .WithOne(c => c.Restaurant!)
                 .HasForeignKey(c => c.RestaurantId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<MenuCategory>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.HasMany(c => c.Items)
                 .WithOne(i => i.MenuCategory!)
                 .HasForeignKey(i => i.MenuCategoryId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<MenuItem>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(120).IsRequired();
                e.Property(x => x.Description).HasMaxLength(300);
                e.Property(x => x.Price).HasPrecision(18, 2);
            });

            // ---- Seed data (no dynamic DateTime/Guid) ----
            b.Entity<RestaurantEntity>().HasData(
                new RestaurantEntity { Id = 1, Name = "Spice Route", City = "Delhi", Phone = "011-12345678", Rating = 4.3m, OpeningHours = "11:00-23:00", IsActive = true },
                new RestaurantEntity { Id = 2, Name = "Tandoori Tales", City = "Jaipur", Phone = "0141-2223344", Rating = 4.6m, OpeningHours = "12:00-22:30", IsActive = true }
            );

            b.Entity<MenuCategory>().HasData(
                new MenuCategory { Id = 1, Name = "Starters", RestaurantId = 1 },
                new MenuCategory { Id = 2, Name = "Mains", RestaurantId = 1 },
                new MenuCategory { Id = 3, Name = "Desserts", RestaurantId = 1 },
                new MenuCategory { Id = 4, Name = "Starters", RestaurantId = 2 },
                new MenuCategory { Id = 5, Name = "Mains", RestaurantId = 2 }
            );

            b.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, Name = "Paneer Tikka", Description = "Smoky cottage cheese", Price = 249m, IsVeg = true, IsAvailable = true, MenuCategoryId = 1 },
                new MenuItem { Id = 2, Name = "Chicken Tandoori", Description = "Classic tandoor", Price = 329m, IsVeg = false, IsAvailable = true, MenuCategoryId = 2 },
                new MenuItem { Id = 3, Name = "Gulab Jamun", Description = "Warm & sweet", Price = 149m, IsVeg = true, IsAvailable = true, MenuCategoryId = 3 },
                new MenuItem { Id = 4, Name = "Hara Bhara Kebab", Description = "Spinach & peas", Price = 199m, IsVeg = true, IsAvailable = true, MenuCategoryId = 4 },
                new MenuItem { Id = 5, Name = "Butter Chicken", Description = "Creamy gravy", Price = 349m, IsVeg = false, IsAvailable = true, MenuCategoryId = 5 }
            );
        }


    }
}
