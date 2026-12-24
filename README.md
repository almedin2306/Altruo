# Altruo

Altruo is a web application that connects volunteers with the organizations that need them. Organizations publish events and split the work into tasks, volunteers find events and sign up, and administrators oversee the platform.

It was built by a team of two as a university project for the course Razvoj softvera 1 (Software Development 1), 2024/25.

## Features

**Volunteers**
- Register with a profile photo that can be previewed and cropped
- Search and filter events, view the details, and sign up or cancel
- Manage their profile, theme and language (Bosnian, English or German)

**Organizers**
- Create and manage events, choosing the location on a Google map
- Break events into tasks and assign volunteers by hand, or let the app distribute unassigned volunteers across open places
- Track attendance
- View activity reports with charts and export them to PDF

**Administrators**
- Dashboard with platform totals, active organizations and activity charts
- Manage organizers and volunteers
- View platform-wide reports and export them to PDF

## Tech stack

| Area | Technologies |
| --- | --- |
| Backend | ASP.NET Core Web API (.NET 9), Entity Framework Core 9, SQL Server |
| Frontend | Angular 21, TypeScript, RxJS, Angular Material, PrimeNG, Chart.js |
| Authentication | JWT access tokens (15 minutes), refresh tokens (7 days), role-based authorization |
| Integrations | Google Maps and Geocoding, jsPDF, ngx-translate |
| Testing | xUnit, Moq, FluentAssertions, EF Core InMemory |
| API docs | Swagger / OpenAPI |

## Project structure

```
backend/
  RS1_2024_25.API/      Web API: controllers, services, data models, migrations
  RS1_2024_25.Tests/    Controller tests
frontend/
  RS1_2024_25_angular_template/
    src/app/modules/    Lazy-loaded modules: landing page, volunteer, organizer, admin
```

## Running it locally

You need the .NET 9 SDK, Node.js 20.19 or later, SQL Server, and the EF Core tool (`dotnet tool install --global dotnet-ef`).

### 1. Configure

Secrets are not included in this repository. Replace the placeholders with your own values, and don't commit them.

| File | Setting |
| --- | --- |
| `backend/RS1_2024_25.API/appsettings.json` | `ConnectionStrings:db1`: your SQL Server connection |
| `backend/RS1_2024_25.API/appsettings.json` | `TokenKey`: a random string of at least 64 characters |
| `src/index.html`, `src/app/my-config.ts` and `create-event-dialog.component.ts` in the frontend | `YOUR_GOOGLE_API_KEY`: a key with the Maps JavaScript and Geocoding APIs enabled |

Only the map and address lookup need the Google key.

### 2. Start the API

```bash
cd backend/RS1_2024_25.API
dotnet ef database update
dotnet run --launch-profile http
```

The API runs at `http://localhost:7000`, with Swagger at `http://localhost:7000/swagger`.

To add demo data, run `POST /api/seed/run` in Swagger. It creates these local demo accounts:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@altruo.com` | `Admin123!` |
| Organizer | `info@srcebosne.ba` | `Org123!` |
| Volunteer | `amra.hadzic@gmail.com` | `Volonter123!` |

The seed endpoint and demo accounts are for local development only. Remove them before deploying the app.

### 3. Start the frontend

```bash
cd frontend/RS1_2024_25_angular_template
npm install --legacy-peer-deps
npm start
```

Then open `http://localhost:4200`. The `--legacy-peer-deps` flag is needed because PrimeNG 19 declares support only for Angular 19.

## Tests

```bash
cd backend
dotnet test
```

The 12 tests cover the dashboard, events, organizers and reports controllers.

## Team

- **Almedin Džinić** ([@almedin2306](https://github.com/almedin2306)): organizer registration and management, event creation, reports, landing page, unit tests, and the framework upgrades
- **Hamza Nesimović**: volunteer registration and pages, login and JWT authentication, Google Maps integration, theming, and event search
