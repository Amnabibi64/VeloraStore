# Velora Store — ASP.NET Core MVC E-Commerce

A responsive, database-driven online store built with ASP.NET Core MVC 10, C#, SQL Server, Entity Framework Core Code-First, Identity, Bootstrap, Docker and GitHub Actions.

## Included functionality
- Customer registration, login/logout, hashed password storage, Customer/Admin roles.
- Profile editing, phone details, password change and saved delivery addresses.
- Admin product create/edit/soft-delete, image upload, pricing, stock and availability.
- Admin category create/delete (delete is blocked when products are assigned).
- Product listing, details, name search, category filter and price sorting.
- Session shopping bag with add, update, remove, subtotal and stock validation.
- Authenticated checkout, unique order number, order items, COD payment status and stock decrement.
- Customer order history; admin order status updates and stock restoration on cancellation.
- Verified-purchase product reviews and admin review moderation.
- Admin dashboard, customer list, order management and sales/product reports.
- Dockerfile, Compose SQL Server service, GitHub Actions build/test/container publish/Azure deploy workflow.

## Requirements
Install .NET 10 SDK, SQL Server (or Docker Desktop), Visual Studio 2026 / VS Code, Git and (for container deployment) Docker Desktop.

## Run locally in Visual Studio
1. Extract the ZIP. Open `VeloraStore.csproj` in Visual Studio.
2. Ensure the SQL Server connection string in `appsettings.json` points to your SQL Server instance. For SQL Express use `Server=.\SQLEXPRESS;Database=VeloraStoreDb;Trusted_Connection=True;TrustServerCertificate=True;`.
3. Open **Tools → NuGet Package Manager → Package Manager Console** and run:
   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.0
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   Alternatively run these in a terminal opened at the project folder. The startup code applies migrations and seeds demo data at startup after a migration exists.
4. Press F5 / Ctrl+F5. The site opens in your browser.
5. Demo admin: `admin@velora.local` / `Admin@12345`. Change this password immediately and never use this seed credential in a public deployment. Register a normal account to test Customer workflows.

## Database / migrations
The database is Code-First. Entity classes and `Data/ApplicationDbContext.cs` define tables and relationships. The first migration is intentionally generated in your own environment with `dotnet ef migrations add InitialCreate`; commit the generated `Migrations/` folder to GitHub. Then run `dotnet ef database update`. Never edit a production database directly or automatically apply unreviewed migrations in production.

## Run with Docker Compose
1. Install and start Docker Desktop.
2. In the project folder, create `.env` with a strong local-only password:
   `SA_PASSWORD=Your_Strong_Local_Password123!`
3. Run `docker compose up --build`.
4. Browse to `http://localhost:8080`. Stop with `Ctrl+C`, then `docker compose down` (data remains in the named volume). `docker compose down -v` deletes local database data.

## GitHub
Create an empty repository. In the project directory:
```bash
git init
git add .
git commit -m "chore: add Velora MVC store foundation"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```
Use multiple meaningful commits as you add migrations, tests, modules and fixes. Do not commit `.env`, passwords, production connection strings or Azure publish profiles.

## GitHub Actions and Azure
The workflow builds, tests and builds the Docker image on pull requests and pushes. On pushes to `main`, it also publishes to Docker Hub and deploys the container to Azure Web App. Configure these GitHub repository Actions secrets before enabling deployment:
- `DOCKERHUB_USERNAME`
- `DOCKERHUB_TOKEN`
- `AZURE_WEBAPP_NAME`
- `AZURE_WEBAPP_PUBLISH_PROFILE`
Configure the Azure Web App to use the published container and port 8080. Create a production SQL Server/Azure SQL database, configure `ConnectionStrings__DefaultConnection` as an App Service setting (not in source code), and apply reviewed EF migrations through a controlled release process. Azure resources, credentials and live URL must be created by you in your own accounts; this package cannot create them on your behalf.

## Important implementation notes / remaining verification
- The app uses ASP.NET Core Identity password hashing and role authorization.
- Checkout uses a database transaction and rechecks stock before creating the order.
- Payment is Cash on Delivery only; no card details are collected.
- Product images can be uploaded to `wwwroot/uploads` or supplied as an image URL. For production, use Azure Blob Storage and configure persistent storage; local container file storage is ephemeral.
- The CI workflow executes `dotnet test`, but add and run your own xUnit tests before submission; see `tests/VeloraStore.Tests/README.md`.
- Confirm all packages restore and the app builds against the .NET 10 SDK installed on your machine. This generated source package has not been executed in this environment because the .NET SDK is unavailable here.

## Assignment deliverables checklist
- [x] ASP.NET Core MVC source structure, models, controllers and Razor views
- [x] SQL Server / EF Core Code-First context and migration instructions
- [x] Dockerfile and Docker Compose
- [x] GitHub Actions CI/CD workflow template
- [x] README, architecture/ERD and test plan documentation
- [ ] Generate and commit EF Core migration files on your .NET 10 machine
- [ ] Add automated tests and capture successful test output
- [ ] Push to your own GitHub repository and record its URL
- [ ] Build/run Docker and capture container screenshots
- [ ] Create Azure resources, configure secrets/database, deploy and record public URL
- [ ] Capture screenshots of GitHub Actions, Docker and live Azure app
