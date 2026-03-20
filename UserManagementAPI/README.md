# User Management API

A RESTful **ASP.NET Core 8 Web API** for managing users — built as part of the *User Management API with ASP.NET Core and Microsoft Copilot* course project.

---

## 🚀 Features

| Feature | Details |
|---|---|
| **CRUD Endpoints** | GET, POST, PUT, DELETE for `/api/users` |
| **Validation** | Data Annotations — required fields, min-length, email format, duplicate email check |
| **Error Handling** | try-catch in every action, 404 for missing users, consistent JSON responses |
| **Middleware** | Request/Response Logging + Global Exception Handler |
| **Storage** | In-memory list (no database needed) with 3 seed users |
| **API Docs** | Swagger UI at `/` (root) |

---

## 📁 Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs       # CRUD endpoints
├── Middleware/
│   ├── RequestLoggingMiddleware.cs   # Logs every request + response
│   └── GlobalExceptionMiddleware.cs  # Catches unhandled exceptions
├── Models/
│   ├── User.cs                  # User entity + UserDto
│   └── ApiResponse.cs           # Generic response wrapper
├── Services/
│   ├── IUserService.cs          # Service interface
│   └── UserService.cs           # In-memory implementation
├── Program.cs                   # App entry point + DI + middleware
└── appsettings.json
```

---

## 🔧 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API
```bash
git clone https://github.com/snowwy692/UserManagementAPI.git
cd UserManagementAPI
dotnet run
```

Swagger UI opens at: **`https://localhost:5001`** (or `http://localhost:5000`)

---

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/users` | Get all users |
| `GET` | `/api/users/{id}` | Get user by ID |
| `POST` | `/api/users` | Create a new user |
| `PUT` | `/api/users/{id}` | Update an existing user |
| `DELETE` | `/api/users/{id}` | Delete a user |

### Example Request — Create User
```http
POST /api/users
Content-Type: application/json

{
  "name": "Harsh Shah",
  "email": "harsh@example.com",
  "role": "Admin"
}
```

### Example Response
```json
{
  "success": true,
  "message": "User created successfully.",
  "data": {
    "id": 4,
    "name": "Harsh Shah",
    "email": "harsh@example.com",
    "role": "Admin",
    "createdAt": "2025-01-01T10:00:00Z"
  }
}
```

---

## ✅ Validation Rules

- **Name** — required, minimum 2 characters
- **Email** — required, must be valid email format, must be unique
- **Role** — required (e.g., `Admin`, `User`, `Manager`)

---

## 🛡️ Middleware

### RequestLoggingMiddleware
Logs every HTTP request and response to the console:
```
[REQUEST]  GET /api/users — started at 10:45:12
[RESPONSE] GET /api/users → 200 (3ms)
```

### GlobalExceptionMiddleware
Catches any unhandled exception and returns a clean JSON error:
```json
{
  "success": false,
  "message": "An unexpected error occurred. Please try again later.",
  "data": null
}
```

---

## 🛠️ Tech Stack

- ASP.NET Core 8 Web API
- C# 12
- In-memory data store
- Swagger / Swashbuckle
- Microsoft Copilot (assisted development)
