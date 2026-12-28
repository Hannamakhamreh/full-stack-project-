# full-stack-project-
Done by Hanna Almakhamreh 20230552 and Gloria Alhaddadin 20230470

## Task Management API

An ASP.NET Core Web API built with **Entity Framework Core (Code First)**, **SQL Server LocalDB**, and **JWT Bearer authentication**.

Users can sign up, log in, and manage their own tasks (`Initiated`, `In Progress`, `Completed`, `Cancelled`). Each user can only view, update, and delete tasks assigned to them.

## Tech Stack
- ASP.NET Core 8 Web API
- Entity Framework Core 8 (Code First)
- SQL Server LocalDB
- JWT Bearer Authentication
- Swagger / OpenAPI

## Run locally on Windows

Install the .NET 8 SDK and SQL Server Express LocalDB. The default connection uses Windows authentication and the database `TaskManagementDb` on `(localdb)\MSSQLLocalDB`.

Open PowerShell in the folder containing `TaskManagement.API.csproj`. Run these commands once to restore the project and install the EF Core 8 CLI locally.

```powershell
dotnet restore
dotnet tool install dotnet-ef --tool-path .\.tools --version 8.0.11
```

In the same window, generate a temporary development signing key, apply the included migrations and start the API.

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
.\.tools\dotnet-ef.exe database update
dotnet run --launch-profile http
```

The signing key lasts for this PowerShell session. Run the second block again in a new session. Sign in again after changing the key. Keep the key and tokens private.

## Try it in Swagger

1. Open [Swagger](http://localhost:5155/swagger). Use **Try it out** and **Execute** for each request.
2. Call `POST /api/auth/Signup` with a unique username, email and a test password of at least six characters.
3. Call `POST /api/auth/Login` with the same email and password. Paste the returned token into **Authorize** without quotation marks or a Bearer prefix.
4. Call `POST /api/tasks/Add` with the example below. The API sets the owner from the signed-in user's ID.

```json
{
  "title": "Prepare project demo",
  "description": "Review the API in Swagger",
  "fromDate": "2027-01-01T09:00:00",
  "toDate": "2027-01-05T17:00:00",
  "statusId": 2
}
```

5. Save the returned task ID. List tasks, then retrieve this task by ID. For the update request, include the returned `id` with the same fields and change `statusId` to `4`. Retrieve the task again to confirm it is completed.
6. To check ownership, register a second test account and authorize with its token. Its task list should be empty. Switch back to the first account to delete the example task.

## Project structure

| Folder | Purpose |
| --- | --- |
| Controllers | Signup, login and authenticated task endpoints |
| Data | EF Core context, relationships, indexes and lookup seed data |
| DTOs | Request and response formats |
| Migrations | Initial schema and EF Core model snapshot |
| Models | User, Task and Lookup entities |
| Properties | Development launch profiles |
| Services | JWT generation |

## Seeded Lookup Data (`Lookups` table)
| Id | MajorCode | MinorCode | Name |
|---|---|---|---|
| 1 | 1 | 0 | Task Status |
| 2 | 1 | 1 | Initiated |
| 3 | 1 | 2 | In Progress |
| 4 | 1 | 3 | Completed |
| 5 | 1 | 4 | Cancelled |

> Use `StatusId` values `2`, `3`, `4`, or `5` when creating or updating tasks (`1` is the parent category header `Task Status`).

## API Endpoints

### Authentication (`/api/auth`)
| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/Signup` | Registers a new user (checks duplicate email & username, hashes password). |
| `POST` | `/api/auth/Login` | Validates email & password and returns a JWT containing `UserId`, `Username`, and `Email` claims. |

### Tasks (`/api/tasks`) — Requires JWT Bearer Token
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/tasks/GetByCriteria` | Returns logged-in user's tasks. Supports `?Title=...&StatusId=...` filters. |
| `GET` | `/api/tasks/GetById/{id}` | Returns a single task if owned by the logged-in user (`400 Bad Request` otherwise). |
| `POST` | `/api/tasks/Add` | Creates a task (`FromDate <= ToDate` and valid `StatusId`). |
| `PUT` | `/api/tasks/Update` | Updates a task owned by the logged-in user (`400 Bad Request` otherwise). |
| `DELETE` | `/api/tasks/Delete/{id}` | Deletes a task owned by the logged-in user (`400 Bad Request` otherwise). |
