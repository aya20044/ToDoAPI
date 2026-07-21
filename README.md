#  ToDoAPI 

##  Overview 

ToDoAPI is a simple RESTful Web API built with ASP .NET Core 8 that allows users to manage tasks through CRUD operations. This project was developed as my first
backend project to learn the fundamentals of ASP.NET Core, Entity Framework Core, SQL Server, Dependency Injection, DTOs, and AutoMapper.

##  Technologies

- ASP .NET Core 8
- Entity Framework Core
- SQL Server
- AutoMapper
- Swagger
- C#

## Features 

- Create a new task
- Retrieve all tasks
- Retrieve a task by ID
- Update an existing task
- Delete a task

##  API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/tasks | Get all tasks |
| GET | /api/tasks/{id} | Get a task by ID |
| POST | /api/tasks | Create a new task |
| PUT | /api/tasks/{id} | Update an existing task |
| DELETE | /api/tasks/{id} | Delete a task |

##  What I Learned

Through this project, I learned:

- Building RESTful APIs with ASP.NET Core 8
- Designing CRUD operations
- Working with Entity Framework Core
- Connecting SQL Server using DbContext
- Creating and applying database migrations
- Using Dependency Injection (DI)
- Separating Models from DTOs
- Mapping objects with AutoMapper
- Writing asynchronous APIs using async/await
- Querying data with LINQ
- Testing APIs using Swagger
- Managing source code with Git and GitHub
