# Student Management API

A REST API built with ASP.NET Core (.NET 10) and Entity Framework Core to manage students and their courses. It supports CRUD operations, search, pagination and DTO-based responses, uses a service layer with dependency injection, and is documented and tested with Swagger.

> A practice mini project from my .NET learning journey, built to practise API design, layered structure, EF Core and HTTP fundamentals.

---

## Features

- Full CRUD for students (create, read, update, delete)
- Student–Course relationship using EF Core (each student has a `CourseId`)
- Service layer: controllers stay thin, and the logic lives in `StudentService`, registered through the `IStudentService` interface with dependency injection
- DTO endpoints that return a clean response shape instead of the full entity
- Search students by name
- Search students by course name
- Pagination with `pageNumber` and `pageSize`
- Database schema managed with EF Core migrations
- Interactive API documentation and testing with Swagger
- Clear HTTP responses: `200 OK` and `404 Not Found` with messages

---

## Tech Stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | ASP.NET Core Web API (.NET 10) |
| ORM | Entity Framework Core (`AppDbContext`) |
| Database | Relational database configured through the connection string in `appsettings.json` |
| Schema management | EF Core Migrations |
| API documentation and testing | Swagger |
| Pattern | Controller + Service layer + DTOs |
| Tools | Visual Studio, Git, GitHub |

---

## API Endpoints

Base route: `/api/students`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/students` | Add a new student |
| GET | `/api/students` | Get all students |
| GET | `/api/students/{id}` | Get a student by ID |
| GET | `/api/students/dto` | Get all students as DTOs |
| GET | `/api/students/dto/{id}` | Get one student as a DTO |
| PUT | `/api/students/{id}` | Update a student |
| DELETE | `/api/students/{id}` | Delete a student |
| GET | `/api/students/search?name=` | Search students by name |
| GET | `/api/students/search-by-course?courseName=` | Search students by course name |
| GET | `/api/students/pagination?pageNumber=1&pageSize=2` | Get a page of students |

### Example request body (POST / PUT)

```json
{
  "name": "Aisha",
  "age": 21,
  "dob": "2004-05-10",
  "email": "aisha@example.com",
  "phone": "9876543210",
  "password": "string",
  "courseId": 1
}
```

### Example DTO response (`GET /api/students/dto/1`)

```json
{
  "id": 1,
  "name": "Aisha",
  "age": 21,
  "dob": "2004-05-10",
  "email": "aisha@example.com",
  "phone": "9876543210",
  "courseId": 1
}
```

---

## Project Structure

```
StudentManagementAPI/
├── Controllers/    StudentsController (thin: receives requests, calls the service)
├── Services/       IStudentService, StudentService (logic and EF Core queries)
├── Data/           AppDbContext
├── DTOs/           StudentResponseDTO
├── Models/         Student, Course
├── Migrations/     EF Core migrations
├── Program.cs      App setup and dependency injection
└── appsettings.json
```

---

## Getting Started

### Prerequisites

- .NET 10 SDK
- A database server that matches the connection string in `appsettings.json`
- EF Core tools: `dotnet tool install --global dotnet-ef`

### Run locally

```bash
# 1. Clone the repository
git clone https://github.com/Fathimathulmufeeda/Mini-Project-Student-Management-API.git
cd Mini-Project-Student-Management-API/StudentManagementAPI

# 2. Set your database connection string in appsettings.json

# 3. Create the database from the migrations
dotnet ef database update

# 4. Run the API
dotnet run
```

### Test with Swagger

Open the address shown in the terminal and add `/swagger`, for example `https://localhost:7168/swagger`. From there you can try every endpoint directly in the browser.

<img width="1526" height="784" alt="image" src="https://github.com/user-attachments/assets/ac5d9b8d-a9e2-4a90-a31e-e96972080517" />

---

## What I Learned

- Building a Web API with controllers, models and EF Core
- Separating concerns: moving the logic from the controller into a service layer
- Using dependency injection with an interface (`IStudentService`)
- Managing the database schema with EF Core migrations
- Modelling a one-to-many relationship (course to students)
- Using DTOs to control what an API returns
- Searching, filtering and paginating data with LINQ
- Documenting and testing an API with Swagger
- Returning correct HTTP status codes

---

## Known Limitations

This is a practice project, so some things are intentionally left out:

- Passwords are stored as plain text, and the endpoints that return the full student record also return the password. Only the DTO endpoints leave it out.
- There is no input validation or authentication.
- The endpoints are synchronous (not `async` / `await`).
- Pagination does not yet enforce a sort order or limits on page size.

I plan to apply password hashing, input DTOs, validation, `async` / `await` and JWT authentication in my next projects.

---

## Next

My next task is a final capstone project: a Library Management System that combines ADO.NET and Entity Framework Core.

---

## Author

**Fathimathul Mufeeda**
Aspiring .NET Full-Stack Developer, Kannur, Kerala

- LinkedIn: https://www.linkedin.com/in/fathimathul-mufeeda-a929b4363
- GitHub: https://github.com/Fathimathulmufeeda


---

