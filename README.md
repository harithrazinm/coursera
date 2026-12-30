# User Management API and Northline Security

This repository contains:

- `UserManagementAPI/`: an ASP.NET Core Web API for managing users (the course project)
- `index.html`, `styles.css`, `script.js`: a front-end landing page for a fictional security company. It is separate from the API.

## Run the API

Requires the .NET 10 SDK.

```bash
dotnet run --project UserManagementAPI
```

The API listens on `http://localhost:5080`. Every request needs the header `Authorization: Bearer local-dev-token`. That token is for local development only; outside Development, set the `ApiToken` environment variable.

## Endpoints

| Method | Route | Success | Errors |
| --- | --- | --- | --- |
| GET | `/api/users` | 200 | 401 |
| GET | `/api/users/{id}` | 200 | 401, 404 |
| POST | `/api/users` | 201 | 400, 401, 409 |
| PUT | `/api/users/{id}` | 200 | 400, 401, 404, 409 |
| DELETE | `/api/users/{id}` | 204 | 401, 404 |

Sample requests are in [UserManagementAPI/requests.http](UserManagementAPI/requests.http). Users are stored in memory and reset on restart.

## Validation

- Name (2–100 characters), email and department (2–50 characters) are required.
- Surrounding spaces are trimmed before validation.
- Email must have a valid format and be unique, ignoring case.

## Middleware

1. **Error handling** returns JSON errors without exposing internal details.
2. **Token authentication** rejects missing or wrong tokens with 401.
3. **Request logging** records method, path and status code of authenticated requests. Rejected requests are logged by the authentication middleware.

## Front-end page

Open `index.html` in a browser. Its contact form validates in the browser only and does not send or store anything.

GitHub Pages serves this page from the `main` branch root (**Settings → Pages → Deploy from a branch**) at `https://harithrazinm.github.io/coursera/`. Pages cannot run the API.
