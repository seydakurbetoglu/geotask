🇹🇷 [Türkçe için tıklayın](README.tr.md)

# GeoTask

GeoTask is a location-based smart task manager. Users write tasks in natural language, the system classifies them with AI, and a reminder is created when the user is near a place that fits the task.

Developed during my internship: backend, frontend, database and AI components were all built by me.

## Idea

Classic reminder apps make you pick a time or a place. In GeoTask you only write what you need to do:

```text
My car is making a noise from the engine.
```

The system classifies this as `car_repair`. When you check your location and a car repair shop is nearby, you get a notification.

## Screenshots

<p align="center">
  <img src="screenshots/dashboard.png" width="48%" alt="Dashboard">
  <img src="screenshots/ai-analysis.png" width="48%" alt="AI task analysis">
</p>
<p align="center">
  <img src="screenshots/tasks.png" width="48%" alt="Task list">
  <img src="screenshots/notifications.png" width="48%" alt="Notifications">
</p>

## How It Works

```text
User enters a task
        ↓
Local ML.NET model classifies it
        ↓
Confidence >= 0.80 ?
   Yes ↙        ↘ No
 Use local     Gemini API
   result          ↓ (if Gemini fails)
                Rule-based analyzer
        ↓
Place category (e.g. car_repair)
        ↓
Task is saved
        ↓
User triggers a location check
        ↓
OpenStreetMap / Overpass API search
        ↓
Nearby place found → notification
        ↓
Confirm / Not now
```

Supported place categories: `supermarket`, `pharmacy`, `clothing_store`, `car_repair`, `book_store`, `pet_store`, `hospital`, `electronics_store`, `restaurant`, `cafe`.

## Tech Stack

**Backend:** ASP.NET Core Web API (.NET 10), C#, Entity Framework Core, PostgreSQL, JWT authentication with refresh token rotation, ML.NET, Gemini API, OpenStreetMap Overpass API

**Frontend:** React, TypeScript, Vite, Material UI, Axios

## Architecture

```text
GeoTask.API              Controllers, startup configuration
GeoTask.Application      DTOs and interfaces
GeoTask.Domain           Entities and enums
GeoTask.Infrastructure   Services, EF Core, ML.NET model, migrations
geotask-ui               React frontend
```

## AI System

- **Local model:** ML.NET text classifier trained on a small hand-checked dataset of about 300 sentences (generated with AI assistance, 80/20 train/test split). Test accuracy 87.5%, log loss 0.4114.
- **Gemini fallback:** used when the local model confidence is below 0.80.
- **Rule-based fallback:** used if the Gemini request fails.

## Location and Notifications

The frontend sends the user's coordinates to the backend only when the user triggers a location check; the server does not track location continuously. The backend queries the Overpass API for places matching the categories of active tasks. The search radius is dynamic: the backend queries once up to a maximum distance and then widens the radius step by step (the AI's suggested radius, then 1 km, 2 km and 3 km), stopping at the first radius that has a match. Each user can have at most 20 active tasks.

Reliability features for public Overpass servers: multiple servers, retries, short-lived cache and HTTP timeouts. A 4-hour spam protection prevents repeated notifications for the same task.

Notification actions: **Seen**, **Confirm** (task becomes completed) and **Not now** (notification is rejected, task stays active).

## Authentication

JWT access tokens with refresh token rotation. The frontend refreshes expired tokens automatically with an Axios interceptor.

```text
POST /api/Auth/kayit      register
POST /api/Auth/giris      login
POST /api/Auth/refresh    refresh token
```

## API Overview

```text
POST /api/Gorev/analiz              analyze task text
POST /api/Gorev                     create task
GET  /api/Gorev                     list tasks
PUT  /api/Gorev/{id}/tamamla        complete task
PUT  /api/Gorev/{id}/iptal          cancel task
POST /api/Konum/kontrol             location check
GET  /api/Bildirim                  list notifications
PUT  /api/Bildirim/{id}/goruldu     mark as seen
PUT  /api/Bildirim/{id}/onayla      confirm
PUT  /api/Bildirim/{id}/reddet      not now
```

Task statuses: Beklemede (0), Aktif (1), Tetiklendi (2), Tamamlandi (3), Iptal (4).

## Getting Started

**Requirements:** .NET 10 SDK, PostgreSQL, Node.js, a Gemini API key.

### 1. Database

Create a PostgreSQL database named `GeoTaskDb`, then set your own credentials in `GeoTask.API/appsettings.json`:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=GeoTaskDb;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

Apply the migrations:

```bash
dotnet ef database update --project GeoTask.Infrastructure --startup-project GeoTask.API
```

### 2. Secrets

Secrets are not stored in this repository. Define them with ASP.NET Core User Secrets:

```bash
cd GeoTask.API
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS"
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

The Gemini key must be defined for the service to start. With an invalid key, the analysis falls back to the rule-based analyzer.

### 3. Run the backend

```bash
dotnet run --project GeoTask.API
```

The frontend expects the API at `https://localhost:7021`.

### 4. Run the frontend

```bash
cd geotask-ui
npm install
npm run dev
```

Open `http://localhost:5173`.

## Tested Flows

Registration, login and logout, JWT and refresh token rotation, local ML classification, Gemini fallback, task create/complete/cancel, location check, Overpass retry and cache, notification create/seen/confirm/reject, dashboard counters, empty task validation and location permission errors.
