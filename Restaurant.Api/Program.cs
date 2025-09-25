using FluentValidation;
using Restaurant.Application.Restaurants.Queries;
using Restaurant.Application.Restaurants.Validators;
using Restaurant.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Controllers + JSON options (DateOnly/TimeOnly ????? ?? ??? ??? ????? ?? custom converters add ?? ???? ??)
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opt =>
    {
        // FluentValidation errors ?? default ProblemDetails ??? ???? ??
        opt.SuppressInferBindingSourcesForParameters = false;
    });

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ?? Application Layer services
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<GetAllRestaurantsQuery>();
});
builder.Services.AddValidatorsFromAssemblyContaining<RestaurantCreateUpdateValidator>();




builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();
app.UseCors("AllowAngularDev");
app.UseAuthorization();

app.MapControllers();

app.Run();
