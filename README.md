# RentCar API

This project is a comprehensive RESTful API service developed to manage car rental operations. Designed with an **N-Tier Architecture** following corporate standards, it incorporates modern software design patterns to provide data integrity and a flexible infrastructure.

**Technologies & Tools Used**
* **Backend:** C#, ASP.NET Core Web API
* **Database:** PostgreSQL, Entity Framework Core (Code-First)
* **Architecture & Design Patterns:** N-Tier Architecture, Unit of Work, Generic Repository, Dependency Injection
* **Data Transfer:** DTO (Data Transfer Object)
* **Infrastructure:** Docker, Docker Compose
* **Tools:** DBeaver (Database Management), Swagger / OpenAPI

**Database & Infrastructure Highlights**
* **Containerized PostgreSQL:** The application uses PostgreSQL as its primary relational database. It is fully containerized via Docker, ensuring a consistent and isolated environment across all machines without requiring local database installations.
* **Code-First ORM:** Entity Framework Core is utilized with the Code-First approach, meaning the database schema and relational tables are automatically generated and managed through C# migrations.
* **Easy Management:** The database can be easily monitored and managed using database clients like DBeaver directly through the exposed Docker port.

**Key Features**
* **Unit of Work Integration:** All database changes are tracked in memory and processed with a single command (Save/Commit), preventing data inconsistencies.
* **Isolated Data Models:** Customized DTOs are used in all API requests and responses instead of database Entities, completely isolating the database schema from the outside world.
* **Custom Base Controller:** Core operations are centralized via `CustomBaseController`, while table-specific methods are overridden to keep the Swagger UI clean and clutter-free.

**How to Run (via Docker)**
1. Clone the repository: 
   `git clone https://github.com/ygtcelikk-dot/RentCar.Api.git`
2. Navigate to the project directory and start the containers:
   `docker-compose up -d --build`
3. Access the Swagger documentation via browser: 
   `http://localhost:8080/swagger`

**Developer**
Yiğit Çelik