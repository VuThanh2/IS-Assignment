# University Records System – Secure Access Control

Group assignment for **Information Security** (2026 – 2027): *Design, Implement, and Audit Secure Access Control*.

A small web application for managing university records (users, student profiles, courses, enrollments, grades and a security audit log), secured with role-based access control for five roles: Student, Lecturer, Registrar, Security Auditor and System Administrator. The threat model, access-control matrix, test plan and risk review are documented in `report.pdf`.

## Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API, EF Core (Clean Architecture)
- **Database:** PostgreSQL 17 (Docker Compose)
- **Frontend:** React 19, Vite, TypeScript
- **Tests:** xUnit v3, `WebApplicationFactory`, Testcontainers

## Repository layout

```
├── source/backend/      # UniversityRecords.sln (Domain, Application, Infrastructure, Api)
├── source/frontend/     # React app
├── database/            # create-app-user.sh, schema.sql, seed-data.sql
├── tests/               # UniversityRecords.Tests (integration tests)
├── evidence/            # screenshots and test results
├── contribution/        # individual contribution statements
├── report.pdf
└── demo-video-link.txt
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 22 LTS or later
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## Setup

### 1. Database

```bash
cp .env.example .env     # then set POSTGRES_PASSWORD and APP_DB_PASSWORD
docker compose up -d
```

On first start, the container runs `create-app-user.sh`, `schema.sql` and `seed-data.sql` in that order. To reset the database to the seed state, run `docker compose down -v` and then `docker compose up -d` again.

### 2. Backend

The connection string is not stored in `appsettings.json`. Set it with User Secrets, using the least-privilege `app_user` account:

```bash
cd source/backend/UniversityRecords.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=university_records;Username=app_user;Password=<APP_DB_PASSWORD>"
dotnet dev-certs https --trust     # once; the session cookie requires HTTPS
dotnet run --launch-profile https
```

The API runs at `https://localhost:7080`.

### 3. Frontend

```bash
cd source/frontend
npm install
npm run dev
```

Open `http://localhost:5173`. Vite proxies `/api` to the backend.

Alternatively, run `npm run build` to build into the API's `wwwroot`, then restart the backend and open `https://localhost:7080`.

## Demo accounts

All demo accounts use the password **`Demo@2026`**. The database stores only PBKDF2 hashes.

| Username | Role | Notes |
| --- | --- | --- |
| `admin1` | System Administrator | No other role |
| `auditor1` | Security Auditor | |
| `registrar1` | Registrar | |
| `lecturer1` | Lecturer | Assigned to course A (`502045` Information Security) |
| `lecturer2` | Lecturer | Assigned to course B (`503040` Database Systems) |
| `lectstudent` | Lecturer + Student | Assigned to and enrolled in course A |
| `student1` | Student | Enrolled in course A, graded 7.50 |
| `student2` | Student | Enrolled in course B, not graded |
| `disabled1` | Student | Disabled account, cannot log in |

Courses, lecturer assignments and the first administrator account come from the seed data only; no API creates them.

## Running the tests

The security tests (T01–T30 plus additional cases) are integration tests that call the real API. Testcontainers starts a PostgreSQL container initialized with the same scripts in `database/`, so Docker must be running. `docker compose` does not need to be up.

```bash
dotnet test --project tests/UniversityRecords.Tests

# Export a TRX report as evidence
dotnet test --project tests/UniversityRecords.Tests --report-xunit-trx --report-xunit-trx-filename results.trx --results-directory evidence/test-results
```

Frontend unit tests:

```bash
cd source/frontend
npm test
```

The latest results are in `evidence/test-results/results.trx`.
