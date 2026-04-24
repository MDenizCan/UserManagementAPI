# User Management System API
This is my first project that i developed during my internship 

This project is a Web API application developed using .NET 10, covering basic user management operations (CRUD) and authentication processes (Registration, Login).

## 🚀 Technologies Used

The following technologies were chosen to create a modern and high-performance structure:

- **Backend Framework:** [.NET 10](https://dotnet.microsoft.com/) - High performance and security with the latest .NET version.
- **Web API:** [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/) - RESTful service architecture.
- **Database (DBMS):** [SQLite](https://www.sqlite.org/) - Lightweight, file-based, and easy-to-manage relational database.
- **ORM (Object-Relational Mapping):** [Entity Framework Core 10](https://learn.microsoft.com/en-us/ef/core/) - Modern ORM layer for database operations.
- **Security:** [BCrypt.Net-Next](https://github.com/BcryptNet/bcrypt.net) - Secure hashing and storage of passwords.
- **JSON Serialization:** [Newtonsoft.Json](https://www.newtonsoft.com/json) - Flexible JSON processing.

## 🛠️ Project Features

- **User Registration System:** Passwords are securely stored by hashing with BCrypt.
- **Authentication:** Secure login with email and password verification.
- **Full CRUD Support:** User creation, listing, updating, and deletion operations.
- **Database Migrations:** Database schema can be easily managed with EF Core Migrations.
- **DTO (Data Transfer Object) Usage:** Models optimized for data transfer and security.

## 📌 API Endpoints

### User Operations (`/api/users`)

| Operation | Method | Endpoint | Description |
|---|---|---|---|
| Register | `POST` | `/api/users/register` | Creates a new user (Password is hashed). |
| Login | `POST` | `/api/users/login` | Verifies existing user credentials. |
| Get All | `GET` | `/api/users` | Lists all users in the system. |
| Get by ID | `GET` | `/api/users/{id}` | Retrieves the user with the specified ID. |
| Update | `PUT` | `/api/users/{id}` | Updates user information. |
| Delete | `DELETE` | `/api/users/{id}` | Completely removes the user from the system. |

## ⚙️ Installation and Setup

1.  **Install Dependencies:**
    ```bash
    dotnet restore
    ```

2.  **Update Database:**
    Create the database file using EF Core Migrations:
    ```bash
    dotnet ef database update
    ```

3.  **Run the Project:**
    ```bash
    dotnet run
    ```
    The API will run by default at `http://localhost:5033` (or `https://localhost:7198`).

## 🗄️ Database Structure

The project uses SQLite (`datasoftsunum.db`). The Users table includes:
- `Id` (Primary Key)
- `UserName`
- `UserSurname`
- `UserMail` (Unique)
- `UserNickname`
- `UserAge`
- `PasswordHash` (Hashed password)

---
*This project is designed as a training or presentation material.*
