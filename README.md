# RestaurantApp

A full-stack restaurant management app: an **ASP.NET Core Web API** built with **Clean Architecture** and **CQRS (MediatR)**, backed by **PostgreSQL**, with an **Angular 20 (SSR)** front end.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![Angular 20](https://img.shields.io/badge/Angular-20-DD0031) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-EF%20Core-336791) ![License: MIT](https://img.shields.io/badge/license-MIT-green)

## Features

- Create, read, update and delete restaurants (name, address, city, phone, opening hours, rating, active flag)
- Menu categories and menu items in the domain model
- Request validation with FluentValidation
- Swagger UI for trying the API
- Angular single-page app with server-side rendering

## Architecture

```
Restaurant.Domain          Entities (Restaurant, MenuCategory, MenuItem), no dependencies
Restaurant.Application     CQRS commands/queries + handlers (MediatR), DTOs, validators
Restaurant.Infrastructure  EF Core DbContext, PostgreSQL (Npgsql), migrations
Restaurant.Api             ASP.NET Core controllers, Swagger, CORS
Restaurant.App/restaurant-spa   Angular 20 front end (SSR)
```

Each layer only depends on the layers above it in this list, so business logic stays independent of the database and the web framework.

## API

| Method | Route | What it does |
|---|---|---|
| GET | `/api/restaurants` | List restaurants |
| GET | `/api/restaurants/{id}` | Get one restaurant |
| POST | `/api/restaurants` | Create a restaurant |
| PUT | `/api/restaurants/{id}` | Update a restaurant |
| DELETE | `/api/restaurants/{id}` | Delete a restaurant |

## Run it locally

**You need:** .NET 8 SDK, Node.js 20+, PostgreSQL.

1. Set your database password (it is not stored in the repo):

   ```bash
   cd Restaurant.Api
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=restaurantdb;Username=postgres;Password=YOUR_PASSWORD"
   ```

2. Create the database and start the API:

   ```bash
   dotnet tool install --global dotnet-ef   # once
   dotnet ef database update --project ../Restaurant.Infrastructure --startup-project .
   dotnet run
   ```

   Swagger opens at `https://localhost:<port>/swagger`.

3. Start the Angular app:

   ```bash
   cd Restaurant.App/restaurant-spa
   npm install
   npm start
   ```

   Open http://localhost:4200.

## Tech stack

C# · ASP.NET Core 8 · MediatR · FluentValidation · Entity Framework Core · PostgreSQL · Angular 20 · Angular SSR · Swagger

## License

[MIT](LICENSE)
