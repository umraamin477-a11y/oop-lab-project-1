# Scholarship Ledger - ASP.NET Core backend

Requirements: .NET 8 SDK (or newer) - https://dotnet.microsoft.com/download

Run:
    cd ScholarshipLedger
    dotnet run
Then open the URL shown in the console (e.g. http://localhost:5000). The API and the website run together.

Structure:
    Models/        Pool, Block (hash logic lives inside Block), AppException
    Data/          LedgerDbContext (EF Core + SQLite, file: scholarship.db)
    Dtos/          request/response records
    Services/      ILedgerService + LedgerService (all business rules)
    Controllers/   LedgerController (thin HTTP layer)
    wwwroot/       index.html, style.css, script.js (frontend, calls /api)

Endpoints:
    GET  /api/state     pools, ledger, stats, top donors
    POST /api/donate    { donor, poolId, amount }
    POST /api/release   { student, poolId, semester, amount }
    GET  /api/verify    checks the whole hash chain
    POST /api/tamper    demo: alters block 2, then verifies
    POST /api/reset     wipes data and re-seeds
    GET  /api/export    ledger.csv
