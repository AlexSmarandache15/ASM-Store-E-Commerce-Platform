# ASM Store 🛒 – E-Commerce Cart & Checkout

A full-stack e-commerce application implementing a vertical slice of the [Automation Exercise](https://automationexercise.com/) platform.

| Layer | Technology |
|---|---|
| Frontend | Angular 19 (Standalone Components + Signals) |
| Backend | ASP.NET Core (.NET 10) Web API |
| Database | MS SQL Server (raw ADO.NET — no ORM) |
| Auth | JWT Bearer tokens + BCrypt password hashing |
| Tests | xUnit + Moq (C#) · Vitest/Karma (Angular) |
| Containerization | Docker + Docker Compose (Nginx, .NET 10, SQL Server 2022) |

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 10.0+ |
| Node.js | 18+ |
| Angular CLI | 19+ (`npm install -g @angular/cli`) |
| Docker | Docker Engine & Docker Compose (Recommended) |
| MS SQL Server | Any edition (Developer / Express / LocalDB) |

---

## 🚀 Quick Start (Docker - Recommended)

The easiest way to run the entire stack (Database, API, Frontend) is using Docker Compose:

```bash
docker-compose up -d --build
```

This will automatically:
1. Spin up **MS SQL Server 2022**.
2. Run a temporary container to populate the database using `schema.sql`.
3. Build and run the **.NET Web API** on port `5109`.
4. Build and serve the **Angular 19 Frontend** via Nginx on port `4200`.

Open **http://localhost:4200** to see the ASM Store!

---

## 📸 Screenshots

### 1. Product Catalog & Sorting (Dark Mode)
*Showcasing the reactive product grid with custom sorting functionality.*

<img width="800" alt="Product Catalog Dark" src="https://github.com/user-attachments/assets/6664bfd5-f521-48b5-9c78-f72562e49ef9" />

### 2. Product Catalog (Light Mode)
*The seamless Light Mode experience, instantly switchable via the navigation bar.*

<img width="800" alt="Product Catalog Light" src="https://github.com/user-attachments/assets/60735df2-6126-426f-8618-fc6d4e6157b0" />

### 3. Shopping Cart & Dynamic State (Dark Mode)
*Angular Signals power real-time updates for cart totals and badge counters.*

<img width="800" alt="Shopping Cart Dark" src="https://github.com/user-attachments/assets/dad523c4-a32c-47b6-ace6-122d36f78ff6" />

### 4. Checkout & Validation (Light Mode)
*Strict form validation and independent server-side price recalculation.*

<img width="800" alt="Checkout Validation" src="https://github.com/user-attachments/assets/6d9329a2-fda2-44a3-b400-cf5c4f5e62fd" />

### 5. Secure Authentication
*Modern Register and Login views with reactive field validation.*

<img width="400" alt="Secure Authentication" src="https://github.com/user-attachments/assets/0363eb6e-f0a0-4b89-b315-e356cb06a12d" />

---

## 1. Database Setup

You can populate the database using the provided SQL script **OR** by restoring the `.bak` file.

### Option A: Restore the `.bak` file (Recommended)

1. Open SQL Server Management Studio (SSMS).
2. Right-click on **Databases** and select **Restore Database...**
3. Select **Device** and browse to the `database/ECommerceDB.bak` file.
4. Click **OK** to restore. This will create the `ECommerceDB` database with all tables and seeded products.

### Option B: Run the SQL Script

Run the provided SQL script against your MS SQL Server instance:

```bash
# Using sqlcmd (adjust server name as needed)
sqlcmd -S localhost -E -i database/schema.sql

# Or open the script in SQL Server Management Studio and execute it
```

The script:
- Creates the `ECommerceDB` database (if not exists)
- Creates all tables (`Users`, `Products`, `Orders`, `OrderItems`)
- Seeds 10 sample products from the Automation Exercise catalog

---

## 2. Backend (.NET API)

### Configure the connection string

Edit `ECommerceAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretJwtKey_ChangeMe_AtLeast32Chars!",
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient"
  }
}
```

> ⚠️ Change the JWT key before any production deployment.

### Run the API

```bash
cd ECommerceAPI
dotnet run
```

The API starts on `http://localhost:5093` (or check the console output for the exact port).

### Run Backend Unit Tests

```bash
dotnet test ECommerceAPI.Tests/
```

**13 tests** covering:
- `AuthService` — register, login, wrong password, unknown email
- `OrderService` — server-side price calculation (Theory), empty cart guard, invalid product guard, integration path verification

All 13 tests are fully passing.

---

## 3. Frontend (Angular)

### Install dependencies

```bash
cd ecommerce-frontend
npm install
```

### Start the dev server

```bash
npm start
# or
ng serve
```

Open **http://localhost:4200** in your browser.

### Run Angular Unit Tests

```bash
npm run test -- --watch=false
```

Covers components and services (25 total tests), properly mocking `ActivatedRoute` and `HttpClient`. All tests are verified and fully passing!

---

## API Endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | ❌ | Create a new account |
| `POST` | `/api/auth/login` | ❌ | Login and receive JWT |
| `GET` | `/api/products` | ❌ | List all in-stock products |
| `GET` | `/api/products/{id}` | ❌ | Get a single product |
| `POST` | `/api/orders/checkout` | ✅ JWT | Place an order (price recalculated server-side) |
| `GET` | `/api/orders/user/{userId}` | ✅ JWT | Get a user's order history |
| `GET` | `/api/orders/{id}` | ✅ JWT | Get order details with line items |

---

## Architecture Highlights

### Business Logic – Server-Side Price Calculation

> **The frontend's cart total is never trusted.**

During checkout, the backend:
1. Receives a list of `{ productId, quantity }` pairs
2. Fetches the **actual price** for each product from the database
3. Calculates the total independently
4. Stores the server-calculated total in the `Orders` table

This prevents price manipulation from the client side.

```csharp
// OrderService.cs — server-side calculation
var totalPrice = orderItems.Sum(i => i.UnitPrice * i.Quantity);
// ↑ UnitPrice is fetched from DB, not from the request body
```

### Dynamic Validation & Sorting

The UI features strict real-time form validation:
* Login and Registration buttons are completely disabled until emails are structurally valid and passwords meet length criteria.
* A native `<select>` dropdown allows users to sort products dynamically by price (Low to High / High to Low), powered by Angular Signals.

### Documentation & Maintenance

Every class across both the Angular frontend (Components, Services) and the .NET backend (Controllers, Repositories, Services, Models) is fully documented with author tags (`@author alex_smarandache`), ensuring clear code ownership.

### Dependency Injection

All services and repositories are registered in `Program.cs` using scoped lifetimes:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();
```

### Angular State Management (Signals)

The cart is managed by `CartService` using **Angular Signals** — zero external state management libraries:

```ts
private _items = signal<CartItem[]>([]);
readonly itemCount = computed(() => this._items().reduce((s, i) => s + i.quantity, 0));
readonly total     = computed(() => this._items().reduce((s, i) => s + i.product.price * i.quantity, 0));
```

The navbar cart badge updates **instantly** and reactively whenever a product is added.

---

## Project Structure

```
ECommerceCart/
├── docker-compose.yml          # Container orchestration (SQL, API, Frontend)
├── database/
│   ├── ECommerceDB.bak         # Full database backup with seeded products
│   └── schema.sql              # Fallback SQL schema + seed script
├── ECommerceAPI/               # .NET Web API
│   ├── Controllers/            # AuthController, ProductsController, OrdersController
│   ├── DTOs/                   # Request/Response records
│   ├── Models/                 # User, Product, Order, OrderItem
│   ├── Repositories/           # Raw ADO.NET data access (no ORM)
│   ├── Services/               # Business logic (AuthService, OrderService)
│   └── Program.cs              # DI container, JWT auth, CORS config
├── ECommerceAPI.Tests/         # xUnit tests with Moq
│   ├── AuthServiceTests.cs
│   └── OrderServiceTests.cs
└── ecommerce-frontend/         # Angular SPA
    └── src/app/
        ├── components/navbar/  # Reactive cart badge
        ├── models/             # TypeScript interfaces
        ├── pages/
        │   ├── product-list/   # ProductListComponent
        │   ├── cart/           # CartComponent
        │   ├── checkout/       # CheckoutComponent
        │   ├── login/          # LoginComponent
        │   ├── register-user/  # RegisterUserComponent
        │   └── order-confirmation/
        └── services/
            ├── auth.ts         # JWT session management
            ├── cart.ts         # Signal-based cart state
            ├── product.ts      # API calls
            └── order.ts        # Checkout API calls
```
