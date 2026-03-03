# Office Booking Project

## Project Overview
This project demonstrates implementation of **Clean Architecture principles** in ASP.NET Core.
The main goal was to separate business logic from infrastructure concerns and ensure maintainability, scalability, and testability.


## Architecture
The solution is divided into the following layers:
- **Domain** – business entities and core logic
- **Application** – use cases, interfaces, DTOs
- **Infrastructure** – EF Core implementation, repositories
- **Web API** – presentation layer

Dependency rule is strictly followed:
- Domain has no dependencies
- Application depends only on Domain
- Infrastructure depends on Domain and Application
- Web depends on Application


## Technologies Used
- ASP.NET Core
- Entity Framework Core
- Microsoft SQL Server
- C#
- LINQ
- Dependency Injection
- Angular 21 (*standalone components*, *signal*)


## What Was Implemented
- DTO mapping between layers
- Separation of business model and domain model
- Asynchronous database operations
- Interface-based abstractions
- Clear dependency boundaries 


## Architectural Decisions
- DTOs are used to protect domain model from external exposure
- Infrastructure implements repository interfaces defined in Application
- Domain layer contains no framework-specific code
- Mapping is handled explicitly to preserve isolation