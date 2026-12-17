# Student Management API

A REST API built with ASP.NET Core and Entity Framework Core to manage students and their courses. It supports CRUD operations, search, pagination and DTO-based responses, and it is documented and tested with Swagger.

> Mini project from my .NET learning journey, built to practise API design, EF Core and HTTP fundamentals.

---

## Features

- Full CRUD for students (create, read, update, delete)
- Student–Course relationship using EF Core (each student has a `CourseId`)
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
| Framework | ASP.NET Core Web API |
| ORM | Entity Framework Core (`AppDbContext`) |
| Database | Relational database configured through EF Core and the connection string in `appsettings.json` |
| Schema management | EF Core Migrations |
| API documentation and testing | Swagger |
| Pattern | Controller + DTOs |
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
├── Controllers/    StudentsController
├── Data/           AppDbContext
├── DTOs/           StudentResponseDTO
├── Models/         Student, Course
├── Migrations/     EF Core migrations
├── Program.cs      App setup and configuration
└── appsettings.json
```

---

## Getting Started

### Prerequisites

- .NET SDK (the version the project targets)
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

Open the address shown in the terminal and add `/swagger`, for example `https://localhost:xxxx/swagger`. From there you can try every endpoint directly in the browser.

screenshot:-
<img width="1526" height="784" alt="image" src="https://github.com/user-attachments/assets/ac5d9b8d-a9e2-4a90-a31e-e96972080517" />


---

## What I Learned

- Building a Web API with controllers, models and EF Core
- Managing the database schema with EF Core migrations
- Modelling a one-to-many relationship (course to students)
- Using DTOs to control what an API returns
- Searching, filtering and paginating data with LINQ
- Documenting and testing an API with Swagger
- Returning correct HTTP status codes

---

## Known Limitations and Next Steps

- Passwords are stored as plain text, and the endpoints that return the full student record also return the password. Next: hash passwords and return DTOs from every endpoint.
- Add input validation (data annotations) and consistent error responses.
- Convert the endpoints to `async` / `await`.
- Add JWT authentication and unit tests.
- Use this structure for the ASP.NET Core backend of my Nova bookstore project.

---

## Author

**Fathimathul Mufeeda**
Aspiring .NET Full-Stack Developer, Kannur, Kerala

- LinkedIn: https://www.linkedin.com/in/fathimathul-mufeeda-a929b4363
- GitHub: https://github.com/Fathimathulmufeeda
