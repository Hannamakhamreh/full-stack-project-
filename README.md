# Task Management API

Done by Hanna Almakhamreh 20230552 and Gloria Alhaddadin 20230470

Users can sign up, log in and manage their own tasks. Each user can create, view, edit and delete tasks, or filter them by title and status.

We used ASP.NET Core 8, Entity Framework Core, SQL Server LocalDB and JWT authentication.

## How to run it on Windows

Install the .NET 8 SDK and SQL Server Express LocalDB. Open PowerShell in the folder containing `TaskManagement.API.csproj`.

Run these commands once to install the dependencies and EF Core tools.

```powershell
dotnet restore
dotnet tool install dotnet-ef --tool-path .\.tools --version 8.0.11
```

Run the following in the same window to generate a temporary JWT key, set up the database and start the API. Repeat this block whenever you open a new PowerShell session.

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
.\.tools\dotnet-ef.exe database update
dotnet run --launch-profile http
```

## Testing in Swagger

1. Open [Swagger](http://localhost:5155/swagger) and register using `/api/auth/Signup`.
2. Log in using `/api/auth/Login`. Click **Authorize** and paste just the token, without quotes.
3. Use `/api/tasks/Add` to create a task. Set `statusId` to `2` for Initiated, `3` for In Progress, `4` for Completed or `5` for Cancelled.
