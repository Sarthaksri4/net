# 💊 Pharmacy Ordering System - Backend API

A complete .NET 10 backend API for a pharmacy e-commerce platform with JWT authentication, medicine management, and order processing.

## 🚀 Features

✅ **Authentication & Authorization**
- User registration with password hashing (BCrypt)
- JWT token-based authentication
- Protected order endpoints

✅ **Medicine Management**
- CRUD operations for medicines
- Category-based organization
- Batch number & expiry date tracking
- Stock management with automatic reduction
- Prescription requirement validation

✅ **Order Processing**
- Place orders with multiple items
- Automatic stock deduction
- Prescription upload support
- Order history tracking
- User-specific order access

✅ **Database**
- SQLite database (easily switchable to SQL Server)
- Entity Framework Core with migrations
- Normalized schema with proper relationships

## 📋 Tech Stack

- **.NET 10** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core 9.0** - ORM
- **SQLite** - Database
- **JWT Bearer Authentication** - Security
- **BCrypt.Net** - Password hashing
- **Swagger/OpenAPI** - API documentation

## 🗂️ Project Structure

```
backendPhram/
├── Controllers/          # API endpoints
│   ├── AuthController.cs
│   ├── CategoryController.cs
│   ├── MedicineController.cs
│   └── OrderController.cs
├── Models/               # Database entities
│   ├── User.cs
│   ├── Category.cs
│   ├── Medicine.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── Prescription.cs
├── DTOs/                 # Data transfer objects
│   ├── AuthDtos.cs
│   ├── MedicineDtos.cs
│   └── OrderDtos.cs
├── Data/                 # Database context
│   └── AppDbContext.cs
├── Services/             # Business logic
│   └── JwtService.cs
├── Migrations/           # EF Core migrations
└── Program.cs           # Application entry point
```

## 🛠️ Setup Instructions

### Prerequisites
- .NET 10 SDK
- Visual Studio 2022 or VS Code
- Git

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/Sarthaksri4/net.git
cd net
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Apply database migrations**
```bash
dotnet ef database update
```

4. **Run the application**
```bash
dotnet run
```

5. **Open Swagger UI**
```
https://localhost:7XXX/swagger
```

## 📡 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user (returns JWT token)

### Categories
- `GET /api/category` - Get all categories
- `POST /api/category` - Create category

### Medicines
- `GET /api/medicine` - Get all medicines (with filters)
- `GET /api/medicine/{id}` - Get medicine by ID
- `POST /api/medicine` - Create medicine
- `PUT /api/medicine/{id}` - Update medicine
- `DELETE /api/medicine/{id}` - Delete medicine

### Orders (Protected - Requires JWT)
- `POST /api/order` - Place order
- `GET /api/order/my` - Get user's orders
- `GET /api/order/{id}` - Get specific order

## 🔐 Authentication Flow

1. **Register/Login** → Receive JWT token
2. **Copy token** from response
3. **In Swagger**: Click "Authorize" button
4. **Paste**: `Bearer YOUR_TOKEN_HERE`
5. **Access** protected endpoints

## 📊 Database Schema

### Tables
- **Users** - User accounts
- **Categories** - Medicine categories
- **Medicines** - Product catalog
- **Orders** - Order headers
- **OrderItems** - Order line items
- **Prescriptions** - Uploaded prescriptions

### Key Relationships
- User → Orders (One-to-Many)
- Category → Medicines (One-to-Many)
- Order → OrderItems (One-to-Many)
- Medicine → OrderItems (One-to-Many)
- Order → Prescription (One-to-One)

## 🧪 Testing Guide

### 1. Create Categories
```json
POST /api/category
{
  "name": "Painkiller",
  "description": "Pain relief medicines"
}
```

### 2. Register User
```json
POST /api/auth/register
{
  "fullName": "John Doe",
  "email": "john@test.com",
  "password": "Test@123",
  "phoneNumber": "1234567890",
  "address": "Test Address"
}
```

### 3. Add Medicine
```json
POST /api/medicine
{
  "name": "Paracetamol 500mg",
  "categoryId": 1,
  "price": 50.00,
  "stockQuantity": 100,
  "batchNumber": "BATCH2024A",
  "expiryDate": "2026-12-31",
  "requiresPrescription": false
}
```

### 4. Place Order (After Authorization)
```json
POST /api/order
{
  "items": [
    {
      "medicineId": 1,
      "quantity": 2
    }
  ],
  "deliveryAddress": "Delivery Address"
}
```

## 🔒 Security Features

- ✅ Password hashing with BCrypt
- ✅ JWT token authentication
- ✅ Protected endpoints with [Authorize]
- ✅ User can only access their own orders
- ✅ CORS enabled for frontend integration

## 📝 Configuration

Update `appsettings.json` for:
- Database connection string
- JWT secret key, issuer, audience
- Token expiry time

## 🚀 Deployment

### Switch to SQL Server (Production)
1. Update `appsettings.json` connection string
2. Change in `Program.cs`:
```csharp
options.UseSqlServer(connectionString)
```
3. Run migrations again

## 📄 License

MIT License

## 👨‍💻 Author

**Sarthak** - [GitHub](https://github.com/Sarthaksri4)

## 🤝 Contributing

Pull requests are welcome! For major changes, please open an issue first.

---

⭐ **Star this repo if you found it helpful!**
