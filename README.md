# 🛒 E-Commerce API

A production-ready RESTful API built with **.NET 8** following **Clean Architecture** principles — featuring authentication, payments, caching, and more.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)
![EF Core](https://img.shields.io/badge/EF_Core-8.x-512BD4)
![Redis](https://img.shields.io/badge/Redis-Caching-DC382D?logo=redis)
![Stripe](https://img.shields.io/badge/Stripe-Payments-635BFF?logo=stripe)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?logo=jsonwebtokens)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 🏗️ Architecture

This project follows **Clean Architecture** with a strict separation of concerns across 7 layers:

```
E-Commerce/
├── E-Commerce.Domain              # Entities, Interfaces, Value Objects
├── E-Commerce.Shared              # DTOs, Result Pattern, Common Helpers
├── E-Commerce.Persistence         # EF Core, Repositories, Migrations
├── E-Commerce.Services            # Business Logic Implementations
├── E-Commerce.ServicesAbstraction # Service Interfaces (IServiceManager)
├── E-Commerce.Presentation        # Controllers (separate class library)
└── E-Commerce.Web                 # Entry Point, DI, Middleware, Config
```

---

## ✨ Features

- 🔐 **Authentication & Authorization** — JWT Bearer tokens with Identity
- 🛍️ **Product Catalog** — Filtering, sorting & pagination via Specification pattern
- 🧺 **Basket** — Redis-backed persistent shopping cart
- 📦 **Orders** — Full order lifecycle with address and item tracking
- 💳 **Payments** — Stripe integration with PaymentIntent flow
- ⚡ **Caching** — Redis cache attributes for fast responses
- 🧱 **Result Pattern** — Unified `Result<T>` / `Error` across all layers
- 🏭 **ServiceManager** — Lazy-initialized services for optimal performance
- 🌱 **Data Seeding** — Products, roles, and identity seeded on startup

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Databases | SQL Server (Store DB + Identity DB) |
| Caching | Redis |
| Payments | Stripe |
| Auth | ASP.NET Core Identity + JWT |
| Mapping | Mapperly |
| Docs | Swagger / OpenAPI |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Redis](https://redis.io/download)
- [Stripe Account](https://stripe.com) (Test mode)

### Setup

**1. Clone the repository**
```bash
git clone https://github.com/AbdullahM0hammed/E-Commerce.Web.git
cd E-Commerce.Web
```

**2. Configure secrets**

Copy `appsettings.json` and fill in your values:
```json
{
  "ConnectionStrings": {
    "StoreConnection": "Server=.;Database=ECommerceDb;Trusted_Connection=True;",
    "IdentityConnection": "Server=.;Database=ECommerceIdentityDb;Trusted_Connection=True;"
  },
  "JwtSettings": {
    "Key": "YOUR_JWT_SECRET_KEY",
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient",
    "DurationInDays": 7
  },
  "StripeSettings": {
    "SecretKey": "sk_test_YOUR_STRIPE_SECRET_KEY",
    "PublishableKey": "pk_test_YOUR_STRIPE_PUBLISHABLE_KEY"
  },
  "Redis": "localhost:6379"
}
```

> 💡 Tip: Use [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) to avoid committing sensitive values.

**3. Apply migrations**
```bash
dotnet ef database update --project E-Commerce.Persistence --startup-project E-Commerce.Web
```

**4. Run the API**
```bash
dotnet run --project E-Commerce.Web
```

Visit: `https://localhost:5001/swagger`

---

## 📁 Key Design Patterns

| Pattern | Usage |
|---|---|
| Repository + Unit of Work | Data access abstraction |
| Specification Pattern | Dynamic querying & pagination |
| Result Pattern | Error handling without exceptions |
| ServiceManager + Lazy | Single entry point for all services |

---

## 👤 Author

**Abdullah Mohammed**
[GitHub](https://github.com/AbdullahM0hammed)

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
