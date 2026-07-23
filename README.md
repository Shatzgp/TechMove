# TechMove — Core Prototype (Part 2)

ASP.NET Core MVC monolith prototype: Clients, Contracts, and Service Requests, built with EF Core against SQL Server, with an external currency exchange API integration and an xUnit test suite.

## Requirements mapping

| Requirement | Where it's implemented |
|---|---|
| SQL Server + EF Core, Client/Contract/ServiceRequest entities | `TechMove.Web/Models/*.cs`, `TechMove.Web/Data/ApplicationDbContext.cs` |
| PDF upload/download for Signed Agreement | `ContractsController` (`Create`, `Edit`, `DownloadAgreement`), saved under `wwwroot/uploads/contracts` |
| Workflow: block ServiceRequest if Contract is Expired/On Hold | `Services/ContractWorkflowService.cs`, enforced in `ServiceRequestsController.Create` |
| LINQ Search/Filter by date range and status | `ContractsController.Index(startDateFrom, startDateTo, status)` |
| External Currency Exchange API (HttpClient) | `Services/CurrencyExchangeService.cs` — calls the free `open.er-api.com` endpoint |
| Auto-calculate & save local (ZAR) cost | `Services/CurrencyCalculator.cs`, used in `ServiceRequestsController.Create` |
| xUnit test project | `TechMove.Tests` |
| Currency calculation tests | `CurrencyCalculationTests.cs` |
| File validation tests (.exe rejected, only .pdf allowed) | `FileValidationTests.cs` |
| Additional business logic tests | `ContractWorkflowTests.cs` (workflow rule), `ContractFilterTests.cs` (LINQ filter, via EF Core InMemory) |

## Setup

1. **Open** `TechMove.sln` in Visual Studio 2022 (with the ASP.NET and web development workload).
2. **Connection string**: `TechMove.Web/appsettings.json` defaults to LocalDB:
   ```
   Server=(localdb)\mssqllocaldb;Database=TechMoveDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```
   Change this if you're pointing at a different SQL Server instance.
3. **Create the database** — in Package Manager Console, with `TechMove.Web` set as the startup/default project:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
4. **Run** the `TechMove.Web` project (F5). The home page shows a small dashboard; use the nav bar for Clients, Contracts, and Service Requests.

## Running the tests

In Visual Studio: **Test Explorer → Run All Tests** (or `dotnet test` from the `TechMove` folder). All tests in `TechMove.Tests` should pass — take a screenshot of Test Explorer showing green results as your submission evidence.

## Notes

- The currency API (`open.er-api.com`) is free and requires no API key, so no secrets need to be configured for it to work.
- File uploads are simulated by saving to `wwwroot/uploads/contracts` on the local server — swap this for blob storage or a network share in production without touching the controller's validation logic (`FileValidator`).
- Only PDF files are accepted for the Signed Agreement upload; anything else throws `InvalidFileTypeException`, which is surfaced back to the user as a validation error.
