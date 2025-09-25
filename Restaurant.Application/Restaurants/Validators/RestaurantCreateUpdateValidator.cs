using FluentValidation;
using Restaurant.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Application.Restaurants.Validators
{
    public class RestaurantCreateUpdateValidator : AbstractValidator<RestaurantCreateUpdateDto>
    {
        public RestaurantCreateUpdateValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
            RuleFor(x => x.Description).MaximumLength(400).When(x => x.Description != null);
            RuleFor(x => x.Address).MaximumLength(200).When(x => x.Address != null);
            RuleFor(x => x.City).MaximumLength(80).When(x => x.City != null);
            RuleFor(x => x.OpeningHours).MaximumLength(120).When(x => x.OpeningHours != null);
            RuleFor(x => x.Rating).InclusiveBetween(0, 5);
        }
    }
}
