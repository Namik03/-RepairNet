# RepairNet

RepairNet is an Angular 21 + ASP.NET Core 8 application for reporting, assigning and documenting residential-building repairs. SQL Server and EF Core 8 provide persistence; JWT bearer authentication protects the API.

## Architecture and roles

- `frontend/repairnet-frontend`: standalone Angular components, typed API services, functional guards/interceptor, responsive SCSS.
- `backend/RepairNet/RepairNet.API`: controllers, DTOs, EF entities, workflow/file services and JWT authorization.
- Tenant (role ID 2): registers into an available unit, creates and tracks requests, communicates, receives notifications and rates resolved repairs.
- Contractor (role ID 3): sees only assignments linked to its `ContractorWorker.UserId`, accepts/declines work, records intervention/materials/photos and resolves repairs.
- Manager (role ID 1): sees only managed-building requests, communicates and assigns/rejects requests.
- Administrator (role ID 4): provisions organizations/accounts and maintains protected reference data.

Lifecycle: `New (1)` → active `RequestAssignemnt` → `InProgress (2)` → `Resolved (3)` → tenant rating. `Rejected (4)` is a terminal manager decision. Assignment acceptance is stored on the assignment rather than adding a fifth request status. Every request-status change writes `RequestStatusHistory`; assignment, comment, start, resolution and rejection events create persistent `Notification` records.

Important relationships: a request belongs to its creator/building and optionally a unit; an assignment joins a request, contractor and authenticated worker; one work order belongs to an assignment and owns material rows; attachments belong to a request and optionally a comment; one rating is allowed per request. Uploaded files use generated private storage names and are returned only through an authorized API endpoint.

## Manual Windows setup

Prerequisites: .NET 8 SDK, SQL Server 2019+ (Developer/Express/LocalDB), Node.js 22 LTS and npm 11. Open PowerShell in the repository root.

1. Configure backend secrets (commands shown here were not run):

   ```powershell
   Set-Location .\backend\RepairNet\RepairNet.API
   dotnet restore
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=RepairNetDB;Trusted_Connection=True;TrustServerCertificate=True;"
   dotnet user-secrets set "Jwt:Key" "<at-least-32-random-characters-generated-locally>"
   ```

   For SQL Server Express use `Server=.\SQLEXPRESS;...`; for LocalDB use `Server=(localdb)\MSSQLLocalDB;...` in the same command. EF creates the named database during `database update`; the Windows account running the command needs create-database permission. Environment-variable alternatives are `ConnectionStrings__Default` and `Jwt__Key`. Configure `Cors:AllowedOrigins`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiresInHours`, and `FileStorage:RootPath` as needed. The upload directory defaults to `App_Data/Uploads` and must be writable by the API process. Do not publish it as static content.

2. Install (or update) the EF Core 8 CLI, generate one migration, inspect it, then update the database. Historical migrations were intentionally not edited:

   ```powershell
   dotnet tool install --global dotnet-ef --version "8.*"
   # If dotnet-ef is already installed, use this instead:
   # dotnet tool update --global dotnet-ef --version "8.*"
   dotnet ef migrations add SelmaWorkflow
   dotnet ef database update
   dotnet dev-certs https --trust
   ```

   Before applying, review the generated migration carefully. It must convert `User.PhoneNumber` to string and `ProfilImagePath` to nullable `ProfileImagePath`; make request closure/unit fields nullable; add `UpdatedAt`, common-area data and request/assignment row-version concurrency columns; repair `Attachment.CommentId` and remove its shadow FK; rename/backfill `MaterialUsed.WoekOrderId`; convert quantity/cost columns to decimals; add `ContractorWorker.UserId`; add assignment/work-order constraints; seed roles 3/4; and create notifications, ratings and status-history tables.

   **Legacy database risk:** back up both SQL Server and `App_Data\Uploads` first. Do not accept an auto-generated drop/recreate of attachment or material columns. Stage new nullable columns, copy/validate data, add foreign keys, and only then remove old columns. For attachments, reconcile the legacy string `CommentId`, shadow `CommentId1`, and `FilePath`; copy each physical file into the configured private upload root and populate `StorageName`, original name, MIME type, size, owner and purpose before dropping legacy data. For materials, determine whether `WoekOrderId` or shadow `WorkOrderId` contains the real relationship, backfill the corrected `WorkOrderId`, validate every row, then drop the duplicate. Existing workers need a valid contractor-role `UserId`; existing work orders need an `AssignmentId`; existing assignments need a deliberate `IsActive` backfill. Resolve duplicate emails or conflicting active assignments before unique indexes are created.

   **Safest disposable-development approach:** use a new database name rather than dropping or mutating an old local database, then apply all migrations:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=RepairNetDB_SelmaDev;Trusted_Connection=True;TrustServerCertificate=True;"
   dotnet ef database update
   ```

3. Optionally provision the first local administrator without committing a password:

   ```powershell
   dotnet user-secrets set "DemoProvisioning:Enabled" "true"
   dotnet user-secrets set "DemoProvisioning:AdminEmail" "admin@repairnet.local"
   dotnet user-secrets set "DemoProvisioning:AdminPassword" "<strong-local-password>"
   ```

   Start the API once, then disable provisioning and remove the stored bootstrap password:

   ```powershell
   dotnet user-secrets set "DemoProvisioning:Enabled" "false"
   dotnet user-secrets remove "DemoProvisioning:AdminPassword"
   ```

   The provisioner is development-only and never overwrites an existing account. Use authenticated Swagger to create a contractor company (`POST /api/Contractors`), create manager/contractor accounts (`POST /api/User`), link buildings to managers (`PUT /api/Buildings/{id}`), and create tenant accounts through public registration. Contractor account creation also creates its required worker link. The legacy seeded manager has a deliberately invalid placeholder password and must not be used.

4. Start the backend and frontend in separate terminals:

   ```powershell
   Set-Location .\backend\RepairNet\RepairNet.API
   dotnet run
   ```

   ```powershell
   Set-Location .\frontend\repairnet-frontend
   npm ci
   npm start
   ```

   Frontend: `http://localhost:4200`. API: `https://localhost:7166/api`. Development Swagger is at `https://localhost:7166/swagger`. Keep `src/environments/environment*.ts` aligned if ports change.

5. With the API running and the development administrator already provisioned, these PowerShell commands create local manager, contractor and tenant demo accounts without committing credentials:

   ```powershell
   $api = "https://localhost:7166/api"
   $adminEmail = Read-Host "Administrator email"
   $adminSecure = Read-Host "Administrator password" -AsSecureString
   $adminPassword = [Net.NetworkCredential]::new("", $adminSecure).Password
   $login = Invoke-RestMethod -Method Post -Uri "$api/Auth/login" -ContentType "application/json" -Body (@{ email=$adminEmail; password=$adminPassword } | ConvertTo-Json)
   $headers = @{ Authorization = "Bearer $($login.token)" }

   $managerSecure = Read-Host "Demo manager password" -AsSecureString
   $managerPassword = [Net.NetworkCredential]::new("", $managerSecure).Password
   $manager = Invoke-RestMethod -Method Post -Uri "$api/User" -Headers $headers -ContentType "application/json" -Body (@{ firstName="Demo"; lastName="Manager"; email="demo.manager@repairnet.local"; password=$managerPassword; roleId=1; defaultBuildingId=1 } | ConvertTo-Json)
   Invoke-RestMethod -Method Put -Uri "$api/Buildings/1" -Headers $headers -ContentType "application/json" -Body (@{ name="Sunset Apartments"; address="123 Main St"; managerId=$manager.id } | ConvertTo-Json)

   $company = Invoke-RestMethod -Method Post -Uri "$api/Contractors" -Headers $headers -ContentType "application/json" -Body (@{ name="Demo Repairs"; contactPerson="Demo Contractor"; phone=61000000; email="demo.repairs@repairnet.local" } | ConvertTo-Json)
   $contractorSecure = Read-Host "Demo contractor password" -AsSecureString
   $contractorPassword = [Net.NetworkCredential]::new("", $contractorSecure).Password
   Invoke-RestMethod -Method Post -Uri "$api/User" -Headers $headers -ContentType "application/json" -Body (@{ firstName="Demo"; lastName="Worker"; email="demo.contractor@repairnet.local"; password=$contractorPassword; roleId=3; contractorId=$company.id; specialization="General maintenance" } | ConvertTo-Json)

   $tenantSecure = Read-Host "Demo tenant password" -AsSecureString
   $tenantPassword = [Net.NetworkCredential]::new("", $tenantSecure).Password
   Invoke-RestMethod -Method Post -Uri "$api/Auth/register" -ContentType "application/json" -Body (@{ firstName="Demo"; lastName="Tenant"; email="demo.tenant@repairnet.local"; password=$tenantPassword; defaultBuildingId=1; unitId=4 } | ConvertTo-Json)

   $adminPassword = $null
   $managerPassword = $null
   $contractorPassword = $null
   $tenantPassword = $null
   ```

   Passwords must satisfy the configured upper-case, lower-case, numeric and length rules. Unit 4 is the intentionally vacant local-development unit; if it is occupied, choose another unit returned by `GET /api/Auth/registration-options`.

## API map

- `Auth`: registration options, tenant registration, login, current user and profile.
- `MaintenanceRequest`: scoped list/detail/dashboard, multipart creation, eligible edit, comments, rating and protected attachments.
- `workflow`: manager worker list/assignment/rejection; contractor assignment list, accept/decline/start, work-order update and resolution.
- `Notifications`: recipient-scoped list/count/read operations.
- `Buildings`, `Unit`, `IssueType`, `Priority`, `RequestStatusControler`: authorized lookups (legacy status route spelling retained).
- `User`, `Roles`, `Contractors`: administrator provisioning/management; manager tenant membership is under `membership`.

Authorization is enforced in the API through a deny-anonymous fallback policy plus resource ownership/building/worker checks. Angular guards are navigation convenience only. Tokens are attached only to the configured RepairNet API origin.

## Demonstration and manual verification

1. Register a tenant in an available unit; log out/in and verify profile membership.
2. Create a request with valid/invalid images; verify list, search, details and edit restrictions.
3. Sign in as the building manager, assign a linked contractor and exchange comments.
4. Sign in as that contractor, accept and start; record positive material quantities/costs; add repair photos; resolve.
5. Verify tenant notifications, status history, repair documentation and one-time 1–5 rating; verify contractor archive/feedback and dashboard counts.
6. Manually try unrelated request IDs, duplicate email/rating/assignment, wrong role routes, malformed files, invalid transitions/materials/dates and disabled credentials.

## Scope and verification status

Selma's tenant and contractor lifecycle plus the shared manager assignment/security integration are implemented. Namik-owned reporting, exports, advanced statistics, full building/user administration UI and system-log/performance screens remain outside this implementation. No migration was generated or applied, no dependency was installed, and no app, build, compiler, linter or automated test was run; source consistency was reviewed statically only.
