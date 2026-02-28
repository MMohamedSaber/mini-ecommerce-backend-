# Mini E-Commerce Backend

## Requirements
- .NET 10
- PostgreSQL
- Nodejs

## Project Structure
```
mini-ecommerce-backend/
├── ECommerce.API/
├── ECommerce.Core/
├── ECommerce.Infrastructure/
ecommerce-frontend/
```

## Run API

1. Update connection string in `ECommerce.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce;Username=youruser;Password=yourpassword"
}
```

2. Run migrations:
```bash
cd ECommerce.API
dotnet ef migrations add InitialCreate --project ../ECommerce.Infrastructure
dotnet ef database update --project ../ECommerce.Infrastructure
```

3. Run API:
```bash
cd ECommerce.API
dotnet run
```

API runs on: `http://localhost:5210`
Swagger: `http://localhost:5210/swagger`

## Run Frontend
```bash
cd ecommerce-frontend
npm install
npm run dev
```

Frontend runs on: `http://localhost:5173`

## Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/products | Create product |
| GET | /api/products | List products |
| POST | /api/orders | Create order |
| GET | /api/orders/{id} | Get order |

## Tech Stack
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- FluentValidation
- Repository Pattern
- Vue.js 3
- Tailwind CSS
