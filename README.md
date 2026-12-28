# 🌍 LudeLingo API

<p>
  <img src="https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/EF_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white" alt="Docker" />
  <img src="https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" alt="Swagger" />
</p>
<p>
  <a href="https://github.com/MikolajMal/LudeLingo-Api/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/MikolajMal/LudeLingo-Api/ci.yml?branch=main&label=build" alt="CI status" /></a>
</p>

## 📖 About

LudeLingo is a language-learning application. This repository contains its **backend**: an ASP.NET Core Web API that generates vocabulary quizzes from an English–Polish dictionary stored in SQL Server.

The whole backend (API + database) starts with a single command thanks to Docker Compose.

## ✨ Features

- 🧠 **Quiz generation**: configurable number of questions and answer options per question
- 🗃️ **Code First database**: EF Core migrations are applied automatically on startup
- 🌱 **Automatic seeding**: sample dictionary data is inserted when the table is empty
- 🐳 **Fully containerized**: API and SQL Server run in Docker with a health check and a persistent volume
- 📚 **Interactive API docs**: Swagger UI available in the Development environment

## 💻 Tech Stack

- **ASP.NET Core Web API**: REST API with controllers and dependency injection
- **C#**: primary programming language
- **Entity Framework Core**: ORM with Code First migrations
- **SQL Server 2022**: relational database running in a Docker container
- **Docker & Docker Compose**: reproducible local environment
- **Swagger / OpenAPI**: interactive API documentation

## 🚀 Getting Started

> To run the whole application (frontend, API and database) with one command, use the [LudeLingo](https://github.com/MikolajMal/LudeLingo) repository. The instructions below start only the API and the database.

### Prerequisites

- [Git](https://git-scm.com/)
- [Docker](https://www.docker.com/products/docker-desktop/) with Docker Compose

### Run with Docker

1. **Clone the repository**

   ```bash
   git clone https://github.com/MikolajMal/LudeLingo-Api.git
   cd LudeLingo-Api
   ```

2. **Create your `.env` file**

   macOS / Linux:
   ```bash
   cp .env.example .env
   ```
   Windows (PowerShell):
   ```powershell
   Copy-Item .env.example .env
   ```

   Open `.env` and set your own password. SQL Server requires a complex password (at least 8 characters, with upper and lower case letters, digits and a special character). The `.env` file is ignored by Git, so your password is never committed.

3. **Start the application**

   ```bash
   docker compose up --build
   ```

4. **Open Swagger UI**: <http://localhost:5175/swagger>

On startup, the SQL Server container is checked by a health check, the API starts only when the database is healthy, applies the EF Core migrations and seeds sample data if the dictionary is empty.

To stop the application:

```bash
docker compose down        # stop containers, keep the database data
docker compose down -v     # stop containers and delete the database volume
```

| Service    | Address                  |
|------------|--------------------------|
| API        | http://localhost:5175    |
| SQL Server | 127.0.0.1:1433 (local only) |

### Run without Docker (Windows)

Open `LudeLingo.sln` in Visual Studio and run the `http` profile. The default connection string in `appsettings.json` uses SQL Server LocalDB, which is available on Windows only. The database is created and seeded automatically on the first run.

## 📡 API Reference

### Get a quiz

```http
GET /api/quiz?amountOfQuestions=2&amountOfAnswersPerQuestion=3
```

| Parameter                    | Type    | Description                           |
|------------------------------|---------|---------------------------------------|
| `amountOfQuestions`          | integer | Number of questions in the quiz       |
| `amountOfAnswersPerQuestion` | integer | Number of answer options per question |

```bash
curl "http://localhost:5175/api/quiz?amountOfQuestions=2&amountOfAnswersPerQuestion=3"
```

**Example response**

```json
{
  "quizLanguageCode": "EN",
  "quizItems": [
    {
      "word": "Immediately",
      "answer": "Natychmiast",
      "allAnswers": ["Doceniać", "Wydawać się", "Natychmiast"]
    },
    {
      "word": "Avoid",
      "answer": "Unikać",
      "allAnswers": ["Unikać", "Pewny siebie", "Przypomnieć (komuś)"]
    }
  ]
}
```

| Field              | Description                                          |
|--------------------|------------------------------------------------------|
| `quizLanguageCode` | Language of the quiz words (`EN` = English words)    |
| `word`             | The word to translate                                |
| `answer`           | The correct translation                              |
| `allAnswers`       | All answer options, including the correct one        |

## 📁 Project Structure

```
.
├── LudeLingo/
│   ├── Controllers/     # API controllers
│   ├── DbContexts/      # EF Core DbContext
│   ├── Entities/        # Entities and database seeding
│   ├── Enums/
│   ├── Migrations/      # EF Core migrations
│   ├── Models/          # DTOs
│   ├── Services/        # Quiz logic and dictionary repositories
│   └── Program.cs
├── Dockerfile
├── docker-compose.yaml
├── .env.example
└── LudeLingo.sln
```

## 🔗 Related Repositories

- **Run everything with Docker Compose:** [MikolajMal/LudeLingo](https://github.com/MikolajMal/LudeLingo)
- **Frontend (Angular):** [MikolajMal/LudeLingo-Frontend](https://github.com/MikolajMal/LudeLingo-Frontend)
