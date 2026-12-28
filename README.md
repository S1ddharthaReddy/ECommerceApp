# ECommerceApp — E-Commerce Backend API

A RESTful e-commerce backend built with **ASP.NET Core Web API, Entity Framework Core, and Microsoft SQL Server**. It provides the core services required to operate an online store, including customer management, product catalogues, shopping carts, order processing, payments, cancellations, refunds, and product feedback.

The application uses JWT-based authentication and role-based authorization to separate customer and administrative operations. It also includes background services for handling pending payments and refund processing.

**Backend:** ASP.NET Core Web API  
**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core  
**Authentication:** JWT Bearer Authentication  
**Deployment:** MonsterASP.NET

---

<img width="1813" height="1055" alt="image" src="https://github.com/user-attachments/assets/0ecbc3b6-9f23-4a8c-ab94-d1917a17c388" />

## Features

### Authentication & Authorization
- Customer registration and login.
- Password hashing using BCrypt.
- JWT access token generation and validation.
- Role-based authorization for Admin and Customer.
- Protected API endpoints using authorization attributes.

### Customer Management
- Register and authenticate customers.
- Retrieve customer information.
- Update customer details.
- Change passwords.
- Delete customer accounts.

### Product & Category Management
- Create, update, and delete product categories.
- Manage product information.
- Retrieve products by ID or category.
- Retrieve the complete product catalogue.
- Update product availability/status.
- Separate administrative write operations from public catalogue access.

### Shopping Cart
- Add products to a shopping cart.
- Retrieve customer cart details.
- Update cart item quantities.
- Remove individual cart items.
- Clear the shopping cart.

### Order Management
- Create customer orders.
- Retrieve individual orders.
- Retrieve orders associated with a customer.
- Retrieve all orders for administrative operations.
- Update order status.

### Payment Management
- Process payments.
- Support Cash on Delivery (COD) payment completion.
- Retrieve payment details by payment ID or order ID.
- Update payment status.

### Cancellation & Refund Management
- Submit order cancellation requests.
- Retrieve cancellation details.
- Manage cancellation status.
- Identify eligible refunds.
- Process refunds and update refund status.

### Product Feedback
- Submit product feedback.
- Retrieve feedback for individual products.
- Update and delete feedback.
- Retrieve feedback records for administrative management.

### Background Processing
- Background service for pending payment processing.
- Background service for refund processing.

---

## Tech Stack

| Component | Technology |
|---|---|
| Backend | C# / ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT Bearer |
| Password Hashing | BCrypt |
| API Format | REST / JSON |
| Dependency Injection | Built-in ASP.NET Core DI |
| API Documentation | OpenAPI |
| Deployment | MonsterASP.NET |

---

## Architecture

The application follows a service-oriented structure within ASP.NET Core.

```text
ECommerceApp/
│
├── Configurations/
│   └── JwtSettings.cs
│
├── Controllers/
│   ├── CustomersController.cs
│   ├── AddressesController.cs
│   ├── CategoriesController.cs
│   ├── ProductsController.cs
│   ├── CartsController.cs
│   ├── OrdersController.cs
│   ├── PaymentsController.cs
│   ├── CancellationsController.cs
│   ├── RefundsController.cs
│   └── FeedbackController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── DTOs/
│
├── Models/
│
├── Services/
│   ├── Interfaces/
│   ├── CustomerService.cs
│   ├── AddressService.cs
│   ├── CategoryService.cs
│   ├── ProductService.cs
│   ├── ShoppingCartService.cs
│   ├── OrderService.cs
│   ├── PaymentService.cs
│   ├── EmailService.cs
│   ├── CancellationService.cs
│   ├── RefundService.cs
│   ├── FeedbackService.cs
│   ├── RefundProcessingBackgroundService.cs
│   └── PendingPaymentService.cs
│
├── Program.cs
└── appsettings.json
```

*The structure above illustrates the main application components. Individual folders may contain additional files and subfolders.*

### Request Flow

```text
       HTTP Request
             |
             v
         Controller
             |
             v
          Service
             |
             v
       ApplicationDbContext
             |
             v
       Entity Framework Core
             |
             v
      Microsoft SQL Server
```

Controllers handle HTTP requests and responses, while services encapsulate application operations and interact with the database through Entity Framework Core.

---

## Authentication & Authorization

The API uses JWT Bearer Authentication.

After successful login, the server generates an access token containing the relevant identity and role claims. Clients include this token in the Authorization header when accessing protected endpoints.

```http
Authorization: Bearer <access_token>
```

### Roles

| Role | Access |
|---|---|
| Admin | Administrative operations such as product/category management, order management, payment status management, refunds, and feedback administration. |
| Customer | Customer operations such as cart management, order creation, payment processing, and cancellation requests. |

Public catalogue and other permitted read operations are accessible according to their endpoint authorization configuration.

---

## Getting Started

### Prerequisites

- .NET SDK compatible with the project target framework.
- Microsoft SQL Server.
- Visual Studio or Visual Studio Code.
- Git.

### 1. Clone the Repository

```bash
git clone <repository-url>
cd ECommerceApp
```

### 2. Configure Application Settings

Configure the following settings using User Secrets or environment variables.

**Database configuration:**

```json
{
  "ConnectionStrings": {
    "EFCoreDBConnection": "<YOUR_SQL_SERVER_CONNECTION_STRING>"
  }
}
```

**JWT configuration:**

```json
{
  "Jwt": {
    "Key": "<YOUR_JWT_SECRET>",
    "Issuer": "<YOUR_ISSUER>",
    "Audience": "<YOUR_AUDIENCE>"
  }
}
```

Do not commit production credentials, JWT signing keys, or database passwords to source control.

### 3. Configure User Secrets

For local development, use:

```bash
dotnet user-secrets init
```

Set the database connection string:

```bash
dotnet user-secrets set "ConnectionStrings:EFCoreDBConnection" "<YOUR_CONNECTION_STRING>"
```

Set JWT configuration:

```bash
dotnet user-secrets set "Jwt:Key" "<YOUR_JWT_SECRET>"
dotnet user-secrets set "Jwt:Issuer" "<YOUR_ISSUER>"
dotnet user-secrets set "Jwt:Audience" "<YOUR_AUDIENCE>"
```

### 4. Apply Database Migrations

If migrations already exist:

```bash
dotnet ef database update
```

If EF Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Run the Application

```bash
dotnet restore
dotnet build
dotnet run
```

The API will start using the configured local development URLs.

---

## API Modules

The following table summarizes the main API resources.

| Module | Operations |
|---|---|
| Customers | Registration, login, profile management |
| Addresses | Address creation, retrieval, update, deletion |
| Categories | Category management and retrieval |
| Products | Product management, filtering, retrieval |
| Carts | Add, retrieve, update, remove, clear |
| Orders | Order creation, retrieval, status management |
| Payments | Payment processing and status management |
| Cancellations | Cancellation requests and status management |
| Refunds | Refund eligibility and processing |
| Feedback | Submit, retrieve, update, delete |

For endpoint paths, request payloads, and response structures, refer to the individual controllers and DTOs.

---

## Deployment

The backend is deployed on MonsterASP.NET with Microsoft SQL Server as its database.

Production configuration is supplied through hosting environment variables rather than hardcoded application settings.

The deployed API communicates with the frontend over HTTPS. CORS is configured to permit requests from the authorized frontend origin.

---

## Engineering Considerations

Some of the implementation decisions in this project include:

- **DTO-based API contracts:** Separate request and response models from database entities.
- **Service-based organization:** Keep business operations separate from controller responsibilities.
- **Dependency injection:** Register and resolve application services through the ASP.NET Core DI container.
- **JWT authentication:** Stateless authentication for protected API operations.
- **Role-based authorization:** Restrict administrative and customer operations according to their permissions.
- **Entity Framework Core:** Manage database interactions and entity relationships.
- **Password security:** Hash customer passwords rather than storing plaintext credentials.
- **Background services:** Handle scheduled or recurring payment and refund processing tasks.

---

## Future Improvements

- Automated integration and unit testing.
- Structured logging and centralized exception handling.
- Redis caching for frequently accessed catalogue data.
- Rate limiting and API versioning.
- Docker-based deployment.
- Improved observability and performance monitoring.

---

## License

This project is available for educational and portfolio purposes. Add an appropriate license before redistributing or reusing the source code.
